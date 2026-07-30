namespace RestaurantSim.Core;

public sealed record SimOptions(bool CaptureLog = false)
{
    /// <summary>Opt-in diagnostic: if non-null, the simulator appends each dish id at the moment it is
    /// dequeued from its station, so a test can assert FIFO service order. Off by default; recording it
    /// touches no authoritative state and does not affect the checksum.</summary>
    public List<long>? DequeueTrace { get; init; }
}

/// <summary>
/// The authoritative M0 service simulator. Fixed one-minute timestep, integer-only, seeded streams,
/// no wall clock. A pure function of (world, scenario, plan, seed). See DETERMINISM-CONTRACT.md §4.
/// </summary>
public sealed class ServiceSimulator
{
    // Tuning constants (named; never inline magic numbers with meaning).
    private const int BrowseMin = 4;
    private const int DeliveryBaseMin = 1;
    private const int FohPartiesPerStaff = 8;
    private const int HoldingDecayPerMin = 18;   // milli quality lost per minute held beyond tolerance
    private const int TailMinutes = 90;          // let seated parties finish after arrivals stop

    private enum PState { Waiting, Browsing, Cooking, Eating, Paid, WalkedSeat, WalkedFood, NoOrder }

    private sealed class Dish
    {
        public long Id;
        public RecipeDef Recipe = null!;
        public Party Party = null!;
        public int WorkDone;      // in bp-minutes
        public int WorkNeeded;    // in bp-minutes
        public bool Started;
        public bool Done;
        public int DoneMin = -1;
        public int Quality;       // 0..1000, final (after holding loss)
        public int RawQuality;    // before holding loss
        public bool Failed;
        public int EmpId = -1;
    }

    private sealed class Party
    {
        public long Id;
        public SegmentId Seg;
        public int Size;
        public long BudgetPerCover;
        public int PatienceSeat;
        public int PatienceFood;
        public int ArriveMin;
        public int SeatMin = -1;
        public int OrderMin = -1;
        public int ReadyMin = -1;    // all dishes cooked
        public int DeliverMin = -1;
        public int EatUntil = -1;
        public int LeaveMin = -1;
        public int BrowseReady = -1;
        public PState State = PState.Waiting;
        public List<Dish> Dishes = new();
        public long ServiceScoreAccum;
        public int ServiceScoreSamples;
        // final satisfaction (0..1000)
        public int SatFood, SatWait, SatService, SatValue, SatOverall;
        public Money Paid = Money.Zero;
    }

    private sealed class St
    {
        public StationId Id;
        public List<EmployeeDef> Crew = new();
        public Queue<Dish> Queue = new();
        public Dish?[] Slots = Array.Empty<Dish?>();
        public long BusySlotMinutes;
        public long SlotMinutesTotal;
        public int PeakQueue;
        public int Produced;
    }

