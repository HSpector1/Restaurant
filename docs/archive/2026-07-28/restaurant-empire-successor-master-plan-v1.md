# Restaurant Empire Successor
## Master Pre-Production, Systems Design, and Technical Architecture Plan

**Document status:** Pre-production charter  
**Purpose:** Define what must be proven, designed, and locked before production implementation begins.  
**Default team assumption:** One or two creators directing AI coding agents.  
**Default launch assumption:** Premium, single-player, desktop-first management simulation.  
**Working rule:** No assumption in this document is permanent merely because it is detailed. Every high-cost assumption has a named proof gate.

---

# 0. Executive Decision

## The proposed definitive fantasy

> **I build one distinctive restaurant whose menu, people, layout, and service work as a coherent machine—and then turn that hard-won operating model into a culinary empire.**

This is the project's locked design spine unless player research disproves it.

It unifies three fantasies that would otherwise compete:

1. **Chef-owner:** I create dishes, develop chefs, and establish a culinary identity.
2. **Restaurant operator:** I solve the live operational puzzle of turning demand into excellent service and profit.
3. **Empire builder:** I standardize, delegate, diversify, and expand without losing what made the original restaurant special.

These are not three separate games played simultaneously. They are stages of one career:

```text
Founder-Chef
→ Hands-on Operator
→ Restaurateur
→ Multi-unit Leader
→ Restaurant Group Architect
```

The player should feel increasing leverage as the organization grows. Early play is about direct decisions. Later play is about policies, people, systems, and capital allocation.

## The central product question

> **Can menu, pricing, staffing, and capacity decisions create multiple understandable and viable restaurant strategies, with visible consequences that make players want to revise their plan and run another service?**

This question must be answered before detailed art, multiple cities, a campaign, hundreds of recipes, or a restaurant empire are built.

## The first non-negotiable proof

Build a headless service laboratory in which the player can:

1. Inspect a restaurant and local demand.
2. Choose a menu.
3. Set prices.
4. Assign staff and kitchen capacity.
5. Run a service.
6. See what happened and why.
7. Change the plan.
8. Run again.

If that loop is not interesting without graphics, no amount of furniture, animation, recipe content, or story will rescue the project.

## The project's core promise

The successor will preserve the original game's best insight:

> **The menu is not a cosmetic list. It is the restaurant's product strategy, production schedule, labor plan, ingredient portfolio, price architecture, and identity.**

The game will modernize everything required to make that insight legible and scalable:

- honest cooking and throughput information;
- server sections and kitchen stations;
- shift scheduling;
- inventory, waste, and supplier tradeoffs;
- causal diagnostics;
- reusable templates;
- actual day-by-day economics;
- manager delegation;
- multiple viable restaurant concepts;
- durable save and simulation architecture.

## What this game is not

It is not:

- a cooking-action game with a thin tycoon layer;
- a furniture-placement game where décor scores overpower operations;
- an accounting spreadsheet with animated customers;
- a life simulator for every employee;
- a city-scale logistics simulator on day one;
- a recipe editor disconnected from customer demand and kitchen execution;
- a faithful copy of every inconvenience in a 2003 game;
- a click-tax game in which scale merely means repeating the same setup.

---

# 1. Planning Method and Governance

The project follows one rule:

> Build the cheapest complete experience that can disprove the idea, let a real player use it, correct only what blocks an honest verdict, and integrate it only when the production game is ready to consume it.

Every milestone must have:

1. Product question.
2. Target player reaction.
3. Authorized scope.
4. Explicit non-goals.
5. Effort cap.
6. Required systems.
7. Placeholder policy.
8. Evidence required.
9. Pass criteria.
10. Stop conditions.
11. Repository boundary.
12. Owner decision.

Every gate ends with one verdict and one action:

```text
Verdict: Fail | Conditional Pass | Pass with Notes | Pass
Action: Continue | Defer | Rewrite | Abandon
```

Only one bounded correction pass is allowed after a gate. New ideas found during the gate go into a visible backlog rather than being secretly added.

## Roles when using AI agents

Keep three roles separate:

- **Builder:** Implements the bounded slice and runs its own technical tests.
- **Independent reviewer:** Uses separate tools and assumptions to try to break the builder's claim.
- **Owner/player tester:** Judges comprehension, feel, temptation, and performance on the real target device.

The builder never grades its own homework.

## Required living documents

Maintain these from the first repository commit:

- `VISION.md`
- `DESIGN_CONTRACT.md`
- `GLOSSARY.md`
- `CURRENT_STATE.md`
- `NEXT_ACTION.md`
- `DECISIONS.md`
- `DEFERRED_BACKLOG.md`
- `CONTENT_PROVENANCE.md`
- `SAVE_SCHEMA.md`
- `BALANCE_TARGETS.md`
- `TEST_SCENARIOS.md`

`NEXT_ACTION.md` must begin with: **Re-confirm that the repository still matches CURRENT_STATE before changing anything.**

---

# 2. Design Philosophy

## Pillar 1 — The menu is the strategy

A menu determines:

- what customers consider ordering;
- which customer segments the restaurant attracts;
- ingredient purchasing and spoilage exposure;
- kitchen-station demand;
- preparation and holding times;
- chef-development priorities;
- average check and contribution margin;
- perceived identity;
- repeat visitation;
- review language;
- the restaurant's ability to absorb peak demand.

A recipe exists only if it creates decisions in several of these areas.

## Pillar 2 — Service is a readable flow problem

The restaurant is a flow network:

```text
Demand
→ Arrival
→ Seating
→ Ordering
→ Ticket release
→ Preparation
→ Course coordination
→ Pass
→ Delivery
→ Eating
→ Payment
→ Review and return behavior
```

The game must show where flow failed. “Service was bad” is not acceptable feedback. The player should see the actual causal chain.

## Pillar 3 — People are both capacity and characters

Employees are not interchangeable production multipliers. They have:

- skills;
- specialties;
- reliability;
- stamina;
- goals;
- wage expectations;
- learning rates;
- leadership;
- limited availability.

However, the game will not simulate private lives in detail unless that creates restaurant decisions. Character systems exist to make staffing, development, retention, and delegation meaningful.

## Pillar 4 — Growth means leverage, not more clicking

A larger organization should create new decisions:

- standardize or localize;
- promote or externally hire;
- centralize or decentralize;
- expand or protect cash;
- preserve a flagship or replicate it;
- build one brand or a portfolio;
- own supply capabilities or stay flexible.

Growth must remove routine work through managers, templates, policies, central purchasing, and reporting.

## Pillar 5 — Thin margins create pressure; the game creates recovery

Real restaurants can operate on extremely narrow margins. The game should preserve the pressure without copying real-world misery exactly.

Players need:

- enough margin for decisions to be legible;
- enough downside for capital choices to matter;
- multiple recovery paths;
- a difference between an operational problem and terminal failure.

The economy should punish repeated bad judgment, not one unlucky dinner rush.

## Pillar 6 — Awareness and satisfaction are different truths

Marketing, location, reputation, novelty, and publicity create visits.

Food, service, value, atmosphere, and expectation fit determine satisfaction and return behavior.

A restaurant can be:

- unknown but excellent;
- famous and disappointing;
- busy but unprofitable;
- profitable but creatively stagnant;
- prestigious but fragile;
- operationally excellent but poorly positioned.

The game must allow all of these stories.

## Pillar 7 — Upgrades unlock capabilities

An upgrade should change what the player can do or how work flows.

Good:

- a combi oven supports several techniques and reduces station contention;
- a walk-in refrigerator permits larger, less frequent deliveries;
- a reservation desk enables deposits and controlled pacing;
- a training kitchen permits practice without disrupting service;
- a commissary centralizes prep across locations;
- a bar adds a new service flow and high-margin product category.

Weak:

- “Premium stove: +5% food quality.”
- “Gold wallpaper: +8 customer happiness.”

## Pillar 8 — The simulation creates stories

The best stories should come from systems:

- the pastry chef who became indispensable after a surprise review;
- a viral promotion that overwhelmed an unready kitchen;
- a supplier failure that forced a successful seasonal special;
- a loyal server promoted into management who saves a second location;
- a flagship whose prestige hides poor economics;
- a cheap neighborhood dish that becomes the group's signature item.

Events should expose or redirect existing pressures rather than act as unrelated random punishment.

## Anti-pillars

The project rejects:

- hidden production times;
- unexplained global ratings;
- mandatory twitch minigames;
- repetitive per-recipe updates across every location;
- pathfinding failures treated as player mistakes;
- false choices where one option always dominates;
- random events with no preparation or recovery;
- expansion that duplicates setup work;
- hundreds of recipes before a dozen create meaningful strategies;
- simulation detail that the player cannot perceive or influence;
- AI agents with magical knowledge;
- UI screens that independently recalculate engine truth.

## Six-test standard for every mechanic

A mechanic is not complete until it passes:

1. **Fantasy:** Does it reinforce the player's role?
2. **Choice:** Are at least two options rational in different contexts?
3. **Truth:** Does one authoritative system calculate the result?
4. **Clarity:** Can a fresh player explain the consequence?
5. **Risk:** Can poor judgment produce a meaningful cost?
6. **Recovery:** Can the player respond without simply restarting?

---

# 3. Competitive Analysis

## 3.1 Restaurant Empire

### Core loop

Build and furnish a restaurant, hire staff, assemble a menu, price dishes, run service, improve ratings, meet campaign goals, acquire recipes and chefs, and eventually operate multiple restaurants.

### Strongest mechanics

- Recipes connect ingredient cost, price, equipment, preparation, quality, and chef mastery.
- Chefs develop knowledge in cuisine/course categories and individual recipes.
- Campaign objectives teach revenue, profitability, service, ratings, chef prestige, and expansion.
- Special customers, suppliers, and competitions make recipe acquisition feel connected to the world.
- The restaurant is both a spatial build and an operating business.

### Why those mechanics work

They create ownership. The player does not merely buy “better food”; the player chooses which dishes the restaurant will become good at making and which chefs will learn them. The same choice affects identity, operations, and finances.

### Weakest mechanics

- Cooking-time indicators can be misleading.
- Pathfinding and staff autonomy make failures hard to diagnose.
- The player lacks enough direct assignment tools.
- Later restaurants require repetitive room and setup work.
- Rating components are too compressed.
- Some recipes are plainly superior, weakening menu diversity.
- The campaign can teach through forced tutorial friction rather than discovery.

### What to preserve

- Recipe-level economics and mastery.
- Chef identity and development.
- Story campaign plus sandbox.
- Cooking competitions and special opportunities.
- Multi-restaurant progression.
- Playful tone.

### What not to copy

- Opaque clocks and hidden formulas.
- One universal restaurant-quality score.
- Repetitive bathroom, kitchen, menu, and supplier setup.
- Random recipe sellers as the primary progression system.
- Staff AI that cannot be directed but still punishes the player.
- Monthly results extrapolated unrealistically from one service.

## 3.2 Restaurant Empire II

### Strongest additions

- More cities, cuisines, recipes, objects, and campaign breadth.
- Coffee and dessert concepts.
- More entertainment and themed-building options.
- Stronger fantasy of a broad hospitality empire.

### Why it underperformed as a model for scale

Breadth arrived without enough leverage. Updating supplier quality or pricing dish-by-dish and restaurant-by-restaurant turns expansion into clerical repetition. Content growth multiplied the weaknesses of the interaction model.

### Lesson

Do not add a second cuisine, concept, or city until the first can be managed through:

- shared templates;
- batch actions;
- policies;
- exception reporting;
- managers;
- reusable menu architectures.

## 3.3 Pizza Connection

### Valuable ideas

- Product creation gives the player authorship.
- City context and competition make the restaurant feel embedded in a market.
- A distinctive, slightly absurd tone creates memorable identity.
- Different business tactics allow more than one route to growth.

### Failure patterns seen in later entries

- Simplifying the city and character systems can remove the series' identity.
- Unclear pizza ratings and pricing make experimentation feel arbitrary.
- Weak AI and balance make product creation cosmetic.
- Delivery, staffing, restaurant size, and inventory can fail to form one coherent economy.

