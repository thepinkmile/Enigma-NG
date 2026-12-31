# Security Review — HardwareApi REST Surface

| Field | Value |
| ----- | ----- |
| **Status** | Complete — read-only review, no code changes made |
| **Project** | Enigma-NG (`thepinkmile/Enigma-NG`), branch `feature/ai-app-gen` |
| **Reviewer** | Quinn (Security Officer) |
| **Date** | 2026-12-30 |
| **Scope** | `src\Software\GUI_App\EnigmaNG.HardwareApi`, `EnigmaNG.HardwareContracts`, `EnigmaNG.Models` (deserialization surface only), and the GUI client side (`EnigmaNG.App\Slices\Hardware`, `EnigmaNG.App\Slices\Settings`, `EnigmaNG.Desktop`) |
| **Out of scope** | APP-CodeBreakers, VHDL_ROT, real Pi backend (does not exist yet), GUI App-wide audit |

## Scope summary

The HardwareApi is the stand-in REST service the museum-install GUI talks to
(`EnigmaNG.HardwareApi\Program.cs`). Endpoints:

- `GET /health`, `GET /api/hardware/status`, `GET /api/telemetry`, `GET /api/system`,
  `GET /api/encoder`, `GET /api/events` — read-only telemetry/status.
- `GET /api/configuration`, `PUT /api/configuration`,
  `POST /api/configuration/apply?profile=` — stored machine configuration
  (`MachineDefinition`) in/out; `apply` also switches the simulated hardware profile.
- `GET /api/hardware/identify`, `GET /api/hardware/health` — inventory + faults.
- `GET /api/programming/status`, `POST /api/programming/start` — JTAG stubs.

Simulated profiles (`EnigmaNG.HardwareContracts\ComponentContracts.cs`,
`HardwareSimulationProfiles`): `fully-compatible`, `missing-plugboard-board`,
`missing-rotor-stack`, `incompatible-reflector`, `incompatible-rotor-stack`.

## Findings

### F-01 — High — No authentication or authorization on any endpoint, including state-mutating ones

- **Where:** `EnigmaNG.HardwareApi\Program.cs:22-113` (no auth middleware anywhere);
  mutating endpoints: `PUT /api/configuration` (line 45),
  `POST /api/configuration/apply` (line 70), `POST /api/programming/start` (line 97).
- **Analysis:** The default bind is loopback-only
  (`Program.cs:16` — `builder.Configuration["EnigmaNg:Url"] ?? "http://127.0.0.1:5219"`),
  which is the right default for the current dev/test posture. However there is **zero
  authn/authz** on any route. The bind address is operator-overridable via the
  `EnigmaNg:Url` config key (env var `EnigmaNg__Url`), and nothing prevents an operator
  from setting it to `http://0.0.0.0:5219` (or a LAN address) for a "remote dashboard"
  demo. In that configuration, **anyone on the network can read telemetry, overwrite the
  active machine configuration, switch hardware simulation profiles, and (in the future
  real backend) request JTAG programming** with no credentials. `POST /api/programming/start`
  is a stub today but the `IHardwareService.StartProgramming` contract explicitly plans to
  "drive the JTAG chain" (`Services\IHardwareService.cs:76`) — an unauthenticated
  firmware-flashing endpoint on a LAN would be Critical once real.
- **Remediation:**
  1. Keep loopback as the enforced default; if non-loopback binding is required for a
     deployment, gate it behind authentication (at minimum a shared bearer token via
     `AddAuthentication`/API-key middleware on `/api/*`, TLS via a reverse proxy).
  2. Fail fast or log loudly at startup when `EnigmaNg:Url` is not loopback and no auth is
     configured.
  3. Before the real backend ships, make authentication a hard requirement of
     `POST /api/programming/start` and record it in the board/design docs as a security
     requirement (candidate `SEC-*` ID) so it is testable.

### F-02 — Medium — Unbounded request bodies on both config-write endpoints (DoS / memory exhaustion)

- **Where:** `EnigmaNG.HardwareApi\Program.cs:51` and `:78` —
  `await reader.ReadToEndAsync(CancellationToken.None)`.
