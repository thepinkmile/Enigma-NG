# Location Research Report — Enigma-NG Geo/Map Slice

- **Researcher:** Sam (geography/platform specialist)
- **Date:** 2027-01-01
- **Requested by:** izzyo (owner directive 2027-01-01 11:23, S-Q1 answer)
- **Scope:** Every distinct location referenced by `src/Data/` content (profiles, timeline, configurations, topics, index), plus the `MachineLocation` schema and seed pipeline.
- **Method:** Corpus inventory via grep of all `| Where |` metadata rows and coordinate patterns; coordinate verification via OpenStreetMap Nominatim (WGS84 decimal degrees, one query per place, 1 s spacing) and uboat.net for U-boat loss positions.
- **Directive compliance:** Read-only on the repo. No MPNs touched. No git operations. This report file is the only file written.

---

## 1. Schema and pipeline findings (read first)

### 1.1 `MachineLocation` entity
`src/Software/GUI_App/EnigmaNG.ContentApi/Entities/MachineLocation.cs`:
`Id` (slug), `Name`, `Latitude` (double), `Longitude` (double), `Description`, `SourceFile`, `ContentVersion`, `UpdatedUtc`. Plain WGS84 decimal degrees; no sign convention encoded — the seed loader is responsible for sign conversion.

### 1.2 Seed pipeline (`DataDirectorySeedLoader.cs`)
- `UpsertLocationsFromCorpusAsync` (lines 604–679) scans **only `profiles/` and `timeline/`** `.md` files, parses the `Where` metadata field, extracts the **first** GPS pair via `ParseGps`, and creates one `MachineLocation` row per document.
- `ParseGps` (lines 779–812) regex: `(\d+(?:\.\d+)?)\s*°?\s*([NS]),\s*(\d+(?:\.\d+)?)\s*°?\s*([EW])` — accepts **unsigned magnitudes with hemisphere letters**, then negates for `S`/`W`. Range-checks reject negative parsed values before sign application (correct, since parsed values are always positive at that point).
- **The corpus convention (`51.9981°N, 0.7411°W`) is standard and correct**, and the parser handles it correctly. Per the owner ruling, no content-side "negative longitude" conversion is needed for the hemisphere-letter format; the original raw values ARE the correct values.

### 1.3 ⚠️ Convention/format problems detected (parser-side and content-side)

**P1 — "Minus-sign + hemisphere letter" rows silently fail to parse (10 pairs, 8 files).**
Some content rows write e.g. `(38.89°N, -77.03°W)` — a negative sign *and* a `W` letter (double-sign convention). The regex requires digits immediately after the comma+space, so these pairs never match; `ParseGps` returns `(null, null)` and the document contributes **no location and no pin**. Affected pairs:

| File | Broken pair(s) |
| --- | --- |
| `profiles/frank-rowlett.md` | `38.89°N, -77.03°W` (Washington DC) |
| `profiles/genevieve-grotjan.md` | `38.895°N, -77.026°W` (Washington DC) |
| `profiles/tommy-flowers.md` | `53.576°N, -2.140°W` (Royton) **and** `51.555°N, -0.2375°W` (Dollis Hill) — *no location at all for this profile* |
| `profiles/william-tutte.md` | `54.978°N, -1.618°W` (Newcastle) — *no location at all* |
| `timeline/hebern-rotor-1921.md` | `37.8044°N, -122.2712°W` (Oakland) — *no location at all* |
| `timeline/midway-jn25-1942.md` | `28.2°N, -178.5°W` (Midway) **and** `38.9°N, -77.0°W` (DC) — *no location at all* |
| `timeline/purple-cipher-1940.md` | `38.9°N, -77.0°W` (DC) **and** `21.35°N, -157.95°W` (Pearl Harbor) — *no location at all* |
| `timeline/colossus-tunny-1943.md` | `51.555°N, -0.2375°W` (Dollis Hill — second pair; Bletchley first pair still seeds) |

Per the owner ruling: this is a **parser-side fix** (allow an optional leading `-` in the regex and skip sign-negation when a sign is already present, or reject double-sign input explicitly); the magnitudes in these rows are otherwise correct. Originals recorded here as raw values above.