### Lesson

A recipe editor matters only when the simulation can answer:

- Who wants this?
- What does it cost?
- What does it do to production?
- What other items does it cannibalize?
- Why did it succeed or fail?

## 3.4 Chef: A Restaurant Tycoon Game

### Strongest mechanic

The recipe editor gives strong creative ownership through ingredient selection, composition, and menu creation.

### Main weakness

Operational management is too shallow to sustain the fantasy. Without strong schedules, service structure, sections, goals, and long-horizon business pressure, the restaurant can become “set it and watch it.”

### Lesson

Recipe authorship should be retained, but it must feed:

- ingredient cross-utilization;
- station load;
- customer-segment appeal;
- chef capability;
- pricing;
- menu coherence;
- reviews;
- waste.

The editor should create strategic consequences, not merely novelty.

## 3.5 Big Ambitions

### Strongest mechanics

- Granular business ownership.
- Scheduling and staffing.
- Warehouses, purchasing, and delivery.
- Dashboards and automation that eventually reduce routine work.
- The feeling of physically starting small and gaining leverage.

### Weaknesses

- Errands and travel can become friction rather than strategy.
- Late play can devolve into time-skipping while money accumulates.
- Repetition appears when the next meaningful decision is too far away.

### Lesson

Use its transition from manual work to management, but do not force the player to perform routine logistics after the decision is solved. The player may choose delivery frequency and supplier strategy; they should not manually drive every box forever.

## 3.6 Two Point Hospital and Two Point Campus

### Strongest mechanics

- Readable humor and strong visual communication.
- Scenario-specific constraints that change strategy.
- Room templates and approachable building.
- Staff traits and training that create stories.
- A clear escalation from simple operation to interconnected systems.

### Weaknesses

- Rebuilding the same basic rooms in every scenario becomes busywork.
- Some objectives become waiting games.
- Repetition appears when the scenario changes targets but not decisions.

### Lesson

Campaign maps need rule changes, not merely larger targets. Templates, unlock carryover, and scenario-specific markets should prevent the first twenty minutes of every location from feeling identical.

## 3.7 Dave the Diver

### Strongest design lesson

Two distinct loops—resource acquisition and restaurant service—feed each other in a clear rhythm. The changing activity prevents fatigue, and recurring characters create emotional investment.

### What not to copy automatically

An action-adventure gathering loop would fundamentally change this project's fantasy and scope. It should not be added merely because variety is good.

### Adaptable lesson

Use cadence variety inside management:

- planning;
- service observation;
- post-service diagnosis;
- staff conversations;
- supplier decisions;
- competitions;
- expansion.

The player needs changes in cognitive mode without leaving the restaurant-management fantasy.

## 3.8 Cook, Serve, Delicious

### Strongest mechanics

- Menu choice changes the physical difficulty and rhythm of service.
- Fast feedback creates mastery.
- Throughput is tactile and legible.
- Harder dishes feel materially different to execute.

### Weaknesses for this project

- Repetition and difficulty can overwhelm players.
- Mistake feedback can feel punitive when causes are unclear.
- Manual execution would compete with the strategic management layer.

### Lesson

A voluntary “chef challenge” or competition mode may later use tactile execution. Normal restaurant success must never depend on the owner personally completing action minigames.

## 3.9 Project Highrise

### Strongest mechanics

- Spatial relationships and service dependencies matter.
- Different tenants create an ecosystem rather than independent rooms.
- Expansion is constrained by utilities, access, and demand.

### Weaknesses

- Delayed satisfaction can be hard to understand.
- Timing exploits can undermine long-horizon management.
- Difficulty can fail to scale with player mastery.

### Lesson

Use adjacency, space, access, and infrastructure, but make delayed effects forecastable and preserve the original decision snapshot.

## 3.10 RimWorld

### Strongest lesson

Agents and incidents are designed to produce stories, not merely to model reality. Character traits matter because they interact with pressure.

### What not to copy

Do not simulate every need, relationship, possession, and emotional state. Restaurant employees need enough personality to affect staffing decisions and stories—not a complete colony-sim psychology model.

### Adaptable lesson

Events should be selected from current state:

- an exhausted team is more vulnerable to a mistake;
- a dissatisfied chef may entertain an offer;
- a strong regular-customer base may rally after a bad review;
- a risky supplier arrangement may fail during a holiday rush.

## 3.11 Factorio

### Strongest mechanics

- Bottlenecks are visible.
- Systems interact predictably.
- Scaling creates new design problems.
- Blueprints preserve solved work.
- Automation converts routine labor into higher-level decisions.

### What not to copy

A restaurant cannot become a pure throughput factory. Hospitality, expectations, atmosphere, identity, and human inconsistency must remain.

### Adaptable lesson

Restaurant service should provide Factorio-like causal readability without turning guests into identical ore:

- station utilization;
- queue length;
- travel distance;
- handoff delays;
- holding loss;
- course synchronization;
- table-turn constraints.

---

# 4. Original Feature-Parity Charter

## Preserve

- Full restaurant construction.
- Recipe-level data.
- Ingredient quality choices.
- Chef cuisine/course/recipe mastery.
- Staff training.
- Menu pricing.
- Restaurant ratings with visible components.
- Campaign and sandbox.
- Special customers and suppliers.
- Cooking contests.
- Multi-location growth.
- Light, characterful narrative tone.

## Modernize

- Staff scheduling.
- Server sections.
- Kitchen stations.
- Host and table-assignment policies.
- Menu editing.
- Supplier updates.
- Camera and selection.
- Pathfinding.
- Save/autosave.
- Tutorials.
- Reports.
- Reusable layouts.
- Restaurant-to-restaurant comparison.

## Deepen

- Customer segments and occasions.
- Restaurant concept and positioning.
- Menu complexity and ingredient cross-utilization.
- Prep, inventory, spoilage, and waste.
- Table mix and reservation pacing.
- Course firing and expediting.
- Staff careers and management bench.
- Reviews, expectations, and repeat visits.
- Competitors and neighborhood change.
- Unit economics and expansion readiness.
- Brand architecture and portfolio strategy.
- Recovery from operational decline.

## Replace

- Misleading cooking clocks.
- A single global quality score.
- Random acquisition as the main recipe system.
- Per-item repetitive supplier edits.
- Manual recreation of standard rooms.
- Twitch contests as the primary competition determinant.
- Artificial “one day equals one month” accounting.
- Staff behavior that is both uncontrollable and unexplained.

## Defer

- Delivery platforms.
- Food trucks.
- Catering.
- Hotels.
- Farming.
- Vertical integration.
- Franchising.
- International regulation.
- Celebrity-media systems.
- Cooperative multiplayer.
- Code mods.
- User-shared building marketplaces.

## Remove

- Unskippable tutorials.
- Content whose only function is numerical inflation.
- Mandatory decorative clutter.
- Objectives that merely require waiting.
- Equipment tiers that provide only generic percentage bonuses.
- Any system that repeats solved work at every new restaurant.

---

# 5. Restaurant Industry Model: Reality Versus Gameplay

## 5.1 Financial reality to preserve

Real full-service restaurants often face food and labor costs near one-third of sales each, leaving narrow margins after occupancy and other operating expenses. The simulation should therefore make these ratios important:

- food cost percentage;
- labor cost percentage;
- prime cost;
- occupancy cost;
- contribution margin;
- cash runway;
- store-level operating profit;
- capital payback.

## 5.2 Financial reality to simplify

A literal recreation of tax, payroll compliance, insurance forms, merchant statements, health-code paperwork, and accounting accruals would add work rather than decisions.

The launch simulation should use:

- cash basis for ordinary service transactions;
- an append-only financial ledger;
- clear daily and weekly reports;
- simplified permits and taxes;
- summarized fixed expenses;
- optional advanced accounting later.

## 5.3 Menu engineering

Traditional menu engineering compares item popularity and contribution margin. The game should include that view but extend it with operational load.

Every dish needs:

- sales volume;
- selling price;
- ingredient cost;
- contribution per sale;
- preparation labor;
- station minutes;
- contribution per constrained station minute;
- ingredient cross-utilization;
- waste exposure;
- customer-segment appeal;
- review association;
- chef mastery;
- holding tolerance.

A “high margin” dish can still be strategically weak if it monopolizes the grill during peak demand.

## 5.4 Revenue management

A restaurant sells time and space as well as food.

Important variables:

- party-size distribution;
- table-size mix;
- average dining duration;
- average check;
- reservation pacing;
- no-show risk;
- walk-in demand;
- daypart;
- table-turn time;
- revenue per available seat-hour;
- value per square-foot-hour.

The game should make a two-top-heavy dining room perform differently from a room dominated by four-tops.

## 5.5 Kitchen workflow

A believable kitchen requires:

```text
Receiving
→ Storage
→ Prep
→ Station mise en place
→ Order release
→ Station production
→ Course synchronization
→ Expediter/pass
→ Food runner/server
→ Table
→ Dish return
→ Washing
```

The simulation does not need to animate every knife cut. It does need to model the constraints that create decisions:

- station capacity;
- batch prep;
- active versus passive cook time;
- sequencing;
- dependencies;
- holding;
- shared equipment;
- skill;
- travel;
- handoffs.

## 5.6 Staffing

Real scheduling balances demand, availability, wages, legal constraints, training, fatigue, and retention. The game should preserve:

- daypart staffing;
- role coverage;
- availability;
- breaks;
- overtime;
- skill mix;
- section size;
- station assignment;
- manager quality;
- workload;
- morale;
- turnover.

It should simplify jurisdiction-specific labor law into configurable policy rules rather than reproduce every statute.

## 5.7 Purchasing and suppliers

Supplier decisions should involve:

- price;
- quality;
- consistency;
- delivery days;
- lead time;
- minimum order;
- credit terms;
- exclusivity;
- seasonality;
- sustainability/prestige;
- substitution risk.

The player chooses policies and exceptions. They should not click through every recipe at every restaurant to update a supplier.

## 5.8 Customer psychology

Customers compare the experience with expectations.

Expectation is influenced by:

- price;
- brand;
- prior visits;
- reviews;
- marketing;
- chef reputation;
- décor;
- occasion;
- stated wait time.

Satisfaction is influenced by:

- food;
- service;
- time;
- accuracy;
- comfort;
- value;
- fit for occasion;
- recovery after a failure.

A modest neighborhood restaurant can delight by exceeding modest expectations. A prestigious flagship can disappoint despite objectively good food.

## 5.9 Reviews and loyalty

Reviews should be memory snapshots, not generic dice rolls.

A customer remembers a small set of salient moments:

- the longest delay;
- the strongest dish;
- a service recovery;
- value;
- atmosphere;
- an unusual event.

Repeat behavior should depend more on fit, consistency, and remembered value than on one universal score.

## 5.10 Expansion

Expansion should test whether the player has created a transferable operating model.

Readiness depends on:

- unit economics;
- cash and debt capacity;
- manager bench;
- chef bench;
- documented menu and prep standards;
- supplier capacity;
- brand strength;
- local market fit;
- owner attention.

Scale amplifies good and bad economics. A second weak unit is not progress.

---

# 6. Player Fantasy and Career Structure

## Stage 1 — Founder-Chef

Player emphasis:

- choose initial concept;
- restore or build a small restaurant;
- author a focused menu;
- hire a tiny team;
- learn service flow;
- survive cash pressure;
- establish one signature.

The player may personally occupy the chef-owner role, but direct action minigames are not required.

## Stage 2 — Operator

Player emphasis:

- schedule shifts;
- assign sections and stations;
- improve prep;
- diagnose queues;
- refine price and menu architecture;
- train staff;
- manage suppliers;
- build repeat demand.

The restaurant becomes a coherent system.

## Stage 3 — Restaurateur

Player emphasis:

- develop leaders;
- create policies;
- renovate;
- use events and marketing;
- balance creative identity and profitability;
- build a second concept or location;
- manage capital.

## Stage 4 — Group Leader

