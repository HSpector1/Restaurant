# M1A Graybox — Cloudflare Pages + Access deploy runbook

Deploys the exact PR #10 candidate as a frozen, deterministic, Access-protected browser-review build.
No server, no database, no Pages Functions. Chain: **exact PR #10 commit → Release Blazor WASM publish →
Cloudflare Pages → Cloudflare Access → browser review.**

## What the assistant already did (reproducible, no Cloudflare account needed)
- Froze + verified the candidate (146 tests x2, 0 warnings; Core byte-identical to `c360ebc`).
- Added the in-app build-identity footer (commit / core baseline / seed, from `build-info.json`).
- Authored the deploy config: `wwwroot/_redirects` (SPA fallback), `wwwroot/_headers` (cache), and
  `deploy/publish.sh` (reproducible Release publish that stamps the deployed commit).
- Verified the exact publish output in Chrome, Safari (WebKit), and Firefox across desktop viewports.

## What only you (Howard) can do — the live deploy needs your Cloudflare account
The assistant has **no** Cloudflare credentials in this environment (no API token, wrangler is unauthenticated),
and cannot invent your domain or the reviewers' identities. Do these steps (they take a few minutes):

### 0. Build the static site (already reproducible)
```bash
cd ~/Restaurant-m1a
bash deploy/publish.sh          # -> ~/Restaurant-m1a/publish/wwwroot  (deploy this dir)
```

### 1. Authenticate wrangler to YOUR account
In the Claude prompt, run it as a session command so the login output lands here:
```
! npx wrangler login
```
(or export a scoped token: `CLOUDFLARE_API_TOKEN` with **Pages:Edit** + **Access: Apps and Policies:Edit**).

### 2. Create the Pages project + deploy (direct upload — reproducible, no CF-side .NET build)
```bash
npx wrangler pages project create restaurant-m1a --production-branch m1a/graybox-ui
npx wrangler pages deploy ~/Restaurant-m1a/publish/wwwroot \
  --project-name restaurant-m1a --branch m1a/graybox-ui --commit-dirty=true
```
This yields a `https://<hash>.restaurant-m1a.pages.dev` preview and the production
`https://restaurant-m1a.pages.dev`. **Config values** (record these): build command = `bash deploy/publish.sh`;
output dir = `publish/wwwroot`; .NET SDK = **8.0.423** (pinned in `global.json`); project path =
`src/RestaurantSim.App`; env vars = none; SPA fallback = `_redirects` (`/* /index.html 200`); compression =
Cloudflare auto brotli/gzip; preview deployments = per non-production branch.

### 3. Pin a FROZEN review hostname to this exact commit
Direct-upload deployments are immutable per upload, so the deployment URL itself is already pinned. For a stable
name, either use the immutable `https://<hash>.restaurant-m1a.pages.dev` preview URL, **or** attach a custom
subdomain on a domain you own (e.g. `restaurant-m1a.<your-domain>`) in Pages → Custom domains. Do **not** push
unrelated branches to `restaurant-m1a`'s production branch during testing, so the frozen build is not replaced.

### 4. Protect it with Cloudflare Access (Zero Trust)
Zero Trust dashboard → Access → Applications → Add a **self-hosted** application:
- Application domain: the review hostname from step 3.
- Identity: email one-time-PIN (simplest) or Google/GitHub SSO.
- Policy: **Allow**, include emails — Howard (howardzspector@yahoo.com) + Aaron + each named independent reviewer.
- Session duration: e.g. 24h.

**Adding testers later:** edit that Access policy's Allow rule and add their emails (or add an "Allow @domain"
rule for a trusted group). No redeploy needed.

### 5. Confirm (once live)
- Logged-out request to the hostname returns the Access login (assets do not load unauthenticated).
- After login, `index.html`, `_framework/*.wasm`, `css/game.css`, `build-info.json` all load (200).
- Refresh and a direct route both resolve (SPA fallback).
- The footer shows the deployed commit; a run at seed 20260728 reproduces `07A77B00212E4282`.

## Do NOT
Merge PR #10 · publish openly without Howard's OK · add Pages Functions/servers/DB · change the sim.