- **Analysis:** Neither endpoint caps the request body size; there is no
  `KestrelServerOptions.Limits.MaxRequestBodySize`, no `Content-Length` check, and no
  Content-Type check. A client can POST an arbitrarily large body (hundreds of MB) and
  the API buffers all of it into a `string` before JSON parsing even starts.
  `CancellationToken.None` plus the `Task.Run(...)` wrapping also means slow-body clients
  occupy thread-pool threads indefinitely (Kestrel's default `MinRequestBodyDataRate`
  mitigates but does not eliminate this). On a museum kiosk this is a trivial
  self-inflicted outage vector, and a real hazard if F-01's remote binding ever happens.
- **Remediation:** Set `builder.WebHost.ConfigureKestrel(o =>
  o.Limits.MaxRequestBodySize = 1_048_576)` (a MachineDefinition document is small;
  1 MiB is generous), require `Content-Type: application/json`, and pass the request's
  `HttpContext.RequestAborted` instead of `CancellationToken.None` to `ReadToEndAsync`.

### F-03 — Medium — GUI trusts any configured API endpoint without identity checks

- **Where:** `EnigmaNG.App\App.axaml.cs:67-69` (`ENIGMANG_HARDWARE_API_URL` env var seeds
  `HardwareConnectionSettings.BaseUrl`); `EnigmaNG.App\Slices\Settings\SettingsViewModel.cs:20-27`
  and `SettingsView.axaml:32` (operator-editable base URL, no validation);
  `EnigmaNG.App\Slices\Hardware\HardwareApiClient.cs:26` (`U(path)` concatenates whatever
  `BaseUrl` is).
- **Analysis:** The GUI happily accepts **any** base URL — non-loopback, plain HTTP, or a
  hostile host — and then (a) sends the full machine configuration to it via
  `PUT/POST /api/configuration*` (`HardwareApiClient.cs:77-93`) and (b) renders whatever
  the endpoint returns for hardware status, telemetry, identity, and health
  (`DashboardViewModel.cs` poll cycle). There is no server-identity pinning, no TLS
  requirement, and no warning when the URL leaves loopback. On the museum install, a
  misconfigured or malicious `ENIGMANG_HARDWARE_API_URL` (or a Settings-page typo) silently
  redirects configuration data to an arbitrary host and feeds false "hardware health"
  data to the dashboard. This is a trust-boundary gap rather than a vulnerability in the
  API itself, but it is the GUI-side counterpart of F-01.
- **Remediation:** (1) Validate the base URL at Settings-save time and seed time; warn or
  refuse non-HTTPS URLs that are not loopback. (2) Show the active endpoint (and a
  "not the local machine" indicator) on the dashboard. (3) When the real Pi backend
  supports it, add a device-identity attestation field to `GET /health` that the GUI
  checks.

### F-04 — Low — Exception messages echoed to clients (minor information disclosure)

- **Where:** `EnigmaNG.HardwareApi\Program.cs:59` and `:86` —
  `Results.BadRequest(new { error = "Invalid machine configuration.", detail = e.Message })`;
  `:90` — profile `ArgumentException` message.