Player emphasis:

- portfolio strategy;
- central services;
- manager accountability;
- talent pipeline;
- brand architecture;
- acquisitions;
- expansion sequencing;
- market competition.

## Stage 5 — Legacy Architect

Player emphasis:

- flagship preservation;
- franchising or ownership strategy;
- succession;
- international or cross-format growth;
- awards and institutional reputation;
- resilience through changing markets.

This final stage is an expansion target, not required for the first commercial release.

---

# 7. Core Gameplay Loops

## 7.1 Service loop

```text
Forecast demand
→ Plan menu, prep, staffing, sections, and reservations
→ Open service
→ Observe flow and intervene selectively
→ Close service
→ Review causal report
→ Adapt
```

### Allowed live interventions

- pause or change simulation speed;
- reassign a server section;
- move a cook between stations;
- call an on-call employee;
- stop accepting walk-ins;
- extend quoted wait;
- eighty-six a dish;
- release or delay reservations;
- comp an item/table;
- prioritize a ticket;
- adjust course firing;
- close a station or shorten the menu.

These interventions have costs. The game should not become whack-a-mole.

## 7.2 Daily loop

- review bookings and forecast;
- check deliveries and stock risks;
- confirm staffing;
- set prep priorities;
- run lunch and/or dinner;
- inspect daily cash, guest, and operations report;
- respond to urgent employee or supplier issues.

## 7.3 Weekly loop

- menu engineering;
- schedule creation;
- staff training;
- supplier ordering and negotiation;
- maintenance;
- marketing;
- review analysis;
- competitor scan;
- cash and debt management;
- strategic specials.

## 7.4 Seasonal loop

- seasonal menu;
- demand shifts;
- wage and ingredient changes;
- staff reviews and promotions;
- awards and critics;
- renovations;
- financing;
- major events;
- expansion decision.

## 7.5 Empire loop

```text
Evaluate markets
→ Choose concept and investment thesis
→ Allocate leader, chef, capital, and operating model
→ Launch location
→ Stabilize
→ Delegate
→ Compare portfolio performance
→ Standardize, localize, sell, close, or expand
```

---

# 8. Decision Inventory and Tradeoff Map

## Concept

- broad appeal vs distinctive identity;
- value vs premium;
- consistency vs experimentation;
- local familiarity vs novelty;
- destination dining vs neighborhood frequency.

## Menu

- breadth vs mastery;
- choice vs speed;
- ingredient quality vs price accessibility;
- high margin per plate vs contribution per station minute;
- signature specialization vs resilience;
- seasonal freshness vs supply consistency;
- shared ingredients vs menu variety;
- scratch preparation vs purchased convenience.

## Staff

- experienced hire vs trainable prospect;
- labor buffer vs tight scheduling;
- specialists vs flexible generalists;
- high wages vs turnover risk;
- promote internally vs hire externally;
- owner control vs manager autonomy.

## Capacity and layout

- seats vs comfort;
- large tables vs flexible two-tops;
- compact kitchen vs station separation;
- premium bar space vs dining capacity;
- storage vs revenue-generating floor;
- short travel paths vs aesthetics;
- redundant equipment vs capital efficiency.

## Demand

- marketing now vs operational readiness;
- reservations vs walk-ins;
- volume promotion vs brand positioning;
- discounts vs perceived value;
- critic pursuit vs regular-customer loyalty.

## Finance

- renovate vs maintain cash;
- lease vs buy equipment;
- debt vs equity;
- second location vs first-location resilience;
- central kitchen vs local flexibility;
- growth vs management bench.

## Empire

- shared menu vs local menu;
- chain brand vs portfolio;
- central purchasing vs supplier diversity;
- strict standards vs manager creativity;
- own-and-operate vs franchise;
- acquire vs build.

No system is authorized unless it creates at least one of these tensions or materially clarifies their consequences.

---

# 9. Simulation Map

| Simulation | Purpose | Primary inputs | Primary outputs | Important interactions | Failure modes | Expansion path |
|---|---|---|---|---|---|---|
| Time and calendar | Establish cadence and causality | tick, speed, daypart, season | service windows, deadlines | demand, payroll, spoilage, events | wall-clock dependence, inconsistent speeds | eras, holidays, weather |
| Market and location | Create external demand context | district, traffic, segments, competition | demand forecast, rent, awareness ceiling | concept, pricing, marketing | one “best” location | city evolution, international markets |
| Restaurant concept | Define promise and operating model | cuisine, format, price tier, service style | expectations, segment fit, capability needs | menu, décor, staffing | cosmetic labels | multiple brands |
| Customer party | Convert market demand into experiences | segment, occasion, budget, patience | orders, satisfaction, reviews, loyalty | menu, queue, service | omniscient agents, noise | regulars, VIPs, groups |
| Reservations and queue | Pace arrivals and allocate capacity | booking rules, table mix, walk-ins | seated parties, waits, no-shows | demand, host, tables | arbitrary queues | deposits, events, waitlist channels |
| Menu | Express product strategy | recipes, prices, availability | choice set, expected demand, identity | kitchen, inventory, customers | dominant recipe, content bloat | tasting menus, dayparts |
| Recipe and variant | Define production and value | ingredients, technique, process graph | quality potential, cost, station load | chef, equipment, supplier | editor disconnected from game | user-created recipes |
| Inventory and ingredients | Create purchasing and waste decisions | lots, freshness, orders, storage | availability, cost, spoilage | recipes, suppliers, prep | item-count micromanagement | commissaries, transfers |
| Suppliers | Create external cost/quality/risk | catalog, price, reliability, terms | deliveries and disruptions | inventory, finance, reputation | random punishment | contracts, exclusivity |
| Kitchen production | Turn orders into dishes | tickets, staff, station capacity, prep | dish time, quality, errors | menu, equipment, FOH | deadlocks, hidden queues | advanced techniques |
| Front of house | Move information, food, and hospitality | sections, tasks, staff | order speed, delivery, service quality | kitchen, tables, customers | uncontrolled AI | sommelier, events |
| Employees | Create capacity, development, and stories | skill, traits, schedule, wage | performance, learning, morale | all operations | life-sim bloat | careers, unions, leadership |
| Layout and equipment | Make space operational | geometry, paths, equipment, furniture | travel, capacity, comfort, capabilities | staff, customer flow | décor stat stacking | multi-floor, outdoor |
| Economy and ledger | Make tradeoffs durable | transactions, loans, capital | cash, P&L, ratios, forecasts | every business system | arbitrary balance taxes | investors, acquisitions |
| Awareness and marketing | Generate consideration | channels, targeting, spend, story | visits, expectations | demand, reputation, capacity | marketing always optimal | PR, influencers, loyalty |
| Reputation and reviews | Create memory and long-term demand | experiences, critics, consistency | segment reputation, awards | marketing, pricing, staff | one global rating | prestige systems |
| Competitors | Make the market dynamic | concept, quality, price, capacity | market-share pressure, openings/closures | demand, hiring, suppliers | full-sim cost or cheating AI | acquisitions, rivalry |
| Events and narrative | Create state-based stories | current pressures, characters, calendar | opportunities and crises | all systems | unrelated randomness | campaign arcs |
| Management and delegation | Convert scale into leverage | policies, manager skill, reporting | automated decisions, exceptions | multi-unit operations | black-box automation | regional management |
| Progression and capabilities | Pace complexity | achievements, capital, knowledge | new actions and constraints | equipment, staff, cities | linear +5% tree | research, institutions |
| Save and history | Preserve player investment | authoritative state, schema version | recoverable career | forecasts, reports, mods | corruption, rewritten history | cloud, workshop |
| Analytics and explanation | Make decisions legible | event log, state snapshots | reports, heatmaps, causal chains | every simulation | data dump without meaning | advisor and replay |

---

# 10. Detailed System Design

## 10.1 Time and service cadence

### Time scales

- **Simulation tick:** deterministic internal unit.
- **Operational minute:** customer and task timing.
- **Service:** lunch, dinner, brunch, or special event.
- **Day:** deliveries, cash, reviews, spoilage.
- **Week:** schedules, payroll, menu review.
- **Season:** demand and strategic planning.

### Rules

- Pausing is always allowed in the standard mode.
- Multiple speeds are allowed.
- Outcomes cannot depend on the computer's wall clock.
- Speed changes cannot alter simulation results for the same seed and commands.
- High-speed simulation may abstract animation but not rules.
- A day is simulated as a day; it is not multiplied into an artificial month.

## 10.2 Market, district, and location

Each location has:

- foot traffic by daypart;
- resident, worker, tourist, and nightlife mix;
- income distribution;
- cuisine familiarity;
- occasion demand;
- rent and lease terms;
- visibility;
- access;
- nearby attractions;
- competitor set;
- delivery access;
- alcohol restrictions;
- seasonality.

### Market demand

Demand should be generated in layers:

```text
Addressable segment demand
× daypart and calendar
× location accessibility
× concept fit
× awareness
× price consideration
× competitive share
× reservation availability
= attempted visits
```

Attempted visits are not guaranteed covers. Queue, table fit, no-shows, and walk-aways intervene.

### Location information

The player receives forecasts and confidence bands, not omniscience. Better research, experienced managers, and operating history narrow uncertainty.

The forecast shown when signing a lease must be persisted as a historical snapshot.

## 10.3 Restaurant concept and promise

A concept is an authored set of commitments:

- cuisine and culinary point of view;
- service style;
- price tier;
- target occasions;
- menu breadth;
- speed promise;
- atmosphere;
- reservation model;
- alcohol program;
- degree of experimentation;
- consistency versus seasonal change.

The concept affects customer expectations and required capabilities. It does not directly grant quality.

A “fine dining” label increases expectations, labor needs, pacing complexity, and acceptable prices. It does not add points.

## 10.4 Customers and parties

### Party over individual

The party is the economic and seating unit. Individuals within a party modify preferences and order choices, but the game avoids simulating unnecessary private detail.

### Party properties

- size;
- segment;
- occasion;
- budget;
- patience;
- time budget;
- cuisine preferences;
- dietary requirements;
- alcohol propensity;
- quality expectation;
- service expectation;
- atmosphere preference;
- price sensitivity;
- novelty preference;
- review propensity;
- loyalty;
- prior memories.

### State machine

```text
Considering
→ Traveling
→ Arrived
→ Host queue
→ Waiting
→ Seated
→ Browsing
→ Ordering
→ Waiting for drinks
→ Waiting for courses
→ Eating
→ Additional order decision
→ Check
→ Payment
→ Exit
→ Memory/review/return update
```

### Knowledge rule

Customers know only what they can observe or have been told:

- quoted wait;
- visible crowding;
- menu;
- prices;
- prior reputation;
- elapsed time;
- delivered food and service.

They do not know the hidden kitchen queue or staff skill values.

### Choice model

A dish's utility may consider:

- preference fit;
- dietary eligibility;
- expected quality;
- price fit;
- novelty;
- signature status;
- description;
- pairing;
- wait expectation;
- availability;
- social influence within the party.

The exact formula is calibration work, not a design truth.

### Satisfaction dimensions

Keep separate:

- food;
- service warmth;
- service accuracy;
- waiting;
- atmosphere;
- comfort;
- value;
- occasion fit;
- recovery.

The final memory emphasizes a few salient moments rather than averaging every second equally.

## 10.5 Reservations, waiting, and tables

### Reservation policies

- walk-in only;
- mixed;
- reservation heavy;
- deposits;
- fixed seating waves;
- flexible pacing;
- overbooking tolerance;
- held-table duration;
- late-arrival policy.

### Table assignment

The host balances:

- table capacity;
- merge/split rules;
- section workload;
- reservation protection;
- expected dining duration;
- party patience;
- accessibility;
- preference;
- revenue opportunity.

### Table mix

A table has:

- seats;
- footprint;
- merge relationships;
- comfort;
- turn/reset time;
- location desirability.

Large tables waste seats on small parties but handle groups. Two-tops improve flexibility but may hurt group business and atmosphere.

## 10.6 Menu architecture

A menu has:

