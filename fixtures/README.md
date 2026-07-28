# fixtures/

Reserved for external, data-driven fixture files (JSON/CSV) in later milestones.

In **M0**, the fixtures (3 customer segments, 12 recipes, 8 employees, 3 market scenarios, 9 named
strategies) are authored as typed, immutable code in `src/RestaurantSim.Core/M0Content.cs` and
`src/RestaurantSim.Core/Strategies.cs` — hand-authored round numbers, per the M0 placeholder policy. When
content moves to external schema-validated data (M2+/content pipeline), it will live here with stable IDs
and provenance.