- **Analysis:** `JsonException.Message` includes internal type names and JSON paths (e.g.
  "The JSON value could not be converted to
  `ThePinkMile.Enigmatic.Models.MachineStageDefinition`. Path: $.stages[0].ringSetting"),
  leaking the server's model/schema shape to unauthenticated callers. The profile error
  enumerates the full valid profile list — harmless for a test stand-in, but the same
  pattern on the real backend would enumerate internal states. No secrets are exposed
  (verified: no connection strings, keys, or paths in the payloads), so impact is limited.
- **Remediation:** Return a stable `detail` (or drop `detail` entirely) in production and
  log the exception server-side instead. Keep the verbose form only under
  `ASPNETCORE_ENVIRONMENT=Development` if it is needed for tests.

### F-05 — Low — Configuration validation is schema-shape only; semantic limits absent

- **Where:** `EnigmaNG.Models\MachineDefinition.cs` (whole file); stored by
  `EnigmaNG.HardwareApi\Services\SimulatedHardwareService.cs:162-185`.
- **Analysis:** `MachineDefinition` accepts: empty `Id`/`Name`, arbitrarily long
  `Description`/`Label` strings, an unbounded `Stages` list, arbitrary `RingSetting` /
  `Position` / `TurnoverOverride` ints, and `PlugboardPairs` as unbounded `List<int[]>`
  with no range check (pairs like `999` are accepted even though the keyboard has 26
  positions). The API stores whatever deserializes; hardware compatibility is only
  *reported after the fact* by `GET /api/hardware/health` fault evaluation
  (`SimulatedHardwareService.cs:263+`), never rejected at apply time. An operator can
  therefore "apply" a configuration the machine provably cannot run, and the GUI will only
  surface the fault on the next poll. Note the stored doc is canonically re-serialized
  (`SimulatedHardwareService.cs:171,184`), which correctly prevents stored
  payload-shape surprises — that part is good.
- **Remediation:** Add semantic validation before storing (plugboard positions within
  0..25 and paired-once; ring/position within rotor range; stage-count caps; string
  length caps). At minimum, have `POST /api/configuration/apply` run
  `EvaluateFaults` and return the faults in the response (or a 409) so the GUI can block
  applying an inapplicable config in one round trip.

### F-06 — Low — `POST /api/programming/start` target is unvalidated (future-facing)

- **Where:** `EnigmaNG.HardwareApi\Program.cs:97-108`;
  `EnigmaNG.HardwareApi\Services\SimulatedHardwareService.cs:323-329`
  (`StartProgramming` only checks null/whitespace).
- **Analysis:** `Target` is a free-form string; the stand-in discards it, but the
  interface doc states the real implementation "will drive the JTAG chain." When that
  lands, an unvalidated target that maps to board/flash operations must not become an
  injection or misdirected-flash vector. Flagging now so the real backend inherits a
  constraint.
- **Remediation:** Define an allow-list of programming targets (e.g.
  `controller-board`, `rotor-mini-stack`, CPLD ids from `HardwareSimulationProfiles`
  companion constants) and validate `Target` against it server-side in the real
  implementation; require auth per F-01.

### F-07 — Info — Profile parameter handling is safe (no injection found)

- **Where:** `EnigmaNG.HardwareApi\Services\SimulatedHardwareService.cs:238-244`
  (`ValidateProfile`), `:174-189` (`ApplyConfiguration`);
  `EnigmaNG.App\Slices\Hardware\HardwareApiClient.cs:86-93` (client escapes with
  `Uri.EscapeDataString`).
- **Analysis:** The `?profile=` value is matched by **exact ordinal membership** in the
  fixed `HardwareSimulationProfiles.All` allow-list before it is stored, and it is only
  ever used in string-equality switches to pick pre-built inventory variants
  (`BuildInventory`, `SimulatedHardwareService.cs:250+`). There is no filesystem path,
  store key, SQL, or reflection derived from it — so there is no path/store injection
  surface. Note: the store is in-memory only today; **if the real backend persists the
  profile or config to disk, re-review path handling at that time.** Also note the
  allow-list check is case-sensitive while some fault comparisons elsewhere use
  `OrdinalIgnoreCase` — inconsistent but not a vulnerability.

### F-08 — Info — Deserialization posture is sound

- **Where:** `EnigmaNG.HardwareApi\Program.cs:1-114`;
  `EnigmaNG.HardwareApi\Services\SimulatedHardwareService.cs:155-159`
  (`DefinitionOptions`); `EnigmaNG.Models\MachineDefinition.cs`.
- **Analysis:** Only `System.Text.Json` with a closed, non-polymorphic object graph
  (`MachineDefinition` and friends; no `JsonPolymorphic`/`TypeNameHandling`/`TypeDiscriminator`
  anywhere in the solution — verified by search). No `BinaryFormatter`,
  `NetDataContractSerializer`, `LosFormatter`, or `Newtonsoft.Json` in any of the three
  projects. `System.Text.Json`'s default `MaxDepth` of 64 bounds nesting attacks. No
  unsafe deserialization patterns found.

### F-09 — Info — No secrets in code or config; dependencies are minimal

- **Analysis:** Searched `EnigmaNG.HardwareApi`, `EnigmaNG.HardwareContracts`,
  `EnigmaNG.Models`, `EnigmaNG.App`, `EnigmaNG.Desktop` for key/secret/password/token/
  bearer patterns: **no hits** other than unrelated `CancellationToken` false positives
  and historical narrative text. `EnigmaNG.HardwareApi.csproj` has **no NuGet package
  dependencies** (only project references to Models and HardwareContracts), so the usual
  supply-chain exposure is minimal. The only embedded data is
  `EnigmaNG.Models\Data\base64-rotor-slice.json` (rotor wiring data, non-sensitive).
  `launchSettings.json` binds dev-only localhost ports; it is a Development-only file.
  Target framework is `net11.0` with `LangVersion=preview` — ensure the museum runtime is
  pinned to the exact SDK/runtime version used to validate.

### F-10 — Info — No rate limiting or request logging on the API

- **Where:** `EnigmaNG.HardwareApi\Program.cs` (entire file).
- **Analysis:** Acceptable while loopback-only; becomes relevant together with F-01 if the
  API is ever exposed. No security headers/CORS configuration exist, which is fine — the
  absence of CORS grants means browsers cannot cross-origin read responses, and no
  permissive policy has been added.
- **Remediation:** Only if F-01's remote exposure is ever enabled: add rate limiting
  (`AddRateLimiter`) and request logging/audit for the mutating endpoints.

## Positives worth keeping

- Loopback-only default bind (`Program.cs:16`).
- `ApplyConfiguration` validates the definition **before** mutating profile or stored
  config, and both mutations happen under a single lock — rejected payloads leave state
  untouched, and there is no torn state between profile and config
  (`SimulatedHardwareService.cs:174-189`). This is correct atomic behavior.
- Stored configuration is canonically re-serialized, so GET output is stable regardless
  of client spelling (`SimulatedHardwareService.cs:171,184`).
- The client escapes the profile query value and uses a 2 s HTTP timeout
  (`App.axaml.cs:73`), avoiding hung dashboard polls.
- Profile allow-listing before state mutation (F-07).

## Deployment hardening checklist — museum install

1. **Bind loopback only.** Do not set `EnigmaNg__Url` to a non-loopback address. If a
   remote dashboard is genuinely required, terminate TLS at a reverse proxy and add a
   bearer-token check in front of `/api/*` (see F-01); never expose the API raw.
2. **Run as a dedicated non-admin service account/user** with no write access outside its
   own data directory; the API currently persists nothing, so keep it that way until
   storage is designed (and security-reviewed) — see F-07's persistence caveat.
3. **Set a request body cap** (`MaxRequestBodySize` ≤ 1 MiB) and Content-Type enforcement
   before any network exposure (F-02).
4. **Pin the runtime.** Install the exact .NET 11 SDK/runtime build the museum image was
   validated against; `LangVersion=preview` means rebuilds can differ — snapshot the
   published output rather than rebuilding on the kiosk.
5. **Lock down `ENIGMANG_HARDWARE_API_URL`.** On the kiosk, set it (or the Settings value)
   to `http://127.0.0.1:5219` and document that changing it redirects configuration to
   another host (F-03).
6. **Host firewall rule:** deny inbound to port 5219 from anything but the kiosk itself
   (belt-and-braces over the loopback bind).
7. **Keep the stand-in out of production thinking.** The real Pi backend must add auth
   (F-01), target allow-listing for JTAG (F-06), and re-review persisted profile/config
   handling (F-07) before it replaces this service.
8. **Log and monitor:** if the API is ever exposed, enable request logging and alert on
   4xx spikes against `/api/configuration*` and `/api/programming/*` (F-10).

## Severity roll-up

| Severity | Count | IDs |
| ------- | ----- | --- |
| Critical | 0 | — |
| High | 1 | F-01 |
| Medium | 2 | F-02, F-03 |
| Low | 3 | F-04, F-05, F-06 |
| Info | 4 | F-07, F-08, F-09, F-10 |

No Critical findings. The current threat model (stand-in API on the kiosk's loopback
interface, no secrets, no persistence) is defensible **as-is**; the High item is a
deployment-configuration risk plus a forward-looking gap that must close before the real
backend or any non-loopback binding.