- daypart;
- course sections;
- recipe variants;
- prices;
- availability rules;
- limited quantities;
- pairings;
- descriptions;
- menu identity;
- change date;
- target segments.

### Menu complexity

Complexity grows with:

- recipe count;
- unique ingredients;
- low-volume perishables;
- distinct techniques;
- station concentration;
- number of variants;
- number of chefs who require training;
- prep fragmentation;
- plating diversity.

Consequences include:

- prep hours;
- inventory;
- waste;
- mistakes;
- ticket time;
- diluted mastery;
- training burden.

Do not impose an arbitrary hard cap unless testing shows it improves comprehension. Prefer visible complexity budgets and consequences.

### Menu coherence

Coherence measures whether the menu delivers a recognizable promise. It is not “authenticity policing.” A creative fusion menu can be coherent if its ingredients, techniques, prices, and descriptions form a deliberate identity.

Coherence affects:

- customer confidence;
- review language;
- cross-selling;
- training efficiency;
- brand memory.

### Menu engineering views

- popularity vs contribution;
- contribution per station minute;
- segment appeal;
- ingredient network;
- station-load heatmap;
- waste risk;
- mastery coverage;
- review sentiment;
- price elasticity;
- pairings.

## 10.7 Recipes and recipe development

### Recipe definition

- stable ID;
- name and description;
- cuisines/tags;
- course/daypart;
- techniques;
- required and optional ingredients;
- quantities;
- process graph;
- active and passive time;
- station/equipment requirements;
- batchability;
- holding tolerance;
- plating steps;
- base difficulty;
- quality potential;
- portion;
- allergens/dietary tags;
- target-segment affinities;
- lineage and variants.

### Preparation graph

A recipe is a directed process:

```text
Prep ingredients
→ component tasks
→ parallel cooking tasks
→ dependency joins
→ plating
→ pass
```

This permits believable throughput without animating every motion.

### Quality model

Conceptual model:

```text
Delivered dish quality =
recipe potential
+ ingredient contribution
+ chef execution
+ equipment/process fit
+ plating
- mistakes
- holding loss
- coordination failure
```

Do not allow premium ingredients to erase poor execution or skill to erase spoiled ingredients.

### Recipe mastery

Mastery is per chef and recipe, influenced by:

- cuisine familiarity;
- technique familiarity;
- recipe difficulty;
- actual repetitions;
- practice;
- mentorship;
- feedback;
- fatigue;
- learning trait.

Diminishing returns prevent easy dishes from producing endless skill.

### Recipe discovery

Sources:

- staff knowledge;
- mentor events;
- cookbooks/research;
- travel;
- supplier relationships;
- customer traditions;
- competitions;
- acquisitions;
- experimentation;
- seasonal ingredients.

### Recipe development

A new recipe begins as a hypothesis. The player chooses:

- base structure;
- techniques;
- ingredients;
- portion;
- plating;
- target price;
- intended segment;
- intended station/load.

Testing reveals uncertainty through:

- staff tasting;
- limited special;
- soft launch;
- regular service;
- critic exposure.

The game should not reveal exact market appeal before evidence exists.

## 10.8 Ingredients and inventory

### Inventory abstraction

Use lots, not individual items.

An ingredient lot has:

- ingredient ID;
- quantity;
- unit;
- quality;
- freshness;
- received date;
- use-by date;
- supplier;
- unit cost;
- storage requirement;
- reserved quantity.

### Inventory policies

- par level;
- safety stock;
- reorder point;
- preferred supplier;
- approved substitutes;
- emergency purchase permission;
- first-expire-first-out;
- waste tolerance.

### Prep inventory

Track prepared components separately when important:

- sauces;
- dough;
- stocks;
- portioned proteins;
- pastry components.

Prep creates labor and may extend or shorten service throughput at the cost of freshness and waste risk.

### Waste categories

- spoilage;
- trim/yield;
- over-prep;
- mistakes;
- returns;
- comps;
- theft/variance, deferred.

The player needs category explanations rather than one waste number.

## 10.9 Suppliers

A supplier has:

- product catalog;
- quality range;
- pricing;
- delivery schedule;
- lead time;
- minimum order;
- reliability;
- substitution behavior;
- payment terms;
- capacity;
- relationship;
- prestige/sustainability tags.

### Supplier tradeoffs

- cheap and inconsistent;
- premium and reliable;
- local and seasonal;
- broadline convenience;
- specialist quality;
- exclusive but inflexible.

Disruptions should be forecastable in risk terms and recoverable through substitutes, safety stock, menu changes, or emergency purchasing.

## 10.10 Kitchen production

### Core objects

- order;
- course;
- dish ticket;
- task;
- station queue;
- equipment reservation;
- prepared component;
- pass batch.

### Ticket lifecycle

```text
Order confirmed
→ courses scheduled
→ ticket tasks released
→ stations accept tasks
→ components prepared
→ course synchronized
→ plated
→ quality check
→ pass
→ runner pickup
→ table delivery
```

### Station model

Stations include:

- grill;
- sauté;
- fry;
- oven;
- cold;
- pastry;
- beverage;
- pass.

Each station has:

- work surfaces;
- equipment capacity;
- assigned employees;
- queue discipline;
- prep availability;
- congestion;
- cleanliness;
- failure state.

### Course coordination

A table's dishes should arrive together within a tolerance. Starting everything immediately is not always optimal.

The expediter or kitchen lead decides:

- when to fire;
- whether to hold;
- whether to remake;
- which table has priority;
- whether to split delivery.

### Bottleneck model

A bottleneck may arise from:

- station saturation;
- one high-load recipe;
- missing prep;
- skill mismatch;
- equipment failure;
- long travel;
- poor firing;
- dishwashing shortage;
- server congestion;
- excessive simultaneous seating.

The game must identify the causal chain after service.

## 10.11 Front of house

### Roles

- host;
- server;
- captain/lead server;
- bartender;
- food runner;
- busser;
- sommelier, later;
- manager;
- cleaner.

### Server sections

A section defines:

- tables;
- expected covers;
- travel distance;
- support staff;
- maximum concurrent workload.

The player can create a stable section plan and temporarily reassign during service.

### FOH tasks

- greet;
- seat;
- present menu;
- take order;
- enter/send order;
- deliver drinks;
- check table;
- coordinate courses;
- clear;
- reset;
- resolve complaint;
- present check;
- payment.

### Service quality

Service quality is not only speed. It includes:

- warmth;
- accuracy;
- attentiveness;
- knowledge;
- pacing;
- recovery.

## 10.12 Employees

### Employee attributes

- role qualifications;
- cuisine familiarity;
- technique skill;
- recipe mastery;
- speed;
- accuracy;
- hospitality;
- sales;
- stamina;
- stress tolerance;
- reliability;
- learning;
- teaching;
- leadership;
- creativity;
- schedule availability;
- wage;
- ambitions;
- traits;
- morale;
- fatigue;
- reputation.

### Scope guard

Traits must alter restaurant decisions. Do not add a trait merely because it is colorful.

Good:

- “Calm under pressure” reduces performance loss at overload.
- “Mentor” increases nearby learning but expects a leadership path.
- “Perfectionist” improves quality but slows tasks when rushed.

Weak:

- unrelated collectible personality text with no operational consequence.

### Scheduling

- weekly shift templates;
- daypart demand forecast;
- role minimums;
- availability;
- breaks;
- overtime;
- on-call;
- split shifts;
- cross-training;
- labor target.

### Morale and retention

Morale responds to:

- workload;
- pay fairness;
- schedule predictability;
- leadership;
- training;
- restaurant performance;
- equipment;
- recognition;
- promotion;
- repeated failures.

Turnover is signaled before resignation unless an extreme event occurs.

### Careers

Employees may:

- improve;
- specialize;
- mentor;
- seek promotion;
- request compensation;
- leave;
- become managers;
- follow the player to a new concept;
- become competitors, later.

## 10.13 Layout, furniture, and equipment

### Functional zones

- entrance and host;
- waiting;
- bar;
- dining;
- kitchen;
- prep;
- storage;
- receiving;
- dishwashing;
- restrooms;
- staff space;
- office;
- private dining;
- pickup, later.

### Flow networks

Track:

- customer flow;
- clean food flow;
- dirty dish flow;
- ingredient flow;
- employee flow;
- information flow.

### Décor

Décor affects:

- concept fit;
- expectations;
- comfort;
- acoustics;
- perceived privacy;
- dwell time;
- segment appeal.

It should not apply one universal happiness bonus.

### Equipment as capability

Each equipment item has:

- supported techniques;
- capacity;
- speed;
- footprint;
- utilities;
- maintenance;
- reliability;
- cleaning;
- skill requirements.

### Templates

Players can save:

- room;
- kitchen line;
- table layout;
- section plan;
- shift plan;
- menu;
- supplier policy;
- full operating model.

Templates preserve solved work but remain editable.

## 10.14 Economy and accounting

### Economic layers

**Capital economy**

- construction;
- equipment;
- deposits;
- renovations;
- licenses;
- central facilities.

**Service/project economy**

- ingredients;
- hourly labor;
- promotions;
- event-specific costs;
- refunds/comps;
- incremental revenue.

**Operating economy**

- rent;
- salaries;
- utilities;
- maintenance;
- insurance abstraction;
- subscriptions;
- debt service.

**Corporate economy**

- central staff;
- regional management;
- commissary;
- brand marketing;
- acquisitions;
- shared infrastructure.

### Financial statements

- daily service summary;
- weekly operating statement;
- cash flow;
- balance sheet, simplified;
- unit economics;
- menu contribution;
- labor report;
- inventory/waste report;
- expansion model.

### Key metrics

- covers;
- average check;
- sales;
- contribution margin;
- food cost %;
- labor %;
- prime cost;
- occupancy %;
- store operating profit;
- cash runway;
- table turns;
- revenue per available seat-hour;
- contribution per station minute;
- waste %;
- repeat rate;
- marketing acquisition cost;
- opening payback.

### Balance philosophy

Use real restaurant ratios as anchors, then exaggerate enough for game readability.

A first successful restaurant may show stronger margins than a typical real restaurant so that upgrades and recovery are visible. The simulation should preserve the relationship among costs rather than worship literal percentages.

### Forecasts

Before a decision, save:

- expected demand range;
- expected costs;
- expected profit range;
- confidence;
- assumptions;
- known risks.

Afterward, compare the persisted forecast with actual results. Never rebuild the old forecast using current reputation, current formulas, or new information.

## 10.15 Awareness, marketing, and reputation

### Separate states

- awareness;
- consideration;
- expectation;
- trial;
- satisfaction;
- memory;
- loyalty;
- advocacy.

### Marketing channels

- local print/media;
- outdoor;
- digital targeting;
- social content;
- influencer/critic outreach;
- partnerships;
- events;
- loyalty;
- direct reservations;
- public relations.

Channels differ by:

- segment reach;
- geography;
- cost;
- lead time;
- credibility;
- expectation inflation;
- duration.

### Overmarketing

Marketing can:

- overwhelm capacity;
- attract the wrong segment;
- inflate expectations;
- generate one-time traffic without loyalty;
- dilute prestige through discounting.

Therefore “maximum marketing” is never automatically correct.

### Reputation

Track reputation by dimension and segment:

- food;
- service;
- value;
- speed;
- atmosphere;
- consistency;
- innovation;
- hospitality;
- suitability for occasions.

## 10.16 Reviews, critics, and awards

### Customer reviews

A review is generated from an experience snapshot and reviewer propensity.

It should mention specific causes:

- a dish;
- a wait;
- a staff interaction;
- value;
- atmosphere;
- recovery.

### Critics

Critics have:

- specialty;
- standards;
- preferences;
- influence;
- anonymity level;
- visit conditions.

The player can pursue attention but cannot buy the score.

### Awards

Awards require sustained evidence, not one event. They may value different things:

- consistency;
- innovation;
- value;
- service;
- sustainability;
- regional identity.

Use fictional award systems unless licensed.

## 10.17 Competitors and living market

### Abstraction level

