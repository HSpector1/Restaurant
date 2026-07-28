# M0 Dominance Search Report

Closes audit finding H2: the old 'no dominant strategy' claim only compared 9 hand-authored plans.
This bounded random search over the DECISION SPACE (menu subset, prices, staffing, seats) looks for
any configuration that beats the best NAMED strategy in ALL three markets by a material margin.

Searched **500** random configurations x 40 seeds. Named-best medians: lunch-rush $236.70, social-dinner $542.25, enthusiast-evening $1054.92.

**Configurations that dominate all 3 markets by >= $150.00: 1.**

Best such config (min cross-market edge $340.46): menu[Classic Burger@$26.55, Roast Chicken@$52.14, Seared Scallops@$41.04, Veggie Bowl@$29.54] seats 36, 8 staff

> KNOWN RESIDUAL (audit NEW-1): the menu-coherence lever fixes the value-chassis-plus-premium-anchor
> exploit, but a UNIFORMLY-OVERPRICED COHERENT menu can still dominate because M0 has no repeat-visit
> or reputation feedback, so quality/price expectations have no economic teeth within a single service.
> This is the disclosed throughput-vs-quality M0 boundary (DECISION-LOG D-012); giving price a
> countervailing cost is an M0.5/M1 concern, not something to hack in this bounded pass. NOT hidden.
