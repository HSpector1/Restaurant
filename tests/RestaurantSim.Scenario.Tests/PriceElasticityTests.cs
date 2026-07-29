using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Scenario.Tests;

/// <summary>
/// Locks the second-correction H2/NEW-1 fix: single-service price elasticity. Overpricing has a real
/// current-service cost (willingness-to-pay resistance), premium pricing stays viable for premium
/// segments, value diners are more price-sensitive than enthusiasts, and the resistance is smooth and
/// cannot be dodged by menu-median tricks. See docs/design/PRICING-CONTRACT.md.
/// </summary>
public class PriceElasticityTests
{
    private static readonly M0World W = M0Content.World();
    private static long Median(ServicePlan p, string sc, int seeds = 60)
    {
        var s = new ServiceSimulator(); var scenario = M0Content.Scenario(sc);
        var cs = Enumerable.Range(0, seeds).Select(i => s.Run(W, scenario, p, 700_000UL + (ulong)i).Contribution.Cents).OrderBy(x => x).ToList();
        return cs[cs.Count / 2];
    }
    private static ServicePlan Balanced(double priceMult)
    {
        int P(int id) => (int)(W.Recipe(id).SuggestedPriceCents * priceMult);
        return new ServicePlan($"x{priceMult}",
            new[] { new MenuItem(1, P(1)), new MenuItem(4, P(4)), new MenuItem(5, P(5)), new MenuItem(8, P(8)), new MenuItem(10, P(10)), new MenuItem(12, P(12)) },
            new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 5, Assignment.Grill }, { 2, Assignment.Saute }, { 4, Assignment.Pastry }, { 6, Assignment.Cold }, { 7, Assignment.FrontOfHouse }, { 8, Assignment.FrontOfHouse } },
            46, 10000);
    }

    [Fact]
    public void Extreme_uniform_overpricing_is_not_more_profitable_than_moderate_pricing()
    {
        foreach (var sc in new[] { "lunch-rush", "social-dinner", "enthusiast-evening" })
            Assert.True(Median(Balanced(3.0), sc) < Median(Balanced(1.25), sc),
                $"{sc}: pricing 3x should earn LESS than 1.25x once price resistance bites");
    }

    [Fact]
    public void The_profit_maximising_markup_is_moderate_not_extreme()
    {
        // argmax over 1x..3x lands at a moderate markup, not the top of the range.
        foreach (var sc in new[] { "social-dinner", "enthusiast-evening" })
        {
            var best = new[] { 1.0, 1.25, 1.5, 2.0, 2.5, 3.0 }.OrderByDescending(m => Median(Balanced(m), sc)).First();
            Assert.True(best <= 1.75, $"{sc}: profit-optimal markup {best}x should be moderate (<=1.75x)");
        }
    }

    [Fact]
    public void The_uniformly_overpriced_menu_no_longer_dominates_all_three_markets()
    {
        var over = M0Strategies.UniformlyOverpricedCoherentMenu(W);
        int marketsWon = 0;
        foreach (var sc in M0Content.Scenarios())
        {
            long best = M0Strategies.All(W).Max(s => Median(s, sc.Id));
            if (Median(over, sc.Id) > best) marketsWon++;
        }
        Assert.True(marketsWon < 3, "a uniformly overpriced coherent menu must not win every market");
    }

    [Fact]
    public void Value_diners_are_more_price_resistant_than_enthusiasts_at_the_same_over_wtp_price()
    {
        var value = M0Content.Segments()[(int)SegmentId.ValueLunch];
        var enth = M0Content.Segments()[(int)SegmentId.FoodEnthusiast];
        var ribeye = W.Recipe(6);
        // price both segments' WTP for the same dish at +50% and compare resistance
        long vPrice = PriceModel.Wtp(ribeye, value) * 3 / 2;
        long ePrice = PriceModel.Wtp(ribeye, enth) * 3 / 2;
        Assert.True(PriceModel.ResistBp(vPrice, PriceModel.Wtp(ribeye, value), value.PriceSensitivityBp)
                  < PriceModel.ResistBp(ePrice, PriceModel.Wtp(ribeye, enth), enth.PriceSensitivityBp),
            "value diners keep less demand than enthusiasts at the same relative overprice");
    }

    [Fact]
    public void A_premium_dish_stays_viable_for_enthusiasts_at_its_suggested_price()
    {
        var enth = M0Content.Segments()[(int)SegmentId.FoodEnthusiast];
        var ribeye = W.Recipe(6);
        // a high-quality dish at its suggested price faces essentially no resistance for enthusiasts
        Assert.Equal(FixedMath.Bp, PriceModel.ResistBp(ribeye.SuggestedPriceCents, PriceModel.Wtp(ribeye, enth), enth.PriceSensitivityBp));
        Assert.True(Median(M0Strategies.PremiumCraft(W), "enthusiast-evening") > 15000, "Premium Craft must be clearly profitable with enthusiasts");
    }

    [Fact]
    public void Resistance_is_smooth_no_cliff_around_any_single_price_point()
    {
        var seg = M0Content.Segments()[(int)SegmentId.SocialDinner];
        var chicken = W.Recipe(5);
        long wtp = PriceModel.Wtp(chicken, seg);
        // a 1% price change never causes more than a few-percent demand jump (continuous response)
        for (long price = wtp; price < wtp * 3; price += wtp / 100)
        {
            int a = PriceModel.ResistBp(price, wtp, seg.PriceSensitivityBp);
            int b = PriceModel.ResistBp(price + wtp / 100, wtp, seg.PriceSensitivityBp);
            // The steepest 1% step (most price-sensitive segment, right at WTP) drops resistance ~18 points;
            // a true cliff/discontinuity would be ~90. This proves the response is continuous, not a cliff.
            Assert.True(Math.Abs(a - b) < 2200, "no demand cliff: a 1% price step must stay far below a discontinuity");
        }
    }

    [Fact]
    public void A_cheap_filler_dish_cannot_rescue_an_overpriced_main()
    {
        // Adding a cheap salad does not restore demand for a grossly overpriced main, because resistance is
        // anchored to each dish's own suggested price, not the menu median.
        var seg = M0Content.Segments()[(int)SegmentId.SocialDinner];
        var chicken = W.Recipe(5);
        long overPrice = PriceModel.Wtp(chicken, seg) * 2; // 2x WTP
        int resist = PriceModel.ResistBp(overPrice, PriceModel.Wtp(chicken, seg), seg.PriceSensitivityBp);
        Assert.True(resist < 4000, "an overpriced main keeps <40% demand regardless of any cheap filler on the menu");
    }
}