Competitors do not require the same agent-level simulation as the player's active restaurant.

Each competitor has:

- concept;
- price tier;
- menu profile;
- capacity;
- quality dimensions;
- awareness;
- loyalty;
- financial health;
- staff reputation;
- strategic posture.

They periodically make decisions based on the same broad pressures:

- price;
- promotion;
- renovation;
- hiring;
- menu change;
- opening;
- closure;
- acquisition.

### Fairness

Competitors cannot see hidden player data. Their information is based on market-visible signals and difficulty settings.

### Market stories

- new competitor opening;
- neighborhood gentrification;
- office closure;
- event venue opening;
- ingredient trend;
- critic shift;
- labor shortage;
- competitor scandal;
- acquisition opportunity.

## 10.18 Events and narrative

### Event design rules

An event must:

1. Be connected to current state.
2. Expose a tradeoff.
3. Offer at least two rational responses.
4. Have a forecastable risk.
5. Produce a later consequence.
6. Avoid a single obviously correct answer.
7. Never permanently destroy a run without warning and recovery.

### Event categories

- staff;
- customer;
- supplier;
- critic;
- competitor;
- finance;
- landlord;
- neighborhood;
- regulation abstraction;
- equipment;
- opportunity;
- personal legacy.

## 10.19 Cooking competitions

Competitions are optional strategic projects.

Preparation includes:

- choose chef/team;
- choose dish;
- source ingredients;
- practice;
- study criteria;
- accept service disruption;
- decide creative risk.

Event decisions may include:

- simplify;
- substitute;
- assist another station;
- take a presentation risk;
- recover from failure.

Outcome should be driven primarily by preparation, skill, and fit—not button speed.

Rewards:

- reputation;
- recipe knowledge;
- supplier access;
- staff development;
- cash;
- invitations.

## 10.20 Growth and multiple restaurants

### Expansion readiness

A location is ready to support expansion when:

- trailing unit economics are stable;
- cash reserve exceeds a policy threshold;
- a manager can operate the current unit;
- chef and service leaders exist;
- supplier capacity exists;
- operating standards are documented;
- brand awareness has room to transfer;
- target market fit is credible.

The game may allow premature expansion, but it clearly forecasts the risk.

### Expansion forms

- larger site;
- second location of same brand;
- new concept;
- acquisition;
- pop-up, later;
- franchise, later.

### Delegation

Managers operate within policies:

- menu authority;
- price authority;
- hiring authority;
- purchasing authority;
- labor target;
- quality target;
- marketing limit;
- maintenance limit;
- escalation rules.

Manager performance is visible through forecast accuracy, exceptions, staff outcomes, and unit results.

### Brand architecture

**Chain**

- shared menu;
- shared identity;
- purchasing scale;
- easier training;
- brand-wide risk.

**Restaurant group**

- distinct concepts;
- creative flexibility;
- more complex leadership;
- diversified reputation.

**Hybrid**

- shared back office and talent;
- local concepts;
- selected shared capabilities.

## 10.21 Failure and recovery

### Failure spirals

- cash squeeze;
- turnover;
- quality collapse;
- bad reviews;
- overmarketing;
- supplier failure;
- overexpansion;
- debt burden;
- concept-market mismatch;
- owner attention overload.

### Recovery tools

- reduce hours;
- reduce menu complexity;
- close a daypart;
- temporary closure;
- retrain;
- replace leadership;
- renegotiate supplier;
- emergency financing;
- sell equipment;
- sell or close a location;
- reposition concept;
- loyalty recovery event;
- consultant/mentor;
- structured bankruptcy, later.

A bad restaurant should create a recovery puzzle before a game-over screen.

---

# 11. System Contracts

## 11.1 Game Clock

**Knows:** simulation time, calendar, speed, scheduled events.  
**Can:** tick, pause, schedule, advance deterministic time.  
**Cannot:** use wall-clock time to decide outcomes.  
**Invariant:** Same starting state, seed, and commands produce the same state.

## 11.2 Restaurant

**Knows:** owned layout, equipment, menu, employees assigned, policies, local operational state.  
**Can:** open, close, accept demand, generate orders, incur transactions.  
**Cannot:** own the global market model or independently recalculate historical forecasts.  
**Invariant:** Every active service has one location, one calendar state, and one authoritative ledger.

## 11.3 Restaurant Concept

**Knows:** promise, service format, price tier, target occasions, style tags.  
**Can:** influence expectations, segment fit, capability requirements.  
**Cannot:** directly grant quality or demand.  
**Invariant:** Concept effects occur through expectations, fit, and constraints.

## 11.4 Customer Party

**Knows:** its own preferences, budget, patience, observed experience, prior memories.  
**Can:** consider, arrive, wait, order, eat, complain, pay, review, return, leave.  
**Cannot:** see hidden kitchen state, teleport, ignore capacity, revise memory retroactively.  
**Invariant:** Every satisfaction effect traces to an observed or communicated event.

## 11.5 Table

**Knows:** capacity, location, state, merge relationships, reservation hold.  
**Can:** be reserved, seated, occupied, cleared, reset.  
**Cannot:** seat incompatible parties or exist in two states at once.  
**Invariant:** A seat cannot serve two parties simultaneously.

## 11.6 Order

**Knows:** party, server, line items, courses, timestamps, modifications.  
**Can:** be entered, confirmed, amended before lock, fired, completed, voided.  
**Cannot:** silently change after confirmation.  
**Invariant:** Financial and production quantities reconcile with line items and explicit voids.

## 11.7 Dish Ticket

**Knows:** recipe variant, quantity, table/course, required tasks, current stage, timestamps.  
**Can:** queue, start, pause, complete, hold, fail, remake, deliver.  
**Cannot:** skip dependencies or consume nonexistent ingredients.  
**Invariant:** Every delivered dish has a traceable production history.

## 11.8 Recipe

**Knows:** static authored definition and process requirements.  
**Can:** generate task requirements and expected inputs.  
**Cannot:** store live inventory, chef state, or customer-specific outcomes.  
**Invariant:** Runtime execution modifies a dish ticket, not the recipe definition.

## 11.9 Recipe Variant

**Knows:** parent recipe and explicit deltas.  
**Can:** alter ingredients, process, portion, presentation, price eligibility.  
**Cannot:** mutate its parent.  
**Invariant:** Variant changes are inspectable and reproducible.

## 11.10 Ingredient Lot

**Knows:** quantity, quality, freshness, cost, supplier, dates, storage.  
**Can:** be received, reserved, consumed, spoiled, transferred.  
**Cannot:** become fresher or appear without a transaction.  
**Invariant:** Quantity is conserved through explicit movements and waste.

## 11.11 Supplier

**Knows:** catalog, price, quality range, schedule, reliability, terms.  
**Can:** quote, accept order, deliver, substitute, fail within modeled risk.  
**Cannot:** alter player inventory directly without a delivery transaction.  
**Invariant:** Every delivery has an order or documented emergency source.

## 11.12 Employee

**Knows:** own skills, traits, schedule, assigned role/task, observable local state.  
**Can:** accept tasks, work, learn, tire, communicate, request, resign.  
**Cannot:** teleport, perform an unqualified task without penalty/rule, know global hidden state.  
**Invariant:** An employee performs at most one exclusive task at a time.

## 11.13 Shift

**Knows:** restaurant, employee, start/end, role, station/section, break.  
**Can:** activate, pause for break, complete, incur labor.  
**Cannot:** overlap illegally unless explicitly authorized.  
**Invariant:** Labor cost derives from actual shift time and pay rules.

## 11.14 Station

**Knows:** equipment, capacity, assigned staff, queue, cleanliness, local prep.  
**Can:** accept eligible tasks, reserve capacity, process, block.  
**Cannot:** perform unsupported techniques.  
**Invariant:** Capacity reservations cannot exceed usable capacity.

## 11.15 Manager Policy

**Knows:** allowed decisions, targets, thresholds, escalation rules.  
**Can:** authorize routine AI decisions within bounds.  
**Cannot:** override owner-reserved decisions.  
**Invariant:** Every delegated decision records actor, policy, information, and reason.

## 11.16 Market

**Knows:** segments, demand, trends, competitor public state, calendar.  
**Can:** generate attempted visits and opportunity forecasts.  
**Cannot:** determine customer satisfaction after service.  
**Invariant:** Demand creation and delivered satisfaction remain separate.

## 11.17 Competitor

**Knows:** its own abstract state and public market information.  
**Can:** price, promote, hire, improve, expand, close.  
**Cannot:** use player-only hidden data.  
**Invariant:** Difficulty changes resources/decision quality, not omniscience.

## 11.18 Review

**Knows:** experience snapshot, reviewer traits, salient moments, publication time.  
**Can:** affect awareness, expectations, and reputation.  
**Cannot:** be recomputed when formulas or current restaurant state change.  
**Invariant:** Historical review content is immutable.

## 11.19 Financial Ledger

**Knows:** append-only transactions and account mappings.  
**Can:** post, reverse with linked entries, summarize.  
**Cannot:** edit history silently.  
**Invariant:** Cash and reports reconcile to transactions.

## 11.20 Event

**Knows:** trigger state, participants, options, delayed consequences.  
**Can:** present choices and schedule effects.  
**Cannot:** create arbitrary untraceable changes.  
**Invariant:** Every effect records source event and chosen response.

---

# 12. Authoritative Technical Architecture

## 12.1 Architectural rule

```text
Authoritative Game State
→ validated command
→ deterministic simulation systems
→ new authoritative state
→ read models / snapshots
→ UI, renderer, audio
→ player intent
→ validated command
```

The renderer owns no truth.

The UI may format, filter, sort, and explain. It may not independently calculate the real cash, quality, demand, profit, or forecast.

## 12.2 Recommended stack

### Provisional recommendation

- **Simulation language:** C#/.NET.
- **Presentation engine:** Godot 4.x stable production release at the time the project locks its engine.
- **Primary platform:** Windows desktop, mouse and keyboard.
- **Simulation packaging:** engine-agnostic class library with a command-line harness.
- **Testing:** standard .NET unit/property/integration test projects.
- **Content:** schema-validated external data imported into typed runtime definitions.

### Why this is the default

- C# is highly legible to a small team and AI agents.
- Mature test and serialization tools reduce custom infrastructure.
- Godot supports headless execution and can remain a presentation shell around a separate simulation.
- Open licensing reduces engine-business risk.
- A desktop-first UI suits information-dense management play.

### Alternatives

**Unity 6 LTS**

Choose if:

- the team already knows Unity;
- asset-store and console pipelines matter;
- a stronger commercial tooling ecosystem outweighs project complexity.

Do not place business rules in MonoBehaviours or scenes.

**Bevy/Rust**

Choose only if:

- the team has strong Rust experience;
- data-oriented performance is a primary need;
- API evolution and lower editor maturity are acceptable.

Its headless, fixed-timestep, ECS, diagnostics, and stress-test patterns are valuable research references, but it is not the default recommendation for a non-expert two-person team.

### Engine decision gate

Before commitment, build the same tiny test in the two leading options:

- 200 moving agents;
- selectable tables/stations;
- UI panel with live read model;
- pause and speed changes;
- headless simulation invocation;
- save/load sample;
- pathfinding update after furniture move.

Judge:

- iteration speed;
- UI productivity;
- agent coding reliability;
- profiling;
- build/export;
- maintainability;
- performance on target hardware.

## 12.3 Hybrid domain architecture

Do not force every concept into one architecture pattern.

Use:

- **domain aggregates** for restaurant, menu, ledger, schedule, supplier contracts;
- **data-oriented entities/components** for high-volume runtime agents, tasks, tickets, and paths;
- **immutable definitions** for recipes, ingredients, equipment, traits, and content;
- **events** for cross-system facts;
- **commands** for requested state changes;
- **read models** for UI.

A full ECS is not automatically superior. It can make domain rules harder to understand if applied indiscriminately.

## 12.4 Time and deterministic order

Define a documented system order, for example:

