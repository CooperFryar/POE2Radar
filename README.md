# POE2Radar Offline

An external, mostly read-only **map/radar overlay for Path of Exile 2**.

It attaches to the PoE2 client, reads game state directly out of process memory (no injection, no
hooks), and draws a separate terrain and entity map — plus an optional auto-flask
quality-of-life feature.

The overlay runs without outbound internet requests. Its dashboard serves game data over the local
loopback interface at `http://127.0.0.1:7777`. Settings and any pricing cache are stored on disk.

The overlay reads the game's process memory. Using it can put your account at risk under the
[Grinding Gear Games third-party policy](https://www.pathofexile.com/developer/docs#policy).

## Features

- **Radar map** — press **backtick** to show or hide the player-centered terrain and entity map.
  Scroll to pan vertically. Tilt the wheel or hold Shift while scrolling to pan horizontally. The
  radar resumes following your character after two seconds without scrolling. PoE2's own map takes
  priority when open.
- **Entity radar** — alive enemies (red), NPCs, chests, area transitions, other players, and
  **POIs** (anything the game flags with a minimap icon) shown with a ring. Optional world-space
  **HP bars** over monsters.
- **Tile landmarks** — static features pulled from terrain tile data (boss arenas, area
  transitions, …), shown the moment you enter an area, with community-curated friendly names.
- **Atlas overlay** — on the open Atlas, highlights and labels nodes by content/map type, draws
  off-screen arrows to tracked maps, and auto-routes: shortest-hop route lines from where you are
  to every tracked tile, with hop counts. Track boss tiers (Deadly, Twinned, …), special maps
  (Citadels, Towers, Unique maps), and any content type; biome-coloured borders on tracked labels.
- **Loot values** — reads market prices from an existing `config/price_cache.json` created by the
  upstream overlay. Place a copy next to the local settings and restart to load it. Prices remain
  dated to the cache snapshot. With no cache, monetary estimates are unavailable.
- **League reward values** — when a local price cache is available, value chips on every
  **Ritual** tribute-shop tile, a **Runeshape monolith's** best reward and rune count shown on the
  map *before* you open it, and prices on the **Runeforge** (Runeshape Combinations) panel.
- **Monster threat detection** — flags dangerous rare/magic monster mods and auras.
- **Navigation** — pick any landmark, POI, or entity as a destination and the overlay draws a
  smoothed A* route to it on the radar map or as waypoints on the world ground when both maps
  are closed. Multi-select (each route its own color). Auto-nav patterns (e.g. the expedition
  encounter) re-acquire their target automatically in each new zone.
- **Customizable icons & display rules** — per-rule icon shape/color/size/opacity, editable live in
  the dashboard; drop your own `*.svg` into the `icons/` folder next to the exe to add or override
  any icon.
- **Auto-flask** (opt-in input) — presses the life/mana flask key below a Life, Energy Shield, or
  mana threshold (selectable). Hard-gated: only when PoE2 is the foreground window, with cooldowns
  and a switch in the dashboard or via **F8**. Auto-flask starts off with fresh settings.
- **Web dashboard** (`http://127.0.0.1:7777`, or **F12** in-game) — a local control panel: a
  searchable list of every entity/landmark you can click to navigate to, plus settings tabs (radar
  display + icon styling, monster HP bars, atlas tracking, loot value display, monster-mod
  rules, auto-flask tuning). Requests must come from loopback. Settings changes require the
  dashboard's own origin and a JSON body.
  Read endpoints: `GET /state`, `/entities`, `/landmarks`, `/api/icons`.

## Run the Windows build

Extract the Windows x64 package to a local folder. Start PoE2 and load into an area, then run
`POE2Radar.Overlay.exe`. The packaged executable includes the .NET runtime. If process access is
denied, the overlay may require administrator access. Pass `--no-input` to disable flask input
for that session.

## Build from source

Requires the **.NET 10 SDK**, Windows x64.

```powershell
dotnet build POE2Radar.slnx
./publish.ps1 offline
```

Building may contact NuGet to restore dependencies.

To **exit**: right-click the **POE2Radar system-tray icon → Exit**, or press **F9** (or close the
console window).

Press **F6** to route to the nearest landmark or point of interest and **F7** to clear routes.
With the Atlas open, **F10** inspects the hovered tile and sets a route start or end.
**F8** toggles auto-flask, **F9** quits, and **F12** opens the dashboard.

## Architecture

Three projects:

- `src/POE2Radar.Core` — memory plumbing (`OpenProcess` + `NtReadVirtualMemory`), the PoE2 offset
  table (`Game/Poe2Offsets.cs`), and the live read layer (`Game/Poe2Live.cs`).
- `src/POE2Radar.Overlay` — the radar `.exe`: attaches, AOB-resolves the game roots, runs the tick
  loop, renders the Direct2D overlay, serves the API, and (opt-in) drives auto-flask input.
- `src/POE2Radar.Research` — dev-time offset discovery/validation tools (AOB scan, HP value-scan,
  entity/tile/UI probes, an area-change watcher). Never linked into the overlay binary.

## Offsets & patches

PoE2 memory offsets drift with game patches. Validated offsets live in `Game/Poe2Offsets.cs`
(each marked `✓` when confirmed live). After a patch that breaks reads, use the `POE2Radar.Research`
probes to re-discover them. There is no live oracle for PoE2, so validation is value-scan / manual.

## Credits

Memory-layout research and the AOB approach draw heavily on the open-source **GameHelper2** project
(its `GameOffsets` were the starting reference for PoE2's struct shapes). GameHelper2 is not
redistributed here; only independently re-validated offset values are recorded in this repo.

## License

MIT — see [LICENSE](LICENSE).
