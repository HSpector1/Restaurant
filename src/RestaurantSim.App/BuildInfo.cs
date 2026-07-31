namespace RestaurantSim.App;

/// <summary>
/// Review build identity, loaded from wwwroot/build-info.json at startup and shown in the footer so a
/// reviewer can see exactly which commit / core baseline / seed a browser session represents. The publish
/// script (deploy/publish.sh) overwrites commit + built at deploy time; the committed file is the dev default.
/// </summary>
public sealed record BuildInfo(
    string Commit = "local-dev",
    string Built = "(dev build)",
    string CoreBaseline = "c360ebc",
    string Seed = "20260728");