```text
1. Apply player/AI commands
2. Calendar and scheduled events
3. Demand and arrivals
4. Reservations and seating
5. FOH task allocation
6. Order and course release
7. Kitchen task allocation
8. Movement and path reservations
9. Task progress
10. Dish/pass/delivery transitions
11. Customer consumption and patience
12. Satisfaction and departure
13. Inventory and waste
14. Employee fatigue, learning, morale
15. Finance postings
16. Event generation
17. Metrics and read-model snapshot
```

Parallel execution is allowed only where ordering cannot change results or where reduction order is controlled.

## 12.5 Randomness

Use named, seeded streams:

- market;
- arrivals;
- customer choice;
- execution variance;
- employee events;
- supplier events;
- competitor decisions;
- narrative events.

Never call raw global randomness.

Every test can:

- set seed;
- replay commands;
- reproduce outcome;
- inspect random-stream usage.

## 12.6 Event log and causal trace

Log meaningful events:

- party arrived;
- seated;
- order placed;
- task queued;
- ingredient unavailable;
- station blocked;
- dish completed;
- dish held;
- delivered;
- complaint;
- comp;
- review;
- transaction.

The player-facing explanation system uses this event history to construct causal summaries. Avoid full event sourcing of every internal mutation unless testing proves it necessary.

## 12.7 Persistence

### Save package

- schema version;
- content manifest versions;
- authoritative state snapshot;
- RNG stream states;
- scheduled events;
- immutable historical records;
- ledger;
- forecast snapshots;
- optional event tail;
- checksum;
- metadata preview.

### Requirements

- rotating autosaves;
- manual saves;
- atomic write then replace;
- validation before overwrite;
- recovery save;
- migrations;
- backward-compatibility tests;
- mid-service save/load tests;
- missing-mod diagnostics;
- no silent data deletion.

OpenTTD's long-running commitment to loading old save revisions is the aspirational model: save compatibility is a product feature, not housekeeping.

## 12.8 Content architecture

Each definition has:

- stable namespaced ID;
- schema version;
- localization key;
- source/provenance;
- tags;
- dependencies;
- validation rules.

Content categories:

- ingredients;
- recipes;
- techniques;
- equipment;
- furniture;
- traits;
- roles;
- segments;
- districts;
- events;
- objectives;
- awards;
- suppliers.

Runtime code never relies on display names as identifiers.

## 12.9 Mod strategy

### Launch-capable foundation

- data registries;
- stable IDs;
- load ordering;
- validation;
- dependency manifests;
- save manifest;
- conflict reporting.

### Initial mod support

- data-only recipes;
- ingredients;
- furniture;
- events;
- localization;
- scenarios.

### Later

- scripted systems;
- total conversions;
- workshop integration.

Do not promise code mods until save, security, and API stability are mature.

## 12.10 Pathfinding and movement

### Architecture

- high-level zone/room graph;
- local grid or navigation mesh;
- cached paths;
- dynamic obstacle updates;
- destination reservation;
- queue positions;
- congestion costs;
- stuck detection;
- deterministic tie-breaking.

### Separation

Task selection decides **what** an agent should do. Pathfinding decides **how** to reach it. Neither silently overrides the other.

### Performance

- do not repath every agent every tick;
- invalidate only affected routes;
- use local avoidance sparingly;
- abstract off-screen or inactive restaurants;
- maintain a reproducible crowd benchmark.

## 12.11 AI task allocation

Use explicit task objects with:

- type;
- target;
- priority;
- deadline;
- required qualification;
- reservation state;
- estimated duration;
- source;
- cancellation rule.

Employees score eligible tasks using:

- role;
- assignment;
- distance;
- urgency;
- section/station;
- current task;
- workload;
- policy.

The player can inspect why a task is waiting and why an employee selected another task.

## 12.12 Testing layers

### Unit

- formulas;
- state transitions;
- eligibility;
- conservation;
- pricing;
- scheduling.

### Invariant/property

- no negative inventory without explicit debt/backorder;
- no duplicated seats;
- no employee performing two exclusive tasks;
- cash reconciles;
- delivered dishes have completed dependencies;
- save/reload produces same future outcome;
- speed does not alter result.

### Golden scenarios

- fixed restaurant;
- fixed seed;
- fixed commands;
- expected event trace and outcome.

### Distribution harness

Run thousands of services/careers across named strategies:

- focused value;
- focused premium;
- broad neighborhood;
- understaffed aggressive;
- overstaffed quality;
- overmarketed unready;
- high-quality low-awareness;
- cheap low-skill;
- seasonal specialist;
- reckless expansion;
- conservative cash;
- manager-led chain.

Measure:

- median;
- p10/p90;
- failure probability;
- cash drawdown;
- recovery time;
- choice frequency;
- bottleneck distribution;
- segment satisfaction;
- strategy dominance.

### Persistence

- all supported save versions;
- corrupted save;
- interrupted write;
- mid-service;
- after content update;
- missing optional content.

### Performance

- active-agent crowd;
- peak ticket volume;
- path invalidation;
- 10x simulation;
- empire dashboard with abstract locations;
- long-run memory stability.

## 12.13 Tooling

Build tools before content volume:

- recipe validator;
- ingredient-network viewer;
- station-load calculator;
- scenario editor;
- event validator;
- save inspector;
- deterministic replay viewer;
- performance overlay;
- pathfinding heatmap;
- task-queue inspector;
- economic harness;
- localization checker;
- content dependency graph.

---

# 13. Information Architecture and UI

## UI principle

A management game is an information game. Every major decision view must communicate:

1. Current state.
2. Available options.
3. Expected consequence.
4. Risk and uncertainty.
5. Commitment.
6. Actual result.
7. Why result differed.

## Primary views

### Restaurant overview

- today/next service;
- demand;
- bookings;
- staffing gaps;
- stock risks;
- cash;
- urgent exceptions;
- recent reputation changes.

### Live service

- restaurant view;
- party patience;
- table states;
- server sections;
- station queues;
- ticket timeline;
- dishwashing;
- alerts;
- intervention controls.

### Post-service autopsy

- what was forecast;
- actual covers/check/profit;
- customer funnel;
- time distribution;
- station bottlenecks;
- top delayed tickets;
- complaints;
- lost sales;
- labor;
- waste;
- causal recommendations.

### Menu lab

- recipe list;
- menu architecture;
- price;
- popularity;
- contribution;
- station load;
- ingredients;
- mastery;
- segment fit;
- complexity;
- forecast comparison.

### Workforce

- schedule;
- coverage;
- sections/stations;
- wages;
- skill matrix;
- training;
- fatigue;
- morale;
- career risk.

### Layout

- build tools;
- valid placement;
- path and congestion heatmaps;
- table mix;
- seat-hour model;
- equipment utilization;
- saved blueprints.

### Finance

- cash;
- P&L;
- unit economics;
- prime cost;
- runway;
- loans;
- capital plan;
- forecast snapshots.

### Empire

- portfolio scorecard;
- exceptions;
- same-store sales;
- unit profit;
- leader status;
- brand;
- expansion pipeline;
- capital allocation.

## Alert philosophy

Alerts are:

- actionable;
- prioritized;
- attributable;
- suppressible when a policy handles them.

Bad alert:

> Customers are unhappy.

Good alert:

> Four dinner parties waited more than 18 minutes for entrées because the sauté station received 63% of all main-course work between 7:10 and 7:40. Two menu changes or one station-capacity change are available.

## Forecast display

Use:

- expected range;
- confidence;
- key assumptions;
- biggest downside;
- biggest opportunity;
- change from prior plan.

Do not expose unexplained raw vectors.

## Tutorial

- contextual;
- skippable;
- scenario-driven;
- teaches one decision at a time;
- never locks the player into an extended dialogue chain;
- includes “why” and causal feedback;
- lets experienced players begin in sandbox.

---

# 14. Milestone Roadmap and Proof Gates

## M-1 — Product Lock

### Question

Can the owners state one fantasy, one target player, one launch platform, and one product question without contradiction?

### Deliverables

- vision;
- pillars/anti-pillars;
- feature-parity charter;
- glossary;
- target platform decision;
- legal naming plan;
- engine candidates;
- research archive;
- M0 contract.

### Non-goals

- code;
- final formulas;
- content production;
- art style production.

### Pass

Every proposed feature can be traced to the fantasy and one meaningful decision. Expensive-to-reverse assumptions are named.

---

## M0 — Headless Service Lab

### 1. Product question

Can a player form, execute, diagnose, and revise a restaurant operating strategy using only menu, price, staffing, and capacity choices?

### 2. Target reaction

A fresh player says, without prompting:

> “I know why that service went badly, and I want to change the plan and run it again.”

### 3. Authorized scope

- one abstract restaurant;
- one district;
- three customer segments;
- three occasions;
- 12 recipes;
- four kitchen stations;
- eight employees;
- lunch and dinner;
- menu selection;
- prices;
- staffing;
- station assignment;
- seat capacity/table mix abstraction;
- service simulation;
- causal report;
- deterministic seed;
- batch harness.

### 4. Hard non-goals

Do not build:

- 2D/3D restaurant;
- movement/pathfinding;
- furniture;
- décor;
- inventory lots;
- suppliers;
- recipe editor;
- campaign;
- competitors;
- staff relationships;
- awards;
- multiplayer;
- mods;
- localization;
- final save system;
- final UI.

### 5. Effort cap

25–40 focused builder hours before mandatory review.

### 6. Required systems

- state;
- command processing;
- demand;
- customer choice;
- order generation;
- station queues;
- staff capacity;
- dish outcome;
- satisfaction;
- finance;
- report;
- seeded randomness;
- strategy harness.

### 7. Placeholder policy

- text/terminal or minimal browser/desktop form;
- hand-authored round numbers;
- no production assets;
- no animations;
- no simulated walking;
- no content polish.

### 8. Evidence

- five uncoached player sessions;
- command logs;
- post-service reports;
- distribution output for named strategies;
- recorded pass/fail notes;
- independent review.

### 9. Pass criteria

- at least four of five fresh testers correctly describe their intended strategy;
- at least four diagnose the primary bottleneck after service;
- at least three voluntarily run another service;
- at least three strategy families are viable in different market scenarios;
- no single menu/staffing option dominates all tested contexts;
- reports reconcile financially;
- same state/seed/commands reproduce the same result.

### 10. Fail/stop conditions

Stop and redesign if:

- players optimize one obvious number rather than form a restaurant plan;
- outcomes feel arbitrary;
- one strategy dominates;
- players cannot connect result to decision;
- replay desire is weak;
- the effort cap is reached without an honest test.

### 11. Repository boundary

Standalone prototype repository or clearly isolated root package with no dependency from production presentation code.

### 12. Owner decision

Continue, rewrite the core model, narrow the fantasy, or abandon.

---

## M0.5 — Calibration and Explanation

### Question

Can the model remain balanced across many seeds and can a player understand uncertainty?

### Scope

- named strategy library;
- scenario fixtures;
- distribution metrics;
- persisted pre-service forecasts;
- actual-vs-forecast autopsy;
- economic reconciliation.

### Pass

- failures occur for understandable reasons;
- expected value is sensible before variance is widened;
- uncertainty narrows with better information;
- reports preserve what was known at decision time.

---

## M1 — Spatial Gray-Box Restaurant

### Question

Does physical layout create readable, interesting decisions beyond the headless capacity model?

### Scope

- one floor;
- entrance;
- host;
- dining;
- kitchen;
- pass;
- dishwashing;
- restroom;
- basic storage;
- placeholder tables/equipment;
- customer/staff movement;
- sections/stations;
- congestion;
- live service;
- heatmaps.

### Non-goals

- final art;
- multiple floors;
- multiple restaurants;
- décor catalog;
- advanced inventory;
- campaign;
- custom recipes;
- multiplayer.

### Pass

- first-time players can identify a visible bottleneck;
- layout changes produce expected effects;
- no routine deadlock;
- stuck agents self-report and recover;
- moving a table or equipment invalidates only required paths;
- camera, scale, selection, and occlusion are locked on target hardware;
- service remains deterministic at rule level across speed settings.