**P2 — Deduplication does not deduplicate; DEC-111 intent fails.**
`ExtractPlaceName` (lines 682–693) strips GPS pairs and parentheticals but keeps the *entire remaining* Where text as the place name, then slugifies it. Consequences:
- A multi-place Where (e.g. `alan-turing.md`: born Maida Vale / worked Bletchley / died Wilmslow) produces **one** location row named after the whole concatenation (`born-maida-vale-london-uk-primary-work-bletchley-park-...`) carrying the **first** pair's coordinates (Maida Vale). Bletchley and Wilmslow get no rows from that document.
- Single-place documents produce place-specific slugs that still differ per document: `bletchley-park-1939.md` → `bletchley-park-bletchley-buckinghamshire-england`; `luftwaffe-red-break-1940.md` → `hut-6-bletchley-park-buckinghamshire-england`; etc.
- Net effect: **~80+ MachineLocation rows, many duplicates of the same real-world place, with several misspelled/concatenated names**. The owner policy (content entities *reference* location entities; one pin per place) requires a canonical place-name resolution step (e.g. an explicit location registry keyed by slug, with documents referencing it), not free-text extraction.

**P3 — Same place, multiple coordinate variants in content.** Examples: Bletchley Park ×3 variants (51.9981/−0.7411, 52.0015/−0.7404, 51.9975/−0.7406 — all within ~400 m, OSM truth 51.99749/−0.74106); Berlin-Tempelhof ×2 (52.4538/13.4067 in `willi-korn.md` vs 52.4700/13.3900 in four configuration docs); Cheltenham ×2; Broadway Buildings ×2; Arlington Hall ×2 (Δ≈600 m); U-559 site ×2 (Δ≈100 km — see table).

**P4 — Configurations and topics are not seeded at all.** `configurations/*.md` (Berlin, Berlin-Tempelhof, Bern, Madrid, Lisbon, Tokyo, Stockholm, Uster, Arlington Hall, Air Ministry London) and two `topics/*.md` (`bletchley-park-and-gccs`, `polish-cipher-bureau`) carry `Where` fields with coordinates, but `UpsertLocationsFromCorpusAsync` scans only `profiles/` and `timeline/`. Those locations therefore never become pins — a policy gap vs the owner's "every entity with a location reference gets a map pin" rule.

**P5 — Profile/Timeline entities keep only the first pair.** `DataDirectorySeedLoader.cs:462-477, 504-519` — a profile's `Latitude/Longitude` is its first Where pair only (Turing's profile point is Maida Vale, not Bletchley where he worked and died).

