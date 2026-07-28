using System.Text;

namespace RestaurantSim.Core;

/// <summary>
/// Formats authoritative results into human-readable text. This is a read-model view: it only
/// reads ServiceResult / ForecastSnapshot and computes no new simulation truth.
/// </summary>
public static class TextReport
{
    private static string Pct(int bp) => (bp / 100) + "%";

    public static string PlanSummary(M0World w, ServicePlan plan)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"PLAN: {plan.Name}");
        sb.AppendLine($"  Seats: {plan.Seats}   Walk-in acceptance: {Pct(plan.WalkInAcceptanceBp)}");
        sb.AppendLine("  Menu:");
        foreach (var m in plan.Menu.OrderBy(m => w.Recipe(m.RecipeId).Course).ThenBy(m => m.RecipeId))
        {
            var r = w.Recipe(m.RecipeId);
            sb.AppendLine($"    [{r.Course,-7}] {r.Name,-18} {new Money(m.PriceCents),8}  (station {r.Station}, {r.ActiveMinutes}m, cost {new Money(r.IngredientCostCents)})");
        }
        sb.AppendLine("  Crew:");
        foreach (var kv in plan.Assignments.OrderBy(k => k.Key))
            sb.AppendLine($"    {w.Employee(kv.Key).Name,-7} -> {kv.Value}");
        return sb.ToString();
    }

    public static string Forecast(ForecastSnapshot f)
    {
        var sb = new StringBuilder();
        sb.AppendLine("FORECAST (committed before service; immutable):");
        sb.AppendLine($"  Demand opportunity:    {f.DemandOpportunity} covers (best case if all completed)");
        sb.AppendLine($"  Expected covers:       {f.ExpectedCovers} (completed, after peaking & walkouts)");
        sb.AppendLine($"  Expected revenue:      {f.ExpectedRevenue}");
        sb.AppendLine($"  Expected contribution: {f.ExpectedContribution}   low-confidence range [{f.ContributionLow} .. {f.ContributionHigh}]  ({Pct(f.ConfidenceBp)} confidence)");
        sb.AppendLine("  Key assumptions:");
        foreach (var a in f.KeyAssumptions) sb.AppendLine($"    - {a}");
        return sb.ToString();
    }

    public static string Autopsy(M0World w, ServiceResult r, ForecastSnapshot? forecast = null)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"====== POST-SERVICE AUTOPSY  [{r.ScenarioId}] {r.PlanName}  seed {r.Seed} ======");
        if (forecast != null)
        {
            long dc = r.Contribution.Cents - forecast.ExpectedContribution.Cents;
            sb.AppendLine($"FORECAST vs ACTUAL:");
            sb.AppendLine($"  Covers:       forecast {forecast.ExpectedCovers,5}   actual {r.CoversServed,5}");
            sb.AppendLine($"  Contribution: forecast {forecast.ExpectedContribution,9}   actual {r.Contribution,9}   diff {new Money(dc)}");
            sb.AppendLine();
        }
        sb.AppendLine("DEMAND FUNNEL:");
        sb.AppendLine($"  Attempted parties (after market/pricing): {r.DemandGenerated}");
        sb.AppendLine($"  Served parties: {r.PartiesServed}   covers: {r.CoversServed}");
        sb.AppendLine($"  Lost to seating/capacity: {r.LostToCapacity}   walked out waiting: {r.LostToWait}   no acceptable dish: {r.LostToMenuFit}");
        sb.AppendLine();
        sb.AppendLine("ECONOMY:");
        sb.AppendLine($"  Revenue:        {r.Revenue,9}");
        sb.AppendLine($"  Ingredients:   -{r.IngredientCost,9}");
        sb.AppendLine($"  Labor:         -{r.LaborCost,9}");
        sb.AppendLine($"  Fixed overhead:-{r.FixedOverhead,9}");
        sb.AppendLine($"  CONTRIBUTION:   {r.Contribution,9}   {(r.Profitable ? "(profit)" : "(LOSS)")}");
        sb.AppendLine();
        sb.AppendLine($"SERVICE: avg ticket {r.AvgTicketTimeMin} min   service failures {r.ServiceFailures}   menu-complexity load +{Pct(r.ComplexityPenaltyBp)}   overall satisfaction {r.OverallSatisfaction}/1000");
        sb.AppendLine();
        sb.AppendLine("BY DISH:");
        sb.AppendLine($"  {"dish",-18} {"ord",4} {"dlv",4} {"fail",4} {"qual",5} {"revenue",9} {"contrib",9}");
        foreach (var d in r.Dishes)
            sb.AppendLine($"  {d.Name,-18} {d.Ordered,4} {d.Delivered,4} {d.Failed,4} {d.AvgQuality,5} {d.Revenue,9} {d.Contribution,9}");
        sb.AppendLine();
        sb.AppendLine("BY SEGMENT (satisfaction 0-1000; F=food W=wait S=service V=value):");
        foreach (var s in r.Segments)
            sb.AppendLine($"  {s.Name,-16} parties {s.Parties,3} covers {s.Covers,3}  sat {s.AvgSatisfaction,4}  (F{s.AvgFood} W{s.AvgWait} S{s.AvgService} V{s.AvgValue})");
        sb.AppendLine();
        sb.AppendLine("BY STATION (utilization / peak queue / dishes / staff):");
        foreach (var s in r.StationsOut)
            sb.AppendLine($"  {s.Name,-8} util {Pct(s.UtilizationBp),5}  peakQ {s.PeakQueue,3}  dishes {s.DishesProduced,4}  staff {s.Staff}");
        sb.AppendLine();
        sb.AppendLine("CAUSAL SUMMARY:");
        sb.AppendLine($"  {r.BottleneckCause}");
        var most = r.MostProfitableRecipeId > 0 ? w.Recipe(r.MostProfitableRecipeId).Name : "n/a";
        var least = r.LeastUsefulRecipeId > 0 ? w.Recipe(r.LeastUsefulRecipeId).Name : "n/a";
        sb.AppendLine($"  Most profitable dish: {most}   Least useful dish: {least}   Busiest station: {r.HighestPressureStation} (a condition, not necessarily the primary loss)");
        sb.AppendLine($"  checksum: {r.Checksum:X16}");
        return sb.ToString();
    }
}