---

## M2 — Persistent Restaurant

### Question

Do decisions remain meaningful over eight to twelve simulated weeks?

### Scope

- actual calendar;
- schedules;
- payroll;
- inventory lots;
- prep;
- suppliers;
- waste;
- maintenance;
- staff learning;
- morale;
- reviews;
- repeat customers;
- marketing;
- robust save/load.

### Pass

- focused and broad menus create different long-horizon pressures;
- labor decisions affect both service and retention;
- inventory policies create risk without clerical overload;
- save/load is reliable at all key states;
- no solved “always maximum” policy.

---

## M3 — Identity and Progression

### Question

Does the restaurant develop an identity the player can describe and care about?

### Scope

- restaurant concept;
- recipe variants/development;
- signature dishes;
- chef careers;
- critics;
- awards;
- capability upgrades;
- special events;
- renovations;
- one complete progression arc.

### Pass

- testers describe their restaurant differently;
- restaurant identity emerges from decisions, not a selected label alone;
- progression unlocks capabilities rather than generic multipliers;
- signature dishes have both upside and operational cost.

---

## M4 — Delegation and Second Location

### Question

Can expansion create higher-level decisions without doubling routine work?

### Scope

- second location;
- manager policies;
- staff transfers;
- templates;
- centralized reports;
- shared purchasing options;
- cannibalization;
- leader bench;
- expansion forecast.

### Pass

- the second location can operate without constant manual intervention;
- the player manages exceptions and policy;
- same-brand and new-concept expansion have different rational cases;
- overexpansion is dangerous but recoverable;
- opening does not require rebuilding every solved configuration manually.

---

## M5 — Living City and Competition

### Question

Does the market force adaptation and create stories without feeling arbitrary?

### Scope

- several districts;
- abstract competitors;
- labor market;
- market trends;
- neighborhood events;
- supplier competition;
- openings/closures;
- acquisition opportunities.

### Pass

- competitors alter rational decisions;
- player can explain market changes;
- AI does not cheat;
- the city evolves without destabilizing every week;
- events connect to state and offer tradeoffs.

---

## M6 — Campaign and Scenario System

### Question

Can scenarios teach and challenge through changed rules rather than repeated setup?

### Scope

- scenario scripting;
- objectives;
- story characters;
- rival group;
- carryover rules;
- skip-ready tutorials;
- six representative scenarios.

### Pass

- each scenario changes at least one strategic assumption;
- no scenario depends primarily on waiting;
- the player can use templates and prior knowledge;
- story supports rather than interrupts management.

---

## M7 — Production Content and Presentation

### Scope

- final art direction;
- animation;
- audio;
- accessibility;
- full content;
- localization foundation;
- performance optimization;
- complete campaign;
- sandbox generation;
- onboarding.

### Gate

No production content volume begins before M3 has passed.

---

## M8 — Release Readiness

### Scope

- stability;
- save compatibility;
- balance;
- platform QA;
- accessibility;
- tutorial;
- performance;
- crash recovery;
- content provenance;
- legal review;
- mod data foundation;
- telemetry review;
- economy exploit review.

### Release condition

The game is not “done” because features exist. It is ready when a fresh player can understand, enjoy, recover from failure, and sustain a career without one dominant strategy or intolerable micromanagement.

---

# 15. Proposed Commercial Scope

This is a ceiling to test, not an authorization to build immediately.

## Launch focus

- full-service restaurants;
- one city;
- four distinct districts;
- three cuisine families;
- one cross-cultural recipe-development system;
- approximately 60–90 well-differentiated base recipes;
- 30–45 ingredients with meaningful cross-utilization;
- 20–30 techniques/process components;
- one campaign of approximately 10–12 scenarios;
- sandbox;
- up to 4–6 owned locations in a normal career;
- staff careers and manager delegation;
- critics, fictional awards, and competitions;
- data-only mod foundation.

## Deliberately outside launch

- delivery marketplace;
- food trucks;
- hotels;
- farming;
- franchises;
- multiplayer;
- international cities;
- celebrity media career;
- full code mods;
- real-world Michelin branding;
- detailed alcohol production;
- organized crime/politics systems;
- mobile and console launch parity.

A “definitive” simulation is created by strong system interaction, not by promising every hospitality format at version 1.0.

---

# 16. Expansion Roadmap and Architectural Dependencies

## Delivery and takeout

Requires:

- packaging;
- delivery timing;
- order-channel throttling;
- separate menu variants;
- kitchen queue priority;
- reputation by channel.

Architectural requirement: orders already support source/channel and promised time.

## Bars and nightlife

Requires:

- bar seating;
- beverage production;
- intoxication policy abstraction;
- late-night demand;
- entertainment;
- security, possibly.

Architectural requirement: restaurant concept and station systems support non-kitchen production.

## Cafés, bakeries, and dessert houses

Requires:

- batch production;
- display inventory;
- morning demand;
- counter service;
- takeaway;
- shelf life.

Architectural requirement: service formats cannot assume table service.

## Catering and events

Requires:

- project contracts;
- off-site production;
- capacity reservations;
- temporary staffing;
- logistics;
- reputation risk.

Architectural requirement: a service can occur outside a permanent restaurant.

## Food trucks and pop-ups

Requires:

- mobile locations;
- weather;
- permits abstraction;
- tiny capacity;
- event demand.

Architectural requirement: location and restaurant are separate concepts.

## Fine-dining prestige

Requires:

- tasting menus;
- reservation deposits;
- critic system;
- advanced course pacing;
- service rituals;
- chef reputation.

Architectural requirement: orders support fixed menus and synchronized courses.

## Franchising

Requires:

- standards;
- franchise contracts;
- royalties;
- audits;
- territory;
- franchisee quality;
- brand risk.

Architectural requirement: ownership, brand, and operator are separate.

## Acquisitions

Requires:

- valuation;
- due diligence;
- hidden liabilities;
- integration;
- leader retention;
- rebranding.

Architectural requirement: restaurants can change ownership without losing history.

## International expansion

Requires:

- currencies;
- labor/regulation profiles;
- cuisine familiarity;
- supplier networks;
- localization;
- regional management.

Architectural requirement: money and rules cannot be hard-coded globally.

## Multiplayer/co-op

Requires early architectural restraint but not launch implementation:

- authoritative host/server;
- commands;
- conflict resolution;
- deterministic or server-authoritative state;
- permissions;
- pause policy.

Do not promise multiplayer until a contested management interaction is prototyped with real latency.

---

# 17. Risk Register

| Risk | Why it is dangerous | Early signal | Mitigation | Kill/rewrite trigger |
|---|---|---|---|---|
| Core loop becomes spreadsheet optimization | Operations lack emotion and temporality | Players stare at margin only | Service stories, spatial proof, causal events | Players do not want to rerun |
| Recipe editor is a toy | Creation has no downstream consequence | Recipes differ mostly by name | Process graph, segment fit, station load, tests | One formula produces best recipe |
| Pathfinding consumes project | Spatial simulation becomes engineering sink | Repeated stuck-agent bugs | Simple grid, reservations, benchmark, separate task AI | M1 cannot produce stable service |
| Staff AI feels unfair | Player punished by hidden choices | “Why is nobody doing this?” | inspectable tasks, assignments, reasons | Players blame AI more than strategy |
| Micromanagement explosion | More restaurants mean more clicks | routine alerts rise linearly | templates, policies, managers, batch actions | M4 doubles routine work |
| Over-simulation | Systems exist without decisions | invisible state dominates code | purpose/interaction test, abstraction | player cannot perceive system |
| One dominant strategy | Replay collapses | same menu/staffing always wins | scenario matrix, distributions | option dominates all contexts |
| Realistic margins feel unrewarding | Progress is numerically invisible | players ignore finances | readable scale, stronger early margins | cash feels irrelevant or hopeless |
| Marketing becomes free money | Demand has no downside | max spend always selected | expectations, capacity, diminishing returns | one spend level dominates |
| Content explosion | Team builds recipes instead of game | dozens before 12 are balanced | content gate and validators | new content masks core weakness |
| Expansion repeats setup | Empire fantasy becomes clerical | second location feels identical | blueprints, manager policy, transfer | players avoid expansion |
| Character system becomes RimWorld-lite | Scope and bugs explode | irrelevant needs/relationships | restaurant-decision rule | traits do not affect choices |
| Random events feel punitive | Story generator loses trust | no preparation or recovery | state-based event contracts | players reload to avoid events |
| Save corruption | Destroys emotional investment | autosave or migration failures | atomic saves, rotation, compatibility tests | any unrecoverable career loss |
| AI agent scope creep | Prototype becomes production tangle | unrequested systems appear | hard non-goals, separate reviewer | contaminated repository |
| Engine lock-in | rules tied to scenes/objects | headless harness needs engine | engine-agnostic core | cannot run sim without renderer |
| Performance at time acceleration | management games need fast-forward | speed alters behavior or stalls | fixed tick, abstraction, benchmarks | 4x cannot sustain target |
| UI hides balance | good math feels arbitrary | players miss controls/risks | hierarchy, forecast, explanation | comprehension tests fail |
| Campaign becomes tutorial prison | replay and experienced players suffer | unskippable sequence | sandbox, skip, contextual learning | players abandon onboarding |
| IP confusion | product appears official/derivative | reused names/art/story | original brand, assets, text, counsel | unresolved clearance before marketing |

---

# 18. Legal and Brand Guardrail

This is a spiritual successor, not a source-code recreation.

Do not reuse:

- “Restaurant Empire” as the product title without clearance and rights;
- character names;
- OmniFood;
- story dialogue;
- logos;
- user-interface art;
- recipe descriptions;
- music;
- textures;
- models;
- source code;
- campaign text;
- distinctive marketing presentation.

Mechanics and methods of play are treated differently from creative expression under U.S. copyright principles, but names, branding, code, art, text, and audiovisual expression create separate risks. Conduct a professional trademark and IP review before public branding or commercial release.

Create original:

- title;
- fictional city/world;
- rival organization;
- characters;
- visual identity;
- narrative;
- recipe prose;
- UI;
- data;
- sound.

Maintain `CONTENT_PROVENANCE.md` for every external asset and dataset.

---

# 19. GitHub and Open-Source Research Lessons

## OpenRCT2

Learn:

- modernization can preserve an old game's identity while improving interface, limits, AI, tools, and platforms;
- scenario and sandbox can coexist;
- plugins and editing tools extend longevity;
- command-line/headless operation supports automation and testing.

Do not copy GPL code into a proprietary project without understanding license obligations.

## OpenTTD

Learn:

- save compatibility can become a durable product promise;
- regression suites deserve a first-class repository location;
- simulation games benefit from stable data formats and long-lived migrations;
- add-on content works best with explicit contracts.

## CorsixTH

Learn:

- rooms, staff fatigue, qualifications, training, and facility dependencies create understandable operational loops;
- an open reimplementation can separate original assets from new engine work;
- room capabilities are more legible than abstract bonuses.

## Godot demos

Learn:

- use official navigation, pathfinding, headless, save/load, and UI demonstrations as references;
- branch/version matching matters;
- platform behavior must be verified on target hardware.

## Bevy examples

Learn:

- headless applications;
- fixed timesteps;
- custom schedules;
- diagnostics;
- stress tests;
- serialization;
- system-order nondeterminism detection.

Caution:

- active API evolution and Rust complexity may be expensive for this team.

## Open-source code policy

Use repositories to study:

- folder boundaries;
- testing;
- tooling;
- save migration;
- command-line entry points;
- content registries;
- plugin APIs;
- pathfinding diagnostics.

Do not copy code merely because it is visible. Record license and provenance before adopting any dependency or pattern requiring attribution.

---

# 20. AI-Agent Implementation Workflow

## Evidence fan-out

Before a major system:

1. Several read-only agents research separate questions.
2. The owner locks one design spine.
3. Builders implement non-overlapping slices.
4. One independent agent checks system seams.
5. The owner verifies on real hardware.

## Builder brief template

```text
CONTEXT
Why this slice exists.

VERIFIED STARTING STATE
What is actually present now; re-check it.

ONE PRODUCT QUESTION
A falsifiable pass/fail question.

AUTHORIZED SCOPE
Exact systems/files allowed.

HARD DO-NOT-BUILD LIST
Named temptations that are forbidden.

DESIGN CONTRACT
Definitions, invariants, owners of truth.

PROVISIONAL MILESTONES
Small checkpoints; report actual deviations.

TESTS
What automated checks prove and do not prove.

EVIDENCE
Logs, screenshots, recordings, benchmarks.

STOP
The exact point at which the agent halts.

HANDOFF
Update CURRENT_STATE, NEXT_ACTION, DECISIONS, and deferred work.
```

## Independent reviewer checklist

- Reproduce from clean checkout.
- Confirm no unauthorized files or dependencies.
- Inspect design invariants.
- Run tests independently.
- Try invalid commands.
- Compare same-seed replay.
- Save/load mid-state.
- Inspect causal report.
- Challenge dominant strategies.
- Verify screenshots/video, not only green tests.
- State verdict and action.

## No silent decisions

An agent must not silently:

- add a system;
- change a formula;
- introduce a dependency;
- alter save schema;
- rename stable IDs;
- add RNG;
- move engine truth into UI;
- change milestone scope;
- “improve” a locked invariant.

It must stop and surface the decision.

---

# 21. Areas Requiring Prototyping

Ranked by expensive-to-reverse risk.

## 1. Core service decision loop

Will menu, price, staffing, and capacity produce compelling revision?

## 2. Causal explanation

Can the game explain a failure without exposing incomprehensible math?

## 3. Spatial pathfinding and task AI

Can a busy service remain stable and readable?

## 4. Recipe development

Can creativity coexist with balance, or will players discover one optimal construction formula?

## 5. Menu complexity

Does an emergent complexity cost work better than a hard menu cap?

## 6. Customer segmentation

How many segments create strategy without noise?

## 7. Active service control

How much intervention feels managerial rather than frantic?

## 8. Thin-margin economy

What degree of abstraction preserves pressure while keeping progress satisfying?

## 9. Staff character depth

What is the minimum personality model that creates attachment and staffing decisions?

## 10. Delegation

Can manager policies feel trustworthy and inspectable?

## 11. Multi-location abstraction

When should a restaurant continue full simulation, reduced simulation, or statistical simulation?

## 12. Camera and presentation

2D, 2.5D, or 3D must be proven with selection, occlusion, density, and target hardware.

## 13. Campaign carryover

How much progress should carry between scenarios without trivializing them?

## 14. Competition format

Can contests feel exciting without mandatory twitch play?

## 15. Mod data boundary

Which content types can be safely extended while preserving saves?

---

# 22. Questions the Owners Still Need to Answer

These are ordered by cost of reversing the answer.

## Product and platform

1. Is Windows desktop the first and only launch platform?
2. Is the game mouse-and-keyboard first?
3. Is the world 2D, 2.5D, or fully 3D?
4. Is the camera fixed-isometric, rotatable, or free?
5. Is single-player the only launch requirement?
6. Is commercial release the goal or a private project?

## Fantasy and tone

7. Is the player explicitly a chef-owner, an owner-operator, or an unnamed business founder?
8. Is the tone grounded, playful, satirical, or cartoonish?
9. Is food culture treated realistically, fictionally, or as an exaggerated world?
10. Is the emotional center the restaurant, the employees, the chef, or the empire?
11. Can the player become famous personally, or only build famous restaurants?

## Service interaction

12. Can the player pause?
13. How much can the player change during live service?
14. Are emergency interventions limited resources or ordinary controls?
15. Is direct cooking ever playable?
16. Is a service watched continuously or summarized when the player chooses?

## Simulation depth

17. Should inventory use recipe portions, standardized units, or detailed weights?
18. Are dietary restrictions central or supporting?
19. How realistic should alcohol service be?
20. Are taxes, leases, and labor law merely abstractions?
21. Should weather exist at launch?
22. Should restaurants close between services for explicit prep?

## Content and authorship

23. How free is recipe creation?
24. Can players name recipes and write descriptions?
25. Can recipes violate real culinary logic?
26. Is cuisine authenticity a mechanic, a tag, or not judged?
27. How many cuisine families are required for launch identity?
28. Are user-created recipes shareable?

## Progression

29. Campaign first or sandbox first?
30. Does campaign progress carry into sandbox?
31. Is bankruptcy a hard game over?
32. Can the player sell a restaurant and continue?
33. Is there an end state or only legacy goals?
34. Does time advance across years and generations?

## Business growth

35. Is launch scope one restaurant, several locations, or a true empire?
36. Are all restaurants fully simulated while viewed?
37. Does the player own brands, individual restaurants, or a holding company?
38. Are acquisitions required at launch?
39. Is franchising a core fantasy or expansion?

## Art and identity

40. What is the visual comparison target?
41. How stylized are people and food?
42. Must dishes be visually represented individually?
43. How much object customization matters?
44. Is there an original fictional city or real-world cities?
45. What title and brand can be legally cleared?

## Production constraints

46. What is the actual team skill profile?
47. Which engine does the builder already understand?
48. What hardware is the minimum target?
49. What budget exists for art, audio, legal, and QA?
50. How much original content can the team realistically produce?
51. Will outside modders or contributors be supported?
52. Who has final design authority when the brothers disagree?

---

# 23. Locked Decisions Recommended Now

Unless the owners reject them explicitly, lock these for M0:

1. The fantasy sentence in Section 0.
2. Desktop-first single-player.
3. Pause and speed controls.
4. Menu as the central strategic system.
5. Demand and satisfaction remain separate.
6. One authoritative simulation truth.
7. Headless deterministic harness before a visual restaurant.
8. C# engine-agnostic simulation core.
9. No production art before M1 passes.
10. No multiple restaurants before persistent single-restaurant play passes.
11. No delivery, franchising, multiplayer, or code mods for launch proof.
12. Every new capability must create a tradeoff.
13. Every historical forecast/review/result remains immutable.
14. Every AI decision and task wait can be explained.
15. Expansion must reduce routine work through delegation and templates.
16. The original game's creative expression will not be reused.

---

# 24. Immediate Next Planning Sequence

No production coding begins yet.

## Step 1 — Owner answer sheet

Answer the expensive-to-reverse questions in Section 22, beginning with platform, camera, player role, tone, and service interaction.

## Step 2 — Research lock

Create a source-backed archaeology table for every original feature:

```text
Feature
Verified original behavior
Why players valued it
Known failure
Preserve/Modernize/Deepen/Replace/Defer/Remove
Target successor behavior
Proof milestone
```

## Step 3 — M0 numeric design

Author only:

- three customer segments;
- three occasions;
- 12 recipes;
- four stations;
- eight employees;
- three market scenarios;
- 10 named strategies;
- initial economic targets.

Do not add content outside that matrix.

## Step 4 — M0 interface mock

Create a clickable or paper mock for:

- pre-service plan;
- commit;
- service result;
- causal autopsy;
- revise.

Test comprehension before the simulation is complete.

## Step 5 — Engine bake-off

Run the small engine decision gate only after M0 proves the loop.

## Step 6 — Builder contract

Hand the chosen coding agent the exact M0 contract, hard non-goals, invariants, tests, evidence requirements, and stop condition.

## Step 7 — Independent gate

A separate reviewer verifies technical truth. Then five uncoached players test comprehension and replay desire.

## Step 8 — Owner decision

Continue, rewrite, narrow, or abandon. Do not begin M1 merely because M0 runs.

---

# 25. Final Product Standard

The definitive restaurant management simulation is not the game with the most recipes, cities, furniture, or accounting fields.

It is the game in which a player can say:

- “I built this kind of restaurant on purpose.”
- “I understand why tonight succeeded or failed.”
- “My menu changes how the kitchen works.”
- “My staff became a team.”
- “This location has an identity.”
- “Expansion forced me to become a different kind of leader.”
- “The disaster was my fault, but I know how to recover.”
- “My restaurant created a story I want to tell someone.”

That is the standard against which every system, milestone, and line of code should be judged.


---

# Appendix A — Research Basis

This plan synthesizes the following source families. These sources are evidence for design analysis, not specifications to copy.

## Original game archaeology

- [Let's Play Archive — Restaurant Empire, Part 1](https://lparchive.org/Restaurant-Empire/Update%2001/)
- [GameFAQs — Trevor Chan's Restaurant Empire Guide and Walkthrough](https://gamefaqs.gamespot.com/pc/561054-trevor-chans-restaurant-empire/faqs/47456)
- [Something Awful — Armand Leboeuf's Kitchen Nightmares: Let's Play Restaurant Empire](https://forums.somethingawful.com/showthread.php?threadid=3862045)
- [Restaurant Empire II — Steam](https://store.steampowered.com/app/32900/Restaurant_Empire_II/)

## Comparable games and player-response evidence

- [Chef: A Restaurant Tycoon Game — Steam](https://store.steampowered.com/app/886900/Chef_A_Restaurant_Tycoon_Game/)
- [Chef community reviews](https://steamcommunity.com/app/886900/reviews/?browsefilter=toprated)
- [Big Ambitions — Steam](https://store.steampowered.com/app/1331550/Big_Ambitions/)
- [Big Ambitions community reviews](https://steamcommunity.com/app/1331550/reviews/)
- [Two Point Hospital review — GameSpot](https://www.gamespot.com/reviews/two-point-hospital-review-laughter-is-the-best-med/1900-6416981/)
- [Two Point Campus — Steam](https://store.steampowered.com/app/1649080/Two_Point_Campus/)
- [Dave the Diver — Steam](https://store.steampowered.com/app/1868140/DAVE_THE_DIVER/)
- [Project Highrise — Steam](https://store.steampowered.com/app/423580/Project_Highrise/)
- [RimWorld overview](https://rimworldwiki.com/wiki/About_RimWorld)
- [Factorio systems overview](https://www.factorio.com/game/content)

## Restaurant operations and economics

- [Cornell/eCornell — Restaurant Revenue Management](https://ecornell.cornell.edu/certificates/hospitality-and-foodservice-management/restaurant-revenue-management/)
- [National Restaurant Association — Elevated costs and restaurant profitability](https://restaurant.org/research-and-media/research/restaurant-economic-insights/analysis-commentary/elevated-costs-continue-to-pressure-restaurant-profitability/)
- [National Restaurant Association — Restaurant labor costs](https://www.restaurant.org/research-and-media/research/restaurant-economic-insights/analysis-commentary/restaurant-labor-costs-are-well-above-historical-averages/)

## Architecture and open-source patterns

- [OpenRCT2](https://github.com/OpenRCT2/OpenRCT2)
- [OpenRCT2 command-line Docker images](https://github.com/OpenRCT2/openrct2-docker)
- [OpenTTD](https://github.com/OpenTTD/OpenTTD)
- [OpenTTD savegame interoperability](https://wiki.openttd.org/en/Manual/Interoperability)
- [CorsixTH](https://github.com/CorsixTH/CorsixTH)
- [Godot demo projects](https://github.com/godotengine/godot-demo-projects)
- [Godot headless/dedicated server documentation](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_dedicated_servers.html)
- [Bevy examples](https://github.com/bevyengine/bevy/blob/main/examples/README.md)

## Legal guardrails

- [U.S. Copyright Office — Games](https://www.copyright.gov/register/tx-games.html)
- [U.S. Copyright Act, Section 102](https://www.copyright.gov/title17/92chap1.html)
- [USPTO — Likelihood of confusion](https://www.uspto.gov/trademarks/search/likelihood-confusion)

## Internal planning inputs

- *How to Build Your Next Game Faster* — uploaded project-planning handbook.
- *Start Here* — uploaded quick orientation.
- Uploaded remake-methodology notes emphasizing decision structures, authoritative truth, deterministic harnesses, forecast snapshots, vertical proofs, and save durability.

Research should continue during each milestone, but new findings do not automatically authorize new scope.