**P6 — Hardcoded fallback map data uses a different (correct) convention.** `EnigmaNG.App/Slices/Map/MapViewModel.cs:213-219` hardcodes signed decimal longitudes (Washington 38.89/−77.03, Midway 28.20/**−177.38**, Tokyo 35.68/139.69). Note the hardcoded Midway (−177.38, correct, pinned by `MapGoldenGeographyTests.cs`) disagrees with the content corpus value (−178.5, see §3). Two sources of truth for the same pins — should converge on the location registry.

**P7 — One factual coordinate error inside a topic.** `topics/polish-cipher-bureau.md:7` gives Pyry as `(50.0614°N, 19.8824°E)` — that point is ~240 km south-west of Warsaw, near Kraków. The correct Pyry/Kabaty point (as in `timeline/pyry-conference-1939.md`) is ≈52.12°N, 21.05°E.

> Note (observation only, no action): the seed-loader comment cites "DEC-111" while `.copilot/directives/tertiary.md` says the next entry is DEC-110 — one of the two is stale.

---

## 2. Verified location table

Coordinate source key: **N** = OSM Nominatim (`https://nominatim.openstreetmap.org/search?q=<name>&format=json`), queried 2027-01-01; **U** = uboat.net boat page (loss-position map marker); **W** = Wikipedia (general knowledge cross-check).
Status: ✅ verified (content matches geocoder within ~2 km or same settlement) · 🟡 approximate/area match · ❌ content value wrong (corrected value given) · ❓ could not verify (do not seed a guessed value).

### 2.1 British Isles

| Location | Lat | Lon | Src | Referenced-by entities | Notes |
| --- | --- | --- | --- | --- | --- |
| Bletchley Park, Buckinghamshire | 51.9975 | −0.7411 | N (OSM way 235892598: 51.99749/−0.74106) | profiles: alan-turing, alastair-denniston, dilly-knox, edward-travis, gordon-welchman, harry-hinsley, hugh-alexander, mavis-lever-batey, oliver-strachey, stuart-milner-barry, tommy-flowers, william-tutte; timeline: abwehr-enigma-broken-1941, banburismus-1941, bletchley-park-1939, bombe-operational-1940, colossus-tunny-1943, geese-letter-1941, kursk-cairncross-1943, luftwaffe-red-break-1940, m4-blackout-1942; topics: bletchley-park-and-gccs | ✅ Content has 3 variants (51.9981/−0.7411; 52.0015/−0.7404; 51.9975/−0.7406), all ≈true within 400 m. Canonicalise to one row. |
| Maida Vale, London | 51.5299 | −0.1857 | N | profiles/alan-turing (birth) | ✅ (content 51.5230/−0.1919, ~0.9 km — within district) |
| Wilmslow, Cheshire | 53.3261 | −2.2328 | N | profiles/alan-turing (death); timeline/turing-prosecution-1952 | ✅ (content 53.3270/−2.2300 and 53.3300/−2.2300) |
| Greenock, Scotland | 55.9473 | −4.7565 | N | profiles/alastair-denniston | ✅ (content 55.9440/−4.7570) |
| Broadway Buildings, Broadway, Westminster (GC&CS HQ) | ~51.4975 | ~−0.1340 | W (area) | profiles/alastair-denniston, profiles/stuart-milner-barry (Treasury nearby), timeline/spanish-enigma-break-1937; topics/bletchley-park-and-gccs (name only) | 🟡 Building not resolvable in Nominatim (historic block, Westminster Broadway area). Content values 51.4975/−0.1333 and 51.4985/−0.1344 both sit in Broadway, Westminster. Two variants — canonicalise. Specific address ❓. |
| London (general) | 51.5074 | −0.1278 | N | profiles/charles-babbage, charles-wheatstone, oliver-strachey; timeline/playfair-cipher-1854, ultra-declassification-1974 (name only); configurations/combined-cipher-machine, typex (Air Ministry 51.5014/−0.1264 🟡) | ✅ (content 51.5074/−0.1278 exact) |
| Cambridge | 52.1976 | 0.1392 | N | profiles/charles-babbage | ✅ |
| King's College, Cambridge | 52.2041 | 0.1148 | N | profiles/alan-turing (Key Locations table) | ✅ (content 52.2044/0.1163) |
| St John's College, Cambridge | 52.2088 | 0.1135 | N | profiles/harry-hinsley | ✅ (content 52.2097/0.1172) |
| Gloucester, England | 51.8654 | −2.2458 | N | profiles/charles-wheatstone | ✅ (content 51.8642/−2.2382) |
| Oxford, England | 51.7520 | −1.2578 | N | profiles/dilly-knox | ✅ (content exact) |
| Jedburgh, Scotland | 55.4776 | −2.5554 | N | profiles/fasson-and-grazier | ✅ (content 55.4775/−2.5537) |
| Tamworth, England | 52.6346 | −1.6948 | N | profiles/fasson-and-grazier | ✅ (content 52.6343/−1.6960) |
| Fishponds, Bristol | 51.4816 | −2.5289 | N | profiles/gordon-welchman | ✅ (content 51.4779/−2.5232, ~400 m) |
| Letchworth Garden City | 51.9795 | −0.2295 | N | profiles/harold-keen | ✅ (content 51.978/−0.230) |
| Walsall, England | 52.5848 | −1.9823 | N | profiles/harry-hinsley | ✅ (content 52.5860/−1.9820) |
| Cheltenham | 51.8996 | −2.0712 | N | profiles/edward-travis, hugh-alexander; timeline/gccs-becomes-gchq-1946 | ✅ Content has 2 variants (51.9008/−2.0927; 51.8994/−2.0783), both ≈true. Canonicalise. |
| Royton, Greater Manchester | 53.5652 | −2.1236 | N | profiles/tommy-flowers | 🟡 content 53.576/−2.140 is ~1.4 km NE of Nominatim Royton point — same town area; **format broken (P1)**. |
| Dollis Hill, London (Post Office Research Station) | 51.5519 | −0.2390 | N | profiles/tommy-flowers; timeline/colossus-tunny-1943 | ✅ (content 51.555/−0.2375); **format broken (P1)**. |
| Knutsford, Cheshire (Crown Court) | 53.3033 | −2.3706 | N | timeline/turing-prosecution-1952 | ✅ (content 53.3034/2.3671 — note content writes lon without sign but with W implied? content: `2.3671°W` ✅) |
| Blenheim Palace | 51.8419 | −1.3626 | N | profiles/winston-churchill | ✅ (content 51.8414/−1.3617) |
| 10 Downing Street | 51.5035 | −0.1277 | N | profiles/winston-churchill; timeline/geese-letter-1941, turing-apology-2009 | ✅ (content 51.5034/−0.1276 exact) |
| Dulwich, London | 51.4419 | −0.0843 | N | profiles/mavis-lever-batey | ✅ (content 51.4452/−0.0786) |
| Hendon, London | 51.5897 | −0.2216 | N | profiles/stuart-milner-barry | ✅ (content 51.5917/−0.2271) |
| Newcastle upon Tyne | 54.9738 | −1.6132 | N | profiles/william-tutte | ✅ (content 54.978/−1.618); **format broken (P1)** |
| Kidbrooke, Greenwich (RNF/NFMS Typex development) | 51.4674 | 0.0286 | N | timeline/typex-enters-service-1937 | ✅ (content 51.4662/0.0227) |
| Whitehall (Air Ministry receipt) | 51.5037 | −0.1262 | N | timeline/typex-enters-service-1937 | ✅ (content 51.5038/−0.1276) |
| Bank of England | 51.5142 | −0.0889 | N | timeline/turing-banknote-2021 | ✅ (content 51.5142/−0.0886) |
| Palace of Westminster ("Westminster") | 51.4995 | −0.1248 | W/N | timeline/turing-law-2017 | ✅ (content 51.4994/−0.1248 matches Palace of Westminster; Nominatim "Westminster Abbey" 51.4994/−0.1274 is 200 m west — disambiguate the name) |
| Buckingham Palace | 51.5008 | −0.1430 | N | timeline/turing-pardon-2013 | ✅ (content 51.5014/−0.1419; row also names Ministry of Justice — different building, disambiguate) |
| Eastcote, London (ex-RAF, GCHQ) | 51.5767 | −0.3965 | N | timeline/gccs-becomes-gchq-1946; topics/bletchley-park-and-gccs | 🟡 content 51.5822/−0.4058 ≈0.9 km from Nominatim Eastcote point — same district. |

### 2.2 Continental Europe

| Location | Lat | Lon | Src | Referenced-by entities | Notes |
| --- | --- | --- | --- | --- | --- |
| Berlin | 52.5174 | 13.3951 | N | profiles/arthur-scherbius, hans-thilo-schmidt; timeline/chimaag-founding-1923, enigma-Wehrmacht-1932, kasiski-test-1863, scherbius-patent-1918, operation-mincemeat-1943 (OKW); configurations: enigma-a-and-b, enigma-c-naval, enigma-d-commercial, enigma-g-abwehr, enigma-i-Wehrmacht, enigma-k-swiss, enigma-kd, enigma-t-tirpitz, enigma-z-numbers, enigma-zählwerk-a28, enigma-printing-series | ✅ (content 52.5200/13.4050) |
| Berlin-Tempelhof (ChiMaAG factory) | 52.4633 | 13.3864 | N | profiles/willi-korn; configurations/enigma-k-commercial, enigma-k-railway, enigma-m3-naval, enigma-m4-naval | 🟡 Content has **two conflicting variants**: 52.4538/13.4067 (korn) vs 52.4700/13.3900 (configs). Both within Tempelhof district; canonicalise to one. |
| Frankfurt am Main | 50.1106 | 8.6821 | N | profiles/arthur-scherbius | ✅ (content exact) |
| Paris | 48.8589 | 2.3200 | N | profiles/blaise-de-vigenere, gustave-bertrand, hans-thilo-schmidt; timeline/vigenere-cipher-1553 | ✅ (content 48.8566/2.3522 — central Paris, ~2 km from centroid; fine) |
| Saint-Pourçain-sur-Sioule | 46.3074 | 3.2899 | N | profiles/blaise-de-vigenere | ✅ (content exact) |
| Rome | 41.8933 | 12.4829 | N | profiles/julius-caesar, leon-battista-alberti; timeline/caesar-cipher-50bc | ✅ (content 41.9028/12.4964) |
| Vatican | 41.9035 | 12.4528 | N | profiles/leon-battista-alberti; timeline/alberti-cipher-1467 | ✅ (content 41.9022/12.4533) |
| Brescia | **45.7796** | **10.4259** | N | profiles/giovan-battista-bellaso; timeline/vigenere-cipher-1553 | ❌ **Content wrong**: 45.5416/10.2118 is ~27 km SSW of Brescia (near Crema). Use Nominatim value; record original raw `45.5416°N, 10.2118°E`. |
| Genoa | 44.4073 | 8.9339 | N | profiles/leon-battista-alberti | ✅ (content 44.4056/8.9463) |
| Lens, France | 50.4292 | 2.8320 | N | profiles/gustave-bertrand | ✅ (content 50.4311/2.8314) |
| Uzès (Cadix net site), France | 44.0121 | 4.4197 | N | profiles/gustave-bertrand | ✅ (content 44.0100/4.4200) |
| Delft **and** The Hague (single point given) | 52.0800 / 4.3113 (The Hague); 52.0114 / 4.3584 (Delft) | N | profiles/hugo-koch | ❌ **Ambiguous**: content gives one point `52.0705/4.3007` labelled "Delft and The Hague" — that point is The Hague, not Delft. Split into two locations or rename. |
| Brussels | 50.8467 | 4.3525 | N | profiles/hans-thilo-schmidt | ✅ (content 50.8503/4.3517) |
| Bern | 46.9485 | 7.4522 | N | configurations/enigma-k-swiss, enigma-t-tirpitz | ✅ (content 46.9480/7.4474) |
| Uster (Zellweger AG, NEMA) | 47.3512 | 8.7179 | N | configurations/nema | ✅ (content 47.3484/8.7198) |
| Würzburg | 49.7780 | 9.9435 | N | profiles/johannes-trithemius; timeline/trithemius-polygraphia-1508 | ✅ (content 49.7950/9.9300) |
| Trittenheim (Mosel) | 49.8220 | 6.9000 | N | profiles/johannes-trithemius | ✅ (content 49.8290/6.9097) |
| Sponheim Abbey | ❓ | ❓ | — | profiles/johannes-trithemius | ❓ Content gives 49.8833/7.5500 (Bingen/Rhine area). Nominatim does not resolve "Sponheim Abbey"/"Schloss Sponheim"; the Rhine-slope Sponheim ruins are in this general area but the abbey's exact site could not be verified. **Do not seed without owner decision.** |
| Oppenheim | 49.8528 | 8.3549 | N | timeline/trithemius-polygraphia-1508 (published) | (no coords in content; Nominatim value available if registry adds it) |
| Madrid | 40.4168 | −3.7035 | N | configurations/enigma-kd | ✅ (content exact) |
| Lisbon | 38.7078 | −9.1366 | N | configurations/enigma-kd | ✅ (content 38.7169/−9.1399, ~1 km) |
| Jerusalem | 31.7788 | 35.2258 | N | timeline/ancient-ciphers-700bc | ✅ (content 31.7683/35.2137 — Old City vs modern centroid; fine) |
| Sparta, Greece | 37.0811 | 22.4248 | N | timeline/ancient-ciphers-700bc | ✅ (content 37.0755/22.4300; ancient site ~6 km SE of modern Sparta — acceptable modern-city proxy) |
| Pyry / Kabaty Woods (near Warsaw) | 52.1321 | 21.0651 | N | timeline/pyry-conference-1939; topics/polish-cipher-bureau | ✅ content 52.1175/21.0528 (~1.6 km). ❌ `topics/polish-cipher-bureau.md` value **50.0614/19.8824 is wrong** (~240 km off, near Kraków) — see P7. |
| Normandy beaches | 49.3373 | −0.6228 (Arromanches commune) | N | timeline/dday-1944 | ✅ content 49.3417/−0.5712 lies within the landing-beach zone (Arromanches town centre ≈49.3414/−0.5686) — fine as beach marker. |
| Pas-de-Calais | 50.5144 | 2.2580 (dept centroid) | N | timeline/dday-1944 | 🟡 content 50.8/1.8 sits mid-department between Calais and Saint-Omer — acceptable area proxy; rename "Pas-de-Calais (department)" or pin Calais (50.95/1.86) if a city pin is intended. |
| Off Huelva, Spain (Mincemeat) | 37.2576 | −6.9485 | N | timeline/operation-mincemeat-1943 | ✅ (content 37.2614/−6.9447) |
| Kursk / Kursk salient | 51.7309 | 36.1923 | N | timeline/kursk-cairncross-1943 | ✅ (content ≈51.7/36.2) |
| Cape Matapan | 36.3855 | 22.4831 | N | timeline/matapan-1941 | ✅ (content 36.3933/22.4883) |
| Tokyo | 35.6769 | 139.7639 | N | configurations/enigma-t-tirpitz | ✅ (content 35.6762/139.6503 — ward vs central; fine) |
| Stockholm | 59.3251 | 18.0711 | N | configurations/enigma-t-tirpitz | ✅ (content exact) |

### 2.3 Middle East, Africa, Eurasia borderlands

| Location | Lat | Lon | Src | Referenced-by entities | Notes |
| --- | --- | --- | --- | --- | --- |
| Kufa, Iraq | 32.0344 | 44.4031 | N | profiles/al-kindi | ✅ (content 32.0327/44.4029) |
| Baghdad / House of Wisdom | 33.3062 | 44.3872 | N | profiles/al-kindi; timeline/al-kindi-frequency-analysis-850; topics/al-kindi-birth-of-cryptanalysis | ✅ (content 33.3152/44.3661 — House-of-Wisdom site is hypothetical; city point fine) |
| Bydgoszcz | 53.1220 | 18.0003 | N | profiles/marian-rejewski | ✅ (content 53.1235/18.0084) |
| Warsaw | 52.2334 | 21.0711 | N | profiles/henryk-zygalski, jerzy-rozycki, marian-rejewski; timeline/polish-enigma-break-1932; topics/polish-cipher-bureau | ✅ (content 52.2297/21.0122) |
| Saxon Palace site, Warsaw (Cipher Bureau) | ~52.2404 | ~21.0169 | N (Krakowskie Przedmieście area) | timeline/polish-enigma-break-1932 | 🟡 Palace demolished 1944; content 52.2423/21.0124 is ~350 m W of the Nominatim area point — acceptable "site" marker; label as historic site. |
| Poznań | 52.4007 | 16.9197 | N | profiles/henryk-zygalski; topics/polish-cipher-bureau | ✅ (content 52.4064/16.9252) |
| Człuchów (Schlochau, Prussia) | ~53.6617 | ~17.3556 | W | profiles/friedrich-kasiski | ✅ content 53.6566/17.3599 matches the Pomeranian Człuchów. ⚠️ Nominatim's top hit for "Czuchow" was a same-name village in Mazovia (52.28/22.79) — geocoder ambiguity, content value is correct for the Prussian town. |
| Szczecinek (Neustettin) | 53.7023 | 16.7071 | N | profiles/friedrich-kasiski; timeline/babbage-vigenere-break-1854 | ✅ (content 53.7120/16.6980) |
| Brandenburg an der Havel | 52.4108 | 12.5498 | N | profiles/friedrich-kasiski | ✅ (content 52.4124/12.5316) |
| Oleksandrivka (Różycki birthplace) | ❓ | ❓ | — | profiles/jerzy-rozycki | ❓ Content 48.9700/32.2600. Nominatim's "Oleksandrivka, Vinnytsia Oblast" is 49.2011/28.8135 — **mismatch (~250 km)**; several villages share the name and Różycki's birthplace is reported differently across sources. **Unverified — do not seed a guess.** |
| Mediterranean E of Algiers (Rejewski/Różycki loss, Dec 1942) | ❓ | ❓ | — | profiles/jerzy-rozycki | ❓ Content "approx. 38°N, 5°E" — that point is inland Algeria. The aircraft actually went down at sea near the Lesbat Islands off Algiers (~36.8°N, ~3.1°E per general accounts, not independently verified here). Content value wrong/unverifiable — flag, do not seed. |
| U-110 capture site, North Atlantic | 60.3667 | −33.20 | U (uboat.net marker) | timeline/u110-capture-1941 | ✅ content "approx. 60.2°N, 33.0°W (south of Iceland)" ≈ uboat.net within ~20 km. Label note: the point is ESE of Iceland, "south-east of Iceland" is more accurate. |
| U-559 loss site / Fasson & Grazier death, Mediterranean off Port Said | 32.50 | 33.00 | U (uboat.net marker) | timeline/u559-capture-1942, m4-blackout-1942; profiles/fasson-and-grazier | ❌ **Content inconsistency**: `u559-capture-1942.md` and `m4-blackout-1942.md` say 31.6°N/32.5°E; `fasson-and-grazier.md` says ≈32.5°N/32.5°E; uboat.net marker is 32.5/33.0. Recommend 32.5/33.0 (uboat.net) and record both originals. |

### 2.4 North America and Pacific

| Location | Lat | Lon | Src | Referenced-by entities | Notes |
| --- | --- | --- | --- | --- | --- |
| Washington, D.C. | 38.8951 | −77.0364 | N | profiles/frank-rowlett, genevieve-grotjan, william-friedman (later NSA/Friedman at Fort Meade); timeline/midway-jn25-1942 (OP-20-G), purple-cipher-1940, sigaba-enters-service-1941; configurations/combined-cipher-machine (Combined Communications Board 38.8951/77.0364 ✅ exact) | ✅ Magnitudes correct; **4 of 6 occurrences use the broken minus+W format (P1)**. |
| Arlington Hall, Virginia (US Army SIS) | ❓ | ❓ | — | profiles/william-friedman, frank-rowlett (SIS); timeline/sigaba-enters-service-1941; configurations/sigaba | ❓ Geocoder does not resolve the site (former military station, redevelopment). Content has **two variants**: 38.8799/77.1142 (friedman, sigaba config) and 38.8763/77.1075 (sigaba timeline) — Δ≈600 m, both in the right Arlington area. 🟡 Area-verified, site ❓ — owner decision needed before canonicalising. |
| Naval Communications Annex, Nebraska Ave, Washington DC | ❓ | ❓ | — | timeline/sigaba-enters-service-1941 | ❓ Content 38.9383/77.0868 — plausible Adams-Morgan DC area but the historic annex is not geocodable; unverified. |
| Riverbank / "Abbey Potomac" (PURPLE work sites) | ❓ | ❓ | — | timeline/purple-cipher-1940 | ❓ No coords in content; the named sites could not be positively identified. Unverified. |
| Fort Meade, Maryland (NSA) | 39.1032 | −76.7465 | N | profiles/william-friedman | 🟡 content 39.1075/−76.7702 vs CDP centroid — same installation area; fine. |
| Oakland, California (Hebern Cryptographic Machine Co.) | 37.8045 | −122.2714 | N | timeline/hebern-rotor-1921; profiles/edward-hebern (name only) | ✅ Magnitudes exact; **format broken (P1)**. |
| Chișinău (Kishinev) | 47.0245 | 28.8323 | N | profiles/william-friedman | ✅ (content 47.0105/28.8638, ~2.5 km — city) |
| Midway Atoll | **28.2337** | **−177.3679** | N (+ golden test −177.38) | timeline/midway-jn25-1942 | ❌ **Content wrong**: `28.2°N, -178.5°W` — longitude ~1.1° (~100 km) west of the atoll, and in the broken minus+W format (P1). Correct: 28.2337/−177.3679; original raw `-178.5°W` recorded. Note hardcoded MapViewModel already has the right value (−177.38). |
| Pearl Harbor, Hawaii | 21.3558 | −157.9991 | N | timeline/purple-cipher-1940 | ✅ Magnitudes fine (content 21.35/−157.95); **format broken (P1)**. |
| Ottawa, Canada | 45.4209 | −75.6901 | N | profiles/oliver-strachey (secondment) | (no coords in content; available if registry adds it) |
| Danville, Virginia | 36.5880 | −79.3917 | N | profiles/frank-rowlett (birth) | (no coords in content) |
| Monticello, Indiana | 40.7449 | −86.7619 | N | profiles/edward-hebern (birth) | (no coords in content) |
| San Francisco | 37.7879 | −122.4075 | N | profiles/edward-hebern (worked) | (no coords in content) |

### 2.5 Approximate / generic sea & region markers (do NOT treat as place pins without owner ruling)

| Location | Content value | Src | Referenced-by | Notes |
| --- | --- | --- | --- | --- |
| "Gaul" (Caesar campaigns) | ≈46.2276°N, 2.2137°E | W | timeline/caesar-cipher-50bc | 🟡 Point is near Nevers (centre-France) — a generic placeholder, not a site. Flag as approximate. |
| "North Sea and Baltic" (Kriegsmarine deployments) | ≈54.5°N, 10.5°E | W | timeline/enigma-military-adoption-1926 | 🟡 **Label mismatch**: 54.5/10.5 is the southern Baltic (Mecklenburg Bight), not the North Sea. Pick one sea or split. |
| Battle of the Atlantic (M4 blackout) | (no coords) | — | timeline/m4-blackout-1942 | Region concept; no pin. |

---

## 3. Content errors found (corrected value + original raw value recorded)

| # | Entity | Location | Content raw value | Problem | Verified replacement |
| --- | --- | --- | --- | --- | --- |
| E1 | `topics/polish-cipher-bureau.md:7` | Pyry (handover site) | `50.0614°N, 19.8824°E` | ~240 km SW of Warsaw (near Kraków) | 52.1175°N, 21.0528°E (as in `timeline/pyry-conference-1939.md`; Nominatim Kabaty 52.1321/21.0651) |
| E2 | `profiles/giovan-battista-bellaso.md:8`, `timeline/vigenere-cipher-1553.md:8` | Brescia | `45.5416°N, 10.2118°E` | ~27 km SSW of Brescia (near Crema) | 45.7796°N, 10.4259°E (Nominatim) |
| E3 | `timeline/midway-jn25-1942.md:8` | Midway Atoll | `28.2°N, -178.5°W` | Longitude ~100 km too far west + broken format | 28.2337°N, −177.3679°W (Nominatim; golden test uses −177.38) |
| E4 | `timeline/u559-capture-1942.md:8`, `timeline/m4-blackout-1942.md:8` | U-559 loss site | `31.6°N, 32.5°E` | ~100 km S of uboat.net loss marker; conflicts with `profiles/fasson-and-grazier.md` (≈32.5/32.5) | 32.50°N, 33.00°E (uboat.net) — owner to confirm |
| E5 | `profiles/jerzy-rozycki.md:8` | Loss site (Mediterranean) | `approx. 38°N, 5°E` | Point is inland Algeria; actual crash was at sea off Algiers (~36.8°N/~3.1°E, unverified here) | ❓ Do not seed; owner decision |
| E6 | `profiles/hugo-koch.md:8` | "Delft and The Hague" | single point `52.0705°N, 4.3007°E` | Point is The Hague; Delft is a separate city 8 km away | Split: The Hague 52.0800/4.3113; Delft 52.0114/4.3584 (Nominatim) |
| E7 | `profiles/willi-korn.md:8` vs 4 configuration docs | Berlin-Tempelhof | `52.4538/13.4067` vs `52.4700/13.3900` | Two variants for same factory district | Canonicalise to 52.4633/13.3864 (Nominatim Tempelhof) |
| E8 | `timeline/enigma-military-adoption-1926.md:8` | "North Sea and Baltic" | `54.5°N, 10.5°E` | Point is Baltic, label says both | Split or relabel |

## 4. Locations mentioned WITHOUT coordinates (registry candidates — Nominatim values supplied)

| Location | Nominatim (verified 2027-01-01) | Referenced-by |
| --- | --- | --- |
| Guildford, England | 51.2356, −0.5732 | profiles/henryk-zygalski (post-war) |
| Boxmoor (Hemel Hempstead) | not queried (part of Hemel Hempstead) | profiles/henryk-zygalski |
| Hughenden / Courns Wood, Bucks (Knox death) | Hughenden Valley 51.6632, −0.7514; **Courns Wood itself ❓ unverified** | profiles/dilly-knox |
| Elmers School annexe | ❓ could not positively identify | profiles/dilly-knox, mavis-lever-batey |
| Florence | (well-known; not geocoded this pass) | profiles/leon-battista-alberti, index.md |
| Wavendon, Milton Keynes (BP outstation) | 52.0254, −0.6743 | timeline/bombe-operational-1940 |
| Adstock, Buckinghamshire (BP outstation) | 51.9711, −0.9179 | timeline/bombe-operational-1940 |
| Gayhurst (BP outstation) | ❓ Nominatim returns only "Gayhurst School, Chalfont St Peter" — wrong place; unverified | timeline/bombe-operational-1940 |
| Marylebone, London | not queried | profiles/charles-babbage |
| MIT Lincoln Laboratory / MITRE | not queried | profiles/gordon-welchman |
| Ottawa | 45.4209, −75.6901 | profiles/oliver-strachey |
| Danville, Virginia | 36.5880, −79.3917 | profiles/frank-rowlett |
| Monticello, Indiana | 40.7449, −86.7619 | profiles/edward-hebern |
| San Francisco | 37.7879, −122.4075 | profiles/edward-hebern |
| Oppenheim, Germany | 49.8528, 8.3549 | timeline/trithemius-polygraphia-1508 |

## 5. Summary

- **Distinct locations found:** ~84 with coordinates in content (≈33 British Isles, ≈37 continental Europe/Levant, ≈6 Middle East/Africa/Ukraine, ≈8 North America/Pacific incl. Moldova) plus ~15 mentioned without coordinates.
- **Verified:** ~74 content coordinate pairs match an authoritative source (OSM Nominatim or uboat.net) to within settlement tolerance.
- **Approximate/area-level:** ~8 (Broadway Buildings, Arlington Hall ×2 variants, Naval Communications Annex, Eastcote, Pas-de-Calais, Gaul placeholder, North Sea/Baltic label, Saxon Palace site).
- **Unverifiable — flagged, not guessed:** Sponheim Abbey, Arlington Hall (exact site), Naval Communications Annex, Courns Wood, Elmers School, Riverbank/"Abbey Potomac", Gayhurst outstation, Oleksandrivka (Różycki birth — content conflicts with geocoder), Rejewski/Różycki loss point (content point is inland).
- **Content errors:** 8 (E1–E8 above): wrong Pyry topic coordinate (~240 km off), wrong Brescia coordinate (~27 km off), wrong Midway longitude (~100 km off), U-559 site inconsistency (~100 km between docs), Różycki loss point inland, Delft/The Hague conflation, Tempelhof duplicate variants, North Sea/Baltic label mismatch. Original raw values recorded alongside each corrected value per owner policy.
- **Convention verdict:** the corpus convention (`51.9981°N, 0.7411°W`, hemisphere letters, unsigned magnitudes) is **standard and correct**, and `ParseGps` handles it correctly (negates S/W). The real convention problems are (a) 10 rows using a *double-sign* format (`-77.03°W`) that the regex silently rejects — parser-side fix per owner ruling; (b) dedup-by-full-place-string producing ~80 near-duplicate MachineLocation rows instead of one canonical row per real place (DEC-111 intent defeated); (c) configurations/topics locations never seeded; (d) hardcoded MapViewModel pins use a third convention (signed decimals) and disagree with content on Midway.
- **Recommendation (for owner decision, not actioned):** introduce a canonical location registry (slug → name + WGS84 lat/lon + source URL) that content documents reference by id, with the seed loader resolving references instead of free-text extraction; fix the P1 parser gap; converge the hardcoded map fallback onto the registry.