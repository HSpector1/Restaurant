# RestaurantSim.App — M1A playable visual graybox

A Blazor WebAssembly front-end that puts the **frozen M0 simulation** (`RestaurantSim.Core`, unchanged) behind a
clickable interface: choose a market, build a menu, price it, staff the stations, set seating, see who the plan
attracts, open for service, watch it unfold, read the post-service report, and revise. No final art — the loop is
the point. Design lock: [`docs/design/M1A-GRAYBOX-CONTRACT.md`](../../docs/design/M1A-GRAYBOX-CONTRACT.md).

## Run it

```bash
# from the repo root (requires the .NET 8 SDK, pinned in global.json)
dotnet run --project src/RestaurantSim.App
# then open the http://localhost:xxxx URL it prints
```

Or on a fixed port:

```bash
dotnet run --project src/RestaurantSim.App -c Release --urls http://localhost:5199
```

## What it is / isn't
- **Is:** a deterministic read-model over the M0 core. It builds a `ServicePlan`, calls `Forecaster.Compute`
  and `ServiceSimulator.Run(..., CaptureLog: true)`, and renders the outputs. The seed is fixed (20260728), so a
  change in the result comes from what you changed.
- **Isn't:** a change to the sim. `RestaurantSim.Core` is byte-frozen at the reviewed M0 head. No city, campaign,
  art, save, or balance changes (see the contract's non-goals).

## Layout
- `GameState.cs` — app state + the only bridge to the frozen core (build plan, recompute forecast, run service,
  parse the service-log frames for the animation). All formatting is UI-only.
- `Pages/Play.razor` — the whole loop as a three-phase page (Plan → Service → Report).
- `wwwroot/css/game.css` — greybox styling.

## Deploy (later)
Static WASM output (`dotnet publish -c Release`) can be served from any static host (e.g. Cloudflare Pages behind
Access, matching the other apps), or handed to external testers as a link when human testing resumes.