    public ServiceResult Run(M0World world, MarketScenario scenario, ServicePlan plan, ulong seed, SimOptions? options = null)
    {
        options ??= new SimOptions();
        var rng = new RngStreams(seed);

        // --- Menu / complexity analysis (once) ---
        var menu = plan.Menu.ToDictionary(m => m.RecipeId, m => m.PriceCents);
        var menuRecipes = plan.Menu.Select(m => world.Recipe(m.RecipeId)).ToList();
        int menuSize = menuRecipes.Count;
        int avgPrep = menuSize == 0 ? 0 : (int)FixedMath.MulDivRound(menuRecipes.Sum(r => (long)r.PrepComplexity), 1, menuSize);
        int complexityPenaltyBp = Tuning.ComplexityBp(menuSize, avgPrep);
        long menuMedianPrice = MedianPrice(plan.Menu); // for menu-positioning coherence (§10.6)

        // --- Stations & crew ---
        var stations = new St[Stations.Count];
        for (int i = 0; i < Stations.Count; i++) stations[i] = new St { Id = (StationId)i };
        var fohCrew = new List<EmployeeDef>();
        var working = new List<EmployeeDef>();
        foreach (var (empId, asg) in plan.Assignments.OrderBy(kv => kv.Key))
        {
            if (asg == Assignment.Off) continue;
            var emp = world.Employee(empId);
            working.Add(emp);
            if (asg == Assignment.FrontOfHouse) fohCrew.Add(emp);
            else stations[(int)Stations.ToStation(asg)!.Value].Crew.Add(emp);
        }
        foreach (var st in stations) st.Slots = new Dish?[st.Crew.Count * Tuning.SlotsPerCook];

        int fohCapacity = 0;
        foreach (var f in fohCrew) fohCapacity += FohPartiesPerStaff * f.FohSkill / 1000;

        // --- Menu-responsive demand: the plan shapes WHO visits and HOW MANY (volume + composition) ---
        var captured = DemandModel.Capture(world, scenario, plan);
        int conversionBp = captured.AggregateConversionBp;

        // --- Arrival intensity curve (triangular; milli-parties per minute) ---
        int[] intensity = DemandModel.ArrivalCurve(scenario, conversionBp);

        // --- Runtime state ---
        int seatsFree = plan.Seats;
        var waiting = new List<Party>();
        var active = new List<Party>();
        var allParties = new List<Party>();
        long nextPartyId = 1, nextDishId = 1;
        int demandGenerated = 0;

        Money revenue = Money.Zero, ingredientCost = Money.Zero;
        int serviceFailures = 0;
        long ticketTimeSum = 0; int ticketTimeCount = 0;
        var log = new List<string>();

        int totalMinutes = scenario.ServiceMinutes + TailMinutes;
        for (int t = 0; t < totalMinutes; t++)
        {
            // 1) arrivals
            if (t < scenario.ServiceMinutes)
            {
                var ar = rng.For(RngStream.Arrivals, t);
                int whole = intensity[t] / 1000;
                int frac = intensity[t] % 1000;
                int count = whole + (ar.Chance(frac, 1000) ? 1 : 0);
                for (int k = 0; k < count; k++)
                {
                    // door acceptance posture
                    if (!ar.Chance(plan.WalkInAcceptanceBp, FixedMath.Bp)) continue;
                    long pid = nextPartyId++;
                    var p = MakeParty(world, scenario, captured.CompositionBp, pid, t, rng);
                    demandGenerated++;
                    waiting.Add(p);
                    allParties.Add(p);
                }
            }

            // 2) seating (arrival order); walk-aways from the seat queue
            int fohRatioBp = fohCapacity <= 0 ? 0 : FixedMath.Clamp((int)FixedMath.MulDivRound(fohCapacity, FixedMath.Bp, Math.Max(1, active.Count)), 0, 20000);
            for (int i = 0; i < waiting.Count; i++)
            {
                var p = waiting[i];
                if (t - p.ArriveMin > p.PatienceSeat) { p.State = PState.WalkedSeat; p.LeaveMin = t; continue; }
                if (seatsFree >= p.Size)
                {
                    seatsFree -= p.Size;
                    p.SeatMin = t;
                    p.State = PState.Browsing;
                    int orderDelay = fohRatioBp >= FixedMath.Bp ? 0 : FixedMath.Clamp((FixedMath.Bp - fohRatioBp) / 2500, 0, 6);
                    p.BrowseReady = t + BrowseMin + orderDelay;
                    active.Add(p);
                }
            }
            waiting.RemoveAll(p => p.State == PState.WalkedSeat || p.State == PState.Browsing);

            // 3) advance active parties
            for (int i = 0; i < active.Count; i++)
            {
                var p = active[i];
                switch (p.State)
                {
                    case PState.Browsing:
                        if (t >= p.BrowseReady)
                        {
                            OrderDishes(world, plan, menu, p, ref nextDishId, rng, stations, complexityPenaltyBp, menuMedianPrice);
                            if (p.Dishes.Count == 0) { p.State = PState.NoOrder; p.LeaveMin = t; seatsFree += p.Size; }
                            else { p.State = PState.Cooking; p.OrderMin = t; }
                        }
                        break;
                    case PState.Cooking:
                        // service sample
                        p.ServiceScoreAccum += ServiceScore(fohRatioBp); p.ServiceScoreSamples++;
                        // walkout if food too slow
                        if (t - p.OrderMin > p.PatienceFood)
                        {
                            p.State = PState.WalkedFood; p.LeaveMin = t; seatsFree += p.Size; serviceFailures++;
                            break;
                        }
                        // delivery when all dishes done
                        if (p.Dishes.All(d => d.Done))
                        {
                            if (p.ReadyMin < 0) p.ReadyMin = t;
                            int deliveryDelay = DeliveryBaseMin + (fohRatioBp >= FixedMath.Bp ? 0 : FixedMath.Clamp((FixedMath.Bp - fohRatioBp) / 2000, 0, 6));
                            if (t >= p.ReadyMin + deliveryDelay)
                            {
                                // Course-scaled dining: a multi-course meal occupies the seat longer than a
                                // single-course one (MED-ECON-1). Deterministic from the party's own dishes.
                                p.DeliverMin = t; p.EatUntil = t + Tuning.SeatEatMin(DistinctCourseCount(p) * 10); p.State = PState.Eating;
                                ApplyHoldingLoss(p);
                                ticketTimeSum += (p.DeliverMin - p.OrderMin); ticketTimeCount++;
                            }
                        }
                        break;
                    case PState.Eating:
                        p.ServiceScoreAccum += ServiceScore(fohRatioBp); p.ServiceScoreSamples++;
                        if (t >= p.EatUntil)
                        {
                            // pay for delivered dishes; a botched (failed) dish is comped -> no revenue,
                            // but its ingredients were still consumed. Execution has economic teeth.
                            foreach (var d in p.Dishes) if (!d.Failed) p.Paid += new Money(menu[d.Recipe.Id]);
                            revenue += p.Paid;
                            p.State = PState.Paid; p.LeaveMin = t; seatsFree += p.Size;
                        }
                        break;
                }
            }
            active.RemoveAll(p => p.State is PState.Paid or PState.WalkedFood or PState.NoOrder);

            // 4) station production
            foreach (var st in stations)
            {
                if (st.Crew.Count == 0) { if (st.Queue.Count > st.PeakQueue) st.PeakQueue = st.Queue.Count; continue; }
                for (int s = 0; s < st.Slots.Length; s++)
                {
                    var cook = st.Crew[s % st.Crew.Count]; // slots map round-robin to cooks
                    if (st.Slots[s] == null && st.Queue.Count > 0)
                    {
                        var d = st.Queue.Dequeue();
                        d.Started = true; d.EmpId = cook.Id;
                        st.Slots[s] = d;
                        options.DequeueTrace?.Add(d.Id); // diagnostic only; FIFO order assertion
                    }
                    var dish = st.Slots[s];
                    if (dish != null)
                    {
                        st.BusySlotMinutes++;
                        var emp = cook;
                        int fit = emp.StationFit[(int)st.Id];
                        int effSpeed = emp.SpeedBp * fit / 1000;
                        dish.WorkDone += effSpeed;
                        if (dish.WorkDone >= dish.WorkNeeded)
                        {
                            FinishDish(world, dish, emp, st, complexityPenaltyBp, rng, ref serviceFailures);
                            dish.DoneMin = t;
                            ingredientCost += new Money(dish.Recipe.IngredientCostCents);
                            st.Produced++;
                            st.Slots[s] = null;
                        }
                    }
                }
                st.SlotMinutesTotal += st.Slots.Length;
                if (st.Queue.Count > st.PeakQueue) st.PeakQueue = st.Queue.Count;
            }

            if (options.CaptureLog && (t % 15 == 0 || t == scenario.ServiceMinutes))
                log.Add(SnapshotLine(t, active, waiting, stations, revenue));

            // termination: after arrivals stop and nobody is active/waiting
            if (t >= scenario.ServiceMinutes && active.Count == 0 && waiting.Count == 0) break;
        }

        // any parties still unfinished at tail => lost to wait
        foreach (var p in active) { if (p.State != PState.Paid) { p.State = PState.WalkedFood; serviceFailures++; } }

        return Finalize(world, scenario, plan, seed, allParties, stations, working, fohCrew,
            revenue, ingredientCost, complexityPenaltyBp, serviceFailures,
            ticketTimeCount == 0 ? 0 : (int)(ticketTimeSum / ticketTimeCount),
            demandGenerated, captured, menu, log);
    }

    // ---- helpers ----

    private static Party MakeParty(M0World world, MarketScenario sc, int[] compositionBp, long pid, int t, RngStreams rng)
    {
        var r = rng.For(RngStream.Party, pid);
        // segment by the menu-responsive CAPTURED composition (who this plan actually attracts), not the raw
        // market pool. Roll against the composition's own total so a non-normalized mix samples correctly.
        int total = 0; for (int s = 0; s < compositionBp.Length; s++) total += compositionBp[s];
        SegmentId seg = SegmentId.ValueLunch;
        if (total > 0)
        {
            int roll = r.NextInt(total); int acc = 0;
            for (int s = 0; s < compositionBp.Length; s++) { acc += compositionBp[s]; if (roll < acc) { seg = (SegmentId)s; break; } }
        }
        var def = world.Segment(seg);
        int size = PickSize(sc.PartySizeMeanX10, ref r);
        long budget = def.BudgetPerCoverCents + r.Jitter((int)(def.BudgetPerCoverCents / 6));
        return new Party
        {
            Id = pid, Seg = seg, Size = size, BudgetPerCover = Math.Max(500, budget),
            PatienceSeat = Math.Max(3, def.PatienceSeatingMin + r.Jitter(4)),
            PatienceFood = Math.Max(6, def.PatienceFoodMin + r.Jitter(6)),
            ArriveMin = t
        };
    }

    private static int PickSize(int meanX10, ref SplitMix64 r)
    {
        int[] w = meanX10 <= 18 ? new[] { 35, 45, 12, 8 }
                : meanX10 <= 24 ? new[] { 15, 50, 20, 15 }
                : new[] { 8, 32, 25, 35 };
        int tot = w[0] + w[1] + w[2] + w[3];
        int d = r.NextInt(tot);
        if (d < w[0]) return 1; d -= w[0];
        if (d < w[1]) return 2; d -= w[1];
        if (d < w[2]) return 3; return 4;
    }

    private void OrderDishes(M0World world, ServicePlan plan, Dictionary<int, long> menu, Party p,
        ref long nextDishId, RngStreams rng, St[] stations, int complexityPenaltyBp, long menuMedianPrice)
    {
        var seg = world.Segment(p.Seg);
        var choice = rng.For(RngStream.Choice, p.Id);
        var byCourse = plan.Menu.Select(m => world.Recipe(m.RecipeId)).GroupBy(r => r.Course)
            .ToDictionary(g => g.Key, g => g.ToList());
        for (int cover = 0; cover < p.Size; cover++)
        {
            // A cover spends against its per-cover budget: each course must fit the remaining budget
            // (affordability), so budget-constrained segments (value lunch) cannot buy a premium meal.
            long rem = p.BudgetPerCover;
            // main (always attempted)
            var main = PickBest(byCourse, Course.Main, seg, menu, ref choice, menuMedianPrice, rem);
            if (main == null) continue; // this cover finds no acceptable/affordable main
            AddDish(world, p, main, menu, ref nextDishId, stations, complexityPenaltyBp);
            rem -= menu[main.Id];
            // starter
            if (choice.Chance(seg.StarterProbBp, FixedMath.Bp))
            {
                var st = PickBest(byCourse, Course.Starter, seg, menu, ref choice, menuMedianPrice, rem);
                if (st != null) { AddDish(world, p, st, menu, ref nextDishId, stations, complexityPenaltyBp); rem -= menu[st.Id]; }
            }
            // dessert
            if (choice.Chance(seg.DessertProbBp, FixedMath.Bp))
            {
                var de = PickBest(byCourse, Course.Dessert, seg, menu, ref choice, menuMedianPrice, rem);
                if (de != null) { AddDish(world, p, de, menu, ref nextDishId, stations, complexityPenaltyBp); rem -= menu[de.Id]; }
            }
        }
    }

    /// <summary>Median menu price (upper-middle for even counts), for menu-positioning coherence.</summary>
    private static long MedianPrice(IReadOnlyList<MenuItem> items)
    {
        if (items.Count == 0) return 0;
        var prices = items.Select(m => m.PriceCents).OrderBy(x => x).ToList();
        return prices[prices.Count / 2];
    }

    // Weighted-probabilistic choice: diners spread across acceptable dishes by utility (appeal x price
    // fit), rather than everyone ordering the single best dish. This spreads station load realistically
    // and is why a one-standout menu concentrates pressure while a coherent menu balances it.
    private static RecipeDef? PickBest(Dictionary<Course, List<RecipeDef>> byCourse, Course course,
        SegmentDef seg, Dictionary<int, long> menu, ref SplitMix64 choice, long menuMedianPrice, long remainingBudget)
    {
        if (!byCourse.TryGetValue(course, out var list) || list.Count == 0) return null;
        var weights = new long[list.Count];
        long total = 0;
        for (int i = 0; i < list.Count; i++)
        {
            var r = list[i];
            int appeal = r.Appeal[(int)seg.Id];
            long price = menu[r.Id];
            // absolute single-service price resistance vs willingness-to-pay for this dish (anchored to its
            // suggested price + quality, so a uniformly overpriced menu cannot dodge it via its own median).
            int priceFit = PriceModel.ResistBp(price, PriceModel.Wtp(r, seg), seg.PriceSensitivityBp);
            // affordability: can this cover still afford this dish out of its remaining budget? Budget-bound
            // segments (value lunch) cannot buy premium meals regardless of per-dish worth; lax-budget
            // segments (enthusiasts) are barely constrained. Smooth (no cliff), segment-scaled.
            int afford = PriceModel.AffordBp(price, remainingBudget, seg.PriceSensitivityBp);
            int novelty = 1000 - Math.Abs(seg.NoveltyPreference - r.PrepComplexity);
            int u = (int)FixedMath.MulDivRound((long)appeal * priceFit, 1, FixedMath.Bp) + novelty / 40;
            u = (int)FixedMath.MulDivRound(u, afford, FixedMath.Bp);
            long w = u < Tuning.MinOrderUtility ? 0 : (long)u * u; // square sharpens preference but still spreads
            // menu-positioning coherence: a dish priced far above the menu's own median tier is ordered
            // less (diner skepticism), scaled by segment. Exactly identity at/below the threshold ratio.
            if (w > 0)
            {
                int coherenceBp = Tuning.CoherenceWeightBp(price, menuMedianPrice, seg.PriceSensitivityBp);
                if (coherenceBp != FixedMath.Bp) w = FixedMath.MulDivRound(w, coherenceBp, FixedMath.Bp);
            }
            weights[i] = w; total += w;
        }
        if (total <= 0) return null;
        long pick = choice.NextInt((int)Math.Min(total, int.MaxValue - 1));
        long acc = 0;
        for (int i = 0; i < list.Count; i++) { acc += weights[i]; if (pick < acc) return list[i]; }
        return list[^1];
    }

    private void AddDish(M0World world, Party p, RecipeDef r, Dictionary<int, long> menu,
        ref long nextDishId, St[] stations, int complexityPenaltyBp)
    {
        int workNeeded = (int)FixedMath.MulDivRound((long)r.ActiveMinutes * FixedMath.Bp,
            FixedMath.Bp + complexityPenaltyBp, FixedMath.Bp);
        var d = new Dish { Id = nextDishId++, Recipe = r, Party = p, WorkNeeded = workNeeded };
        p.Dishes.Add(d);
        stations[(int)r.Station].Queue.Enqueue(d);
    }

    private void FinishDish(M0World world, Dish d, EmployeeDef emp, St st, int complexityPenaltyBp,
        RngStreams rng, ref int serviceFailures)
    {
        int fit = emp.StationFit[(int)st.Id];
        int effSkill = emp.QualitySkill * fit / 1000;
        int skillRatioBp = (int)FixedMath.MulDivRound(effSkill, FixedMath.Bp, Math.Max(1, d.Recipe.Difficulty));
        int q = (int)FixedMath.MulDivRound(d.Recipe.QualityCeiling, FixedMath.Clamp(skillRatioBp, 0, FixedMath.Bp), FixedMath.Bp);
        var ex = rng.For(RngStream.Execution, d.Id);
        q += ex.Jitter(40);
        // mistake: unreliability + complexity + station overload
        int overloadBp = FixedMath.Clamp(st.Queue.Count * 300, 0, 3000);
        var inc = rng.For(RngStream.Incident, d.Id);
        int mistakeBp = (FixedMath.Bp - emp.ReliabilityBp) + complexityPenaltyBp / 2 + overloadBp;
        if (inc.Chance(mistakeBp, FixedMath.Bp)) { q = q * 3 / 10; d.Failed = true; serviceFailures++; }
        d.RawQuality = FixedMath.Milli(q);
        d.Quality = d.RawQuality;
        d.Done = true; // DoneMin is stamped by the station loop with the current minute
    }

    /// <summary>Distinct courses present in a party's order (0..3), deterministic and size-independent — a
    /// 4-top all ordering mains is a one-course meal, a solo diner with starter+main+dessert is three.</summary>
    private static int DistinctCourseCount(Party p)
    {
        bool s = false, m = false, d = false;
        foreach (var dish in p.Dishes)
        {
            if (dish.Recipe.Course == Course.Starter) s = true;
            else if (dish.Recipe.Course == Course.Main) m = true;
            else if (dish.Recipe.Course == Course.Dessert) d = true;
        }
        return (s ? 1 : 0) + (m ? 1 : 0) + (d ? 1 : 0);
    }

    private static void ApplyHoldingLoss(Party p)
    {
        // A dish that finished well before the whole party's meal was delivered has been "held":
        // decay its quality by the time held beyond its holding tolerance.
        foreach (var d in p.Dishes)
        {
            // conservative: if the party waited notably longer than this dish's tolerance, apply a modest loss
            int held = Math.Max(0, (p.DeliverMin - p.OrderMin) - d.Recipe.HoldingToleranceMin - d.Recipe.ActiveMinutes);
            if (held > 0) d.Quality = FixedMath.Milli(d.Quality - Math.Min(400, held * HoldingDecayPerMin));
        }
    }

    private static int ServiceScore(int fohRatioBp)
    {
        // ratio >= 100% => strong service; understaffed => low; no FOH => near zero.
        if (fohRatioBp <= 0) return 60;
        return FixedMath.Clamp(200 + fohRatioBp / 14, 0, 1000);
    }

    private static string SnapshotLine(int t, List<Party> active, List<Party> waiting, St[] st, Money rev)
    {
        int cooking = active.Count(p => p.State == PState.Cooking);
        string q = string.Join(" ", st.Select(s => $"{s.Id}:{s.Queue.Count}"));
        return $"t={t,3}  seated={active.Count,2}  queue={waiting.Count,2}  cooking={cooking,2}  tickets[{q}]  rev={rev}";
    }

    private ServiceResult Finalize(M0World world, MarketScenario sc, ServicePlan plan, ulong seed,
        List<Party> parties, St[] stations, List<EmployeeDef> working, List<EmployeeDef> fohCrew,
        Money revenue, Money ingredientCost, int complexityPenaltyBp, int serviceFailures,
        int avgTicketTime, int demandGenerated, CapturedDemand captured, Dictionary<int, long> menu, List<string> log)
    {
        // satisfaction per party
        foreach (var p in parties) ComputeSatisfaction(world, p);

        int served = parties.Count(p => p.State == PState.Paid);
        int covers = parties.Where(p => p.State == PState.Paid).Sum(p => p.Size);
        int lostCap = parties.Count(p => p.State == PState.WalkedSeat);
        int lostWait = parties.Count(p => p.State == PState.WalkedFood);
        int lostMenu = parties.Count(p => p.State == PState.NoOrder);

        Money labor = Money.Zero;
        foreach (var e in working) labor += new Money(e.WageCents);
        Money overhead = world.FixedOverheadPerService;
        Money contribution = revenue - ingredientCost - labor - overhead;

        // dish outcomes
        var dishOut = new List<DishOutcome>();
        foreach (var item in plan.Menu.OrderBy(m => m.RecipeId))
        {
            var r = world.Recipe(item.RecipeId);
            var dishes = parties.SelectMany(p => p.Dishes).Where(d => d.Recipe.Id == r.Id).ToList();
            int ordered = dishes.Count;
            int produced = dishes.Count(d => d.Done); // dishes that actually consumed ingredients
            var deliveredDishes = parties.Where(p => p.State == PState.Paid).SelectMany(p => p.Dishes).Where(d => d.Recipe.Id == r.Id).ToList();
            int delivered = deliveredDishes.Count;
            int deliveredPaid = deliveredDishes.Count(d => !d.Failed); // comped failures earn nothing
            int failed = dishes.Count(d => d.Failed);
            int avgQ = deliveredDishes.Count == 0 ? 0 : (int)(deliveredDishes.Sum(d => (long)d.Quality) / deliveredDishes.Count);
            Money rev = new Money(menu[r.Id]) * deliveredPaid;
            Money ing = new Money(r.IngredientCostCents) * produced; // ingredient cost reconciles to the accumulator
            dishOut.Add(new DishOutcome(r.Id, r.Name, r.Course, ordered, delivered, failed, avgQ, rev, ing, rev - ing));
        }

        // segment outcomes
        var segOut = new List<SegmentOutcome>();
        foreach (var seg in world.Segments)
        {
            var ps = parties.Where(p => p.Seg == seg.Id && (p.State == PState.Paid || p.State == PState.WalkedFood)).ToList();
            var paid = ps.Where(p => p.State == PState.Paid).ToList();
            int cov = paid.Sum(p => p.Size);
            int Avg(Func<Party, int> f) => ps.Count == 0 ? 0 : (int)(ps.Sum(p => (long)f(p)) / ps.Count);
            segOut.Add(new SegmentOutcome(seg.Id, seg.Name, ps.Count, cov,
                Avg(p => p.SatOverall), Avg(p => p.SatFood), Avg(p => p.SatWait), Avg(p => p.SatService), Avg(p => p.SatValue)));
        }

        // station outcomes
        var stOut = new List<StationOutcome>();
        foreach (var st in stations)
        {
            int util = st.SlotMinutesTotal == 0 ? 0 : (int)FixedMath.MulDivRound(st.BusySlotMinutes, FixedMath.Bp, st.SlotMinutesTotal);
            stOut.Add(new StationOutcome(st.Id, st.Id.ToString(), util, st.PeakQueue, st.Produced, st.Crew.Count));
        }

        // employee utilization (kitchen: share of dishes; foh: load proxy). Simplified: working=busy proportional.
        var empUtil = new List<EmployeeUtil>();
        foreach (var (empId, asg) in plan.Assignments.OrderBy(kv => kv.Key))
        {
            if (asg == Assignment.Off) continue;
            var e = world.Employee(empId);
            int util;
            if (asg == Assignment.FrontOfHouse)
                util = FixedMath.Clamp((int)FixedMath.MulDivRound(parties.Count(p => p.OrderMin >= 0), FixedMath.Bp, Math.Max(1, fohCrew.Count * 30)), 0, FixedMath.Bp);
            else
            {
                var st = stations[(int)Stations.ToStation(asg)!.Value];
                util = st.SlotMinutesTotal == 0 ? 0 : (int)FixedMath.MulDivRound(st.BusySlotMinutes, FixedMath.Bp, st.SlotMinutesTotal);
            }
            empUtil.Add(new EmployeeUtil(empId, e.Name, asg, util));
        }

        // per-segment attraction (H-LEG-1): realized pool / consideration / arrival mix, so the demand model is
        // visible after service and can be compared with the forecast's expected mix.
        int nSeg = sc.SegmentMixBp.Length;
        var arrivedBySeg = new int[nSeg];
        foreach (var p in parties) arrivedBySeg[(int)p.Seg]++;
        int totalArrived = 0; foreach (var v in arrivedBySeg) totalArrived += v;
        var attraction = new List<SegmentAttraction>(nSeg);
        for (int s = 0; s < nSeg; s++)
        {
            var seg = world.Segment((SegmentId)s);
            int pool = (int)FixedMath.MulDivRound(sc.ExpectedArrivals, sc.SegmentMixBp[s], FixedMath.Bp);
            int comp = totalArrived > 0 ? (int)FixedMath.MulDivRound(FixedMath.Bp, arrivedBySeg[s], totalArrived) : 0;
            attraction.Add(new SegmentAttraction((SegmentId)s, seg.Name, pool, captured.ConsiderationBp[s], comp, arrivedBySeg[s]));
        }

        // causal summary — attribute the PRIMARY loss by MEASURED lost contribution per channel, using
        // this service's own marginal contribution-per-cover as the estimate. Utilization is reported as
        // a SECONDARY operational warning only; a busy station is a condition, not proof of the largest loss.
        int lostSeatCovers = parties.Where(p => p.State == PState.WalkedSeat).Sum(p => p.Size);
        int lostWaitCovers = parties.Where(p => p.State == PState.WalkedFood).Sum(p => p.Size);
        int lostMenuCovers = parties.Where(p => p.State == PState.NoOrder).Sum(p => p.Size);
        long cpc = covers == 0 ? 0 : contribution.Cents / covers;
        long cpcFloored = Math.Max(0, cpc);                 // a loss-making marginal cover is not a "business loss"
        int avgSizeX1000 = served == 0 ? 0 : (int)((long)covers * 1000 / served);
        int compedCount = parties.Where(p => p.State == PState.Paid).SelectMany(p => p.Dishes).Count(d => d.Failed);
        long compLossCents = parties.Where(p => p.State == PState.Paid).SelectMany(p => p.Dishes)
            .Where(d => d.Failed).Sum(d => menu[d.Recipe.Id]);
        // Weak demand = ABNORMALLY low conversion (menu/pricing repelling visits), not normal attrition.
        // Only the shortfall below ~70% of the market's potential counts, so a well-fitted 62%-converting
        // menu is not misread as "weak demand".
        int weakDemandParties = Math.Max(0, (int)FixedMath.MulDivRound(sc.ExpectedArrivals, Tuning.WeakDemandCaptureFloorBp, FixedMath.Bp) - demandGenerated);
        int weakDemandCovers = (int)((long)weakDemandParties * Math.Max(1000, avgSizeX1000) / 1000);
        long seatLoss = lostSeatCovers * cpcFloored;
        long kitchenLoss = lostWaitCovers * cpcFloored + compLossCents;
        long menuLoss = lostMenuCovers * cpcFloored;
        long weakLoss = weakDemandCovers * cpcFloored;
        // Wrong-mix OPPORTUNITY cost (H-LEG-1): the market offered a higher-spend segment that the plan
        // under-attracted (its arrival share below its pool share) while the operation otherwise ran fine. This
        // is a composition mismatch, not a party bucket, so it never double-counts the disjoint loss channels.
        long wrongMixLoss = 0; string wrongMixSeg = "";
        {
            long avgBudget = 0;
            for (int s = 0; s < nSeg; s++) avgBudget += (long)sc.SegmentMixBp[s] * world.Segment((SegmentId)s).BudgetPerCoverCents;
            avgBudget /= FixedMath.Bp;
            int h = -1; long hb = 0;
            for (int s = 0; s < nSeg; s++) { long b = world.Segment((SegmentId)s).BudgetPerCoverCents; if (sc.SegmentMixBp[s] > 0 && b > hb) { hb = b; h = s; } }
            if (h >= 0 && attraction[h].CompositionBp < sc.SegmentMixBp[h] && cpcFloored > 0)
            {
                long underParties = (long)demandGenerated * (sc.SegmentMixBp[h] - attraction[h].CompositionBp) / FixedMath.Bp;
                long underCovers = underParties * Math.Max(1000, avgSizeX1000) / 1000;
                long spendGap = Math.Max(0, hb - avgBudget);
                wrongMixLoss = underCovers * spendGap * 6000 / FixedMath.Bp; // ~60% gross margin on the missed higher spend
                wrongMixSeg = world.Segment((SegmentId)h).Name;
            }
        }
        var (primaryCause, bottleneck, pressureStation) = DiagnoseBottleneck(sc, demandGenerated, cpcFloored,
            seatLoss, kitchenLoss, menuLoss, weakLoss, wrongMixLoss, wrongMixSeg,
            lostCap, lostWait, lostMenu, compedCount, compLossCents, stOut, avgTicketTime);
        int mostProfit = dishOut.Count == 0 ? -1 : dishOut.OrderByDescending(d => d.Contribution.Cents).ThenBy(d => d.RecipeId).First().RecipeId;
        int leastUseful = dishOut.Count == 0 ? -1 : dishOut.OrderBy(d => d.Delivered == 0 ? long.MinValue : d.Contribution.Cents).ThenBy(d => d.RecipeId).First().RecipeId;
        int overallSat = covers == 0 ? 0 : (int)(parties.Where(p => p.State == PState.Paid).Sum(p => (long)p.SatOverall * p.Size) / covers);

        ulong checksum = ComputeChecksum(revenue, ingredientCost, labor, overhead, contribution,
            served, covers, lostCap, lostWait, lostMenu, serviceFailures, avgTicketTime, overallSat, dishOut, segOut, stOut, empUtil);

        return new ServiceResult(sc.Id, plan.Name, seed,
            demandGenerated, served, covers, lostCap, lostWait, lostMenu,
            revenue, ingredientCost, labor, overhead, contribution,
            avgTicketTime, serviceFailures, complexityPenaltyBp,
            dishOut, segOut, attraction, stOut, empUtil,
            primaryCause, bottleneck, mostProfit, leastUseful, pressureStation, overallSat, checksum, log);
    }

    private static void ComputeSatisfaction(M0World world, Party p)
    {
        if (p.State == PState.WalkedFood) { p.SatFood = p.SatWait = p.SatService = p.SatValue = 120; p.SatOverall = 120; return; }
        if (p.State != PState.Paid) return;
        var seg = world.Segment(p.Seg);
        int avgQ = p.Dishes.Count == 0 ? 0 : (int)(p.Dishes.Sum(d => (long)d.Quality) / p.Dishes.Count);
        p.SatFood = Meet(avgQ, seg.QualityExpectation);
        int waitExp = (p.SeatMin - p.ArriveMin) + (p.DeliverMin - p.OrderMin);
        int waitBudget = Math.Max(1, p.PatienceSeat + p.PatienceFood);
        p.SatWait = FixedMath.Clamp(1050 - waitExp * 1000 / waitBudget, 50, 1000);
        p.SatService = p.ServiceScoreSamples == 0 ? 500 : (int)(p.ServiceScoreAccum / p.ServiceScoreSamples);
        long pricePerCover = p.Size == 0 ? 0 : p.Paid.Cents / p.Size;
        int ratioBp = (int)FixedMath.Clamp(FixedMath.MulDivRound(seg.BudgetPerCoverCents, FixedMath.Bp, Math.Max(1, pricePerCover)), 3000, 20000);
        int valueQuality = (int)FixedMath.MulDivRound(avgQ, ratioBp, FixedMath.Bp);
        p.SatValue = Meet(valueQuality, seg.QualityExpectation);
        // salient-moment weighting: pull the weighted average toward the worst dimension
        Span<int> dims = stackalloc int[] { p.SatFood, p.SatWait, p.SatService, p.SatValue };
        Span<int> wts = stackalloc int[] { seg.WFood, seg.WWait, seg.WService, seg.WValue };
        int wavg = FixedMath.WeightedAvg(dims, wts);
        int min = Math.Min(Math.Min(p.SatFood, p.SatWait), Math.Min(p.SatService, p.SatValue));
        p.SatOverall = (wavg * 6 + min * 4) / 10;
    }

    private static int Meet(int actual, int expected)
        => FixedMath.Clamp(650 + (actual - expected) * 700 / 1000, 40, 1000);

    private const int LateTicketMinutes = 25; // above this, the busiest station is judged to have delayed orders

    // Two-tier attribution: TIER 1 ranks channels by measured lost CONTRIBUTION (comparable cents);
    // TIER 2 reports the busiest station as a condition/warning, never as the primary loss on its own.
    private static (string primaryCause, string text, StationId busiest) DiagnoseBottleneck(
        MarketScenario sc, int demandGenerated, long cpcFloored,
        long seatLoss, long kitchenLoss, long menuLoss, long weakLoss, long wrongMixLoss, string wrongMixSeg,
        int lostCap, int lostWait, int lostMenu, int compedCount, long compLossCents,
        List<StationOutcome> st, int avgTicketMin)
    {
        var peak = st.OrderByDescending(s => s.UtilizationBp).ThenBy(s => (int)s.Id).First();

        // Choose the primary channel by MEASURED harm, across THREE demand-side channels (weak-attraction =
        // too few, wrong-mix = wrong crowd, purchase-conversion = arrived-but-didn't-order) and the operational
        // channels (seating, kitchen). Each reads a DISJOINT slice so no party/contribution is double-counted:
        // weak-attraction = parties never generated; wrong-mix = a composition opportunity cost; purchase =
        // NoOrder; seating = WalkedSeat; kitchen = WalkedFood + comps. When the service earns positive marginal
        // contribution, rank by lost contribution; when loss-making (cpc<=0) rank by raw counts.
        // Deterministic tie order: seating, kitchen, purchase-conversion, weak-attraction, wrong-mix.
        string cause;
        if (cpcFloored > 0)
        {
            long maxLoss = Math.Max(Math.Max(Math.Max(seatLoss, kitchenLoss), Math.Max(menuLoss, weakLoss)), wrongMixLoss);
            if (maxLoss == 0) cause = "none";
            else if (seatLoss == maxLoss) cause = "seating";
            else if (kitchenLoss == maxLoss) cause = "kitchen";
            else if (menuLoss == maxLoss) cause = "purchase-conversion";
            else if (weakLoss == maxLoss) cause = "weak-attraction";
            else cause = "wrong-mix";
        }
        else
        {
            int maxCount = Math.Max(Math.Max(lostCap, lostWait + compedCount), Math.Max(lostMenu, weakDemandCount(sc, demandGenerated)));
            if (maxCount == 0) cause = "none";
            else if (lostCap == maxCount) cause = "seating";
            else if (lostWait + compedCount == maxCount) cause = "kitchen";
            else if (lostMenu == maxCount) cause = "purchase-conversion";
            else cause = "weak-attraction";
        }

        string busyStr = $"the {peak.Id} station ran at {peak.UtilizationBp / 100}% (peak queue {peak.PeakQueue})";
        bool busyDelayed = avgTicketMin > LateTicketMinutes && lostWait > 0;

        string primary = cause switch
        {
            "seating" => $"Primary loss: seating turned away {lostCap} parties at the door (~{new Money(seatLoss)} of lost contribution). More seats or faster table turns would recover the most.",
            "kitchen" => $"Primary loss: the kitchen could not keep pace — {lostWait} parties walked out waiting and {compedCount} dishes were comped (~{new Money(kitchenLoss)} of lost contribution). {Cap(busyStr)} was the tightest point.",
            "purchase-conversion" => $"Primary loss: {lostMenu} seated parties found nothing acceptable to order (~{new Money(menuLoss)} of lost contribution). Customers arrived but the menu's dishes or prices did not convert them.",
            "weak-attraction" => $"Primary demand issue: weak attraction — only {demandGenerated} parties considered a visit versus roughly {sc.ExpectedArrivals} the market could yield. Menu appeal or expected meal price kept people away.",
            "wrong-mix" => $"Primary demand issue: wrong mix — the plan under-attracted {wrongMixSeg.ToLowerInvariant()}, the market's higher-spending crowd (~{new Money(wrongMixLoss)} of missed contribution), while filling the room with a lower-value crowd. The operation ran fine; the menu attracted the wrong customers for this market.",
            _ => "Balanced service: demand was met within capacity with no dominant loss channel.",
        };

        // Secondary operational warning — only when it adds information beyond the primary line.
        string secondary = "";
        if (cause != "kitchen" && cause != "none")
            secondary = $" Secondary: {busyStr}{(busyDelayed ? ", and it delayed some orders" : " — high utilization, but not the largest loss")}.";

        return (cause, primary + secondary, peak.Id);
    }

    private static int weakDemandCount(MarketScenario sc, int demandGenerated)
        => Math.Max(0, (int)FixedMath.MulDivRound(sc.ExpectedArrivals, Tuning.WeakDemandCaptureFloorBp, FixedMath.Bp) - demandGenerated);

    private static string Cap(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);

    private static ulong ComputeChecksum(Money rev, Money ing, Money lab, Money oh, Money contr,
        int served, int covers, int lostCap, int lostWait, int lostMenu, int fails, int ticket, int sat,
        List<DishOutcome> dishes, List<SegmentOutcome> segs, List<StationOutcome> stations, List<EmployeeUtil> emps)
    {
        ulong h = 1469598103934665603UL;
        void M(long v) { unchecked { for (int i = 0; i < 8; i++) { h ^= (byte)(v >> (i * 8)); h *= 1099511628211UL; } } }
        M(rev.Cents); M(ing.Cents); M(lab.Cents); M(oh.Cents); M(contr.Cents);
        M(served); M(covers); M(lostCap); M(lostWait); M(lostMenu); M(fails); M(ticket); M(sat);
        foreach (var d in dishes.OrderBy(x => x.RecipeId)) { M(d.RecipeId); M(d.Ordered); M(d.Delivered); M(d.Failed); M(d.AvgQuality); M(d.Revenue.Cents); }
        foreach (var s in segs.OrderBy(x => (int)x.Id)) { M((int)s.Id); M(s.Parties); M(s.Covers); M(s.AvgSatisfaction); }
        foreach (var s in stations.OrderBy(x => (int)x.Id)) { M((int)s.Id); M(s.UtilizationBp); M(s.DishesProduced); M(s.PeakQueue); }
        foreach (var e in emps.OrderBy(x => x.EmployeeId)) { M(e.EmployeeId); M(e.UtilizationBp); }
        return h;
    }
}
