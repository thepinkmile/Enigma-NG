# MAX10 Encoder_Module - Open Questions R1

**Status:** Proposal only, nothing approved. Round 1, for owner review.

**Goes with:** [module-pinout-proposal-r1.md](module-pinout-proposal-r1.md) and the drawing `module-pinout-r1.drawio`
(PNG pages `module-pinout-r1-p1.png` to `module-pinout-r1-p4.png`).

**How to answer:** reply by item label (for example "M-4: (a)"). The labels are fixed text and are never renumbered.
Part A answers the elaborations the owner asked for in
[owner-input-log.md](../keyboard-led-poc-discussion/owner-input-log.md) Entries 16 and 17 (labels `R3-n` use the
`clarifications-r3.md` item numbers). Part B lists the remaining module questions (labels `M-n`), each with options and a
recommendation. Part C is a one-line answer sheet.

"Local sources" means files in this repository. "Not in local sources" means the fact must be confirmed from an Intel or
Samtec document that is not in the repository yet (Item R3-30). The MAX 10 values below come from
[10M04SCE144I7G-datasheet.md](../max-10-fpga-details/10M04SCE144I7G-datasheet.md), cited as "datasheet section N" or by
family datasheet page ("DS p. N").

## Part A - Elaborations Requested by the Owner

### Item R3-16 - GND bar and spacing rule: which connectors, does it make sense, and the "pin 25" check

**Which connectors (Entry 16 item 16-18 question):** the Encoder_Module connectors. The module carries the QTS terminals;
each carrier, including the LED PoC board, carries the mating QSS sockets, so the carrier side simply follows the module
map (mirrored, see Item M-15). Items 16, 17 and 18 all describe the module connectors.

**Does the rule make sense?** Yes.

- GND, IO, IO, GND (and GND, IO, GND) are the patterns Samtec characterised for this family in the local high-speed report,
  with the centre blade grounded (`design/Datasheets/Samtec-hsc-report_qts-qss-05mm.md:501-545`).
- Every signal contact then has a GND contact within one position along its line, so each signal has a short return path
  and less coupling to its neighbours. The blade shields one line of contacts from the other.
- Any two neighbouring I/O form a ready-made differential-pair slot, which is what the owner wants for a role-agnostic
  module. The proposal keeps all 38 user-I/O pairs of the pin-out inside one slot each (proposal Section 7).
- The cost is contacts: with GND at every third position, a 50-contact connector carries 32 signals and 18 GND contacts.
  That is why the proposal needs 4 connectors to expose all 99 FPGA signal pins (proposal Section 3).

**The "pin 25 = GND bar" check (Entry 17 item 16):**

- The centre GND bar is a separate metal blade between the two lines of contacts. In the repository footprints it is
  soldered through its own tabs (G1 to G4 on the -025 parts, G1 to G8 on the -050 parts), for example
  `src/Electronics/Library/SamacSys_Parts.pretty/SAMTEC_QTS-025-01-X-D-A-GP.kicad_mod`. It is not a numbered contact.
- Contacts 25 and 26 are ordinary signal contacts at the middle position (position 13). The repository already assigns them
  to GND and calls them the "GND bar": "2 center-GND-bar (1/row)" (`design/Electronics/Controller/Board_Layout.md:89`) and
  "center GND bar at column 13 (pins 25/26)" (`design/Electronics/Stack-Output/Board_Layout.md:46`).
- The owner's description fits one 50-contact connector exactly: contact 25 is the middle contact of one line, and contacts
  1 and 50 are the two extreme ends (position 1 odd and position 25 even). So the owner's numbering matches the repository
  convention; only the name "GND bar" for contact 25 is loose, because the real bar is the blade.
- Equivalent rule used in the proposal: the blade tabs always go to GND, contacts 25 and 26 (position 13) are GND, both end
  positions are GND, and GND repeats at every third position (1, 4, 7, ..., 25) in both lines. Between GND contacts there
  are at most 2 signals.
- Words: the owner's "column" (one long line of contacts) is called a "row" in the proposal; the repository's "column Cn"
  (one odd/even pair across the blade) is called a "position".

**Recommendation:** accept the equivalent rule as written in proposal Section 4. The loose repository wording is Item M-16.

### Item R3-18 - What the configuration pins do, and which ones are exposed

The local pin-out gives each pin's type and configuration function (datasheet section 3.5): all of the pins below are type
`IO` except nCONFIG, which is `Input_only`. It does not explain what the functions do. The plain-English descriptions below
are the usual Intel MAX 10 meanings and are **not in local sources**; confirm them from the Configuration User Guide and the
Pin Connection Guidelines (Item R3-30).

| Pin name | FPGA pin | What it does, in plain words | Working class |
| --- | --- | --- | --- |
| nCONFIG | 129 | "Restart configuration" input. Held low, the FPGA stops and waits; released high, it loads its design again from its internal flash. | Configuration only |
| nSTATUS | 136 | Status line. The FPGA holds it low while it is in reset or after a configuration error, then lets it go high when it is ready to configure. | Configuration only |
| CONF_DONE | 138 | "Design loaded" flag. It goes high when configuration has finished. | Configuration only |
| JTAGEN | 15 | Only matters if a design reuses the 4 JTAG pins as user I/O ("JTAG pin sharing"). Its level then decides whether those pins act as JTAG or as I/O. | Configuration strap |
| CONFIG_SEL | 126 | Chooses which of the two stored designs (images) loads at power-up, when a design uses two images. | Configuration strap |
| DEV_CLRn | 121 | Optional "clear every register" input. It exists only if a design turns it on; otherwise the pin is ordinary user I/O. | Dual-purpose |
| DEV_OE | 122 | Optional "all outputs on or off" input. When turned on and pulled low, every user output goes high-impedance; otherwise ordinary user I/O. | Dual-purpose |
| CRC_ERROR | 134 | Optional output that flags an error found by the built-in configuration-memory check. Exists only if turned on; otherwise ordinary user I/O. | Dual-purpose |

- "Working class" is the proposal's planning assumption. It agrees with the non-authoritative 10M04SA reference project,
  whose Quartus pin report reserves CONFIG_SEL, nCONFIG, nSTATUS and CONF_DONE as `~ALTERA_...~` pins but lists 121, 122
  and 134 as ordinary unused inputs (datasheet section 7). Whether the guidelines allow some configuration pins to become
  user I/O after configuration is not in local sources.
- Facts from the SC sources: configuration, test and JTAG pins have no programmable weak pull-up in user mode (DS p. 14),
  and every I/O pin is pulled up through R_PU (7 to 34 kohm) before and during configuration (DS p. 15 Table 17).

**Reconciling "expose all pins" (item 24) with "these need not be exposed" (item 18):**

- (a) Proposed. nCONFIG, nSTATUS and CONF_DONE are biased on the module (so the module works with none of them connected)
  and also reach J1 contacts 17, 16 and 18 through fitted 0 ohm links (Item M-4). JTAGEN and CONFIG_SEL stay on the
  module as strap footprints, as the owner suggested for JTAGEN (Item M-5). DEV_CLRn, DEV_OE and CRC_ERROR are exposed as
  ordinary user I/O (`IO_B8_121`, `IO_B8_122`, `IO_B8_134`; Item M-13).
- (b) Expose none of the configuration pins. This frees 3 J1 contacts, but no other side-T user I/O is left to put there
  (all side-T user I/O are already on J1), so they would only become RSVD. A carrier could then never restart or monitor
  configuration.
- (c) Expose all five, adding JTAGEN and CONFIG_SEL through DNP 0 ohm links to spare (RSVD) contacts.

**Recommendation:** (a). Exposing the three status/control pins costs no user I/O, lets a carrier restart or watch
configuration if it wants to, and is harmless when a carrier leaves them NC. The two straps set the device's basic mode
and are safest fixed on the module.

### Item R3-21 - "Pull resistors for what? And what status LED?"

**Where they came from:** the `clarifications-r3.md` item 21 options were copied from the old production MAX II spec: its
status LED D1 with R1, its TDO series resistor R6 and its 10 kohm pull set
(`design/Electronics/Encoder_Module/Design_Spec.md:228-235`). The owner has since said that previous design specs are
irrelevant and MAX II material is to be ignored (Entry 17 item 7), so nothing is carried over from that spec.

**Status LED:** recommendation is no LED on the module.

- An LED needs a driver (the 10M04SA reference board uses a FET, DMN65D8L, on CONF_DONE; datasheet section 7). An LED and a
  FET are not passives, and the module is "FPGA plus passives" (Entry 15).
- A carrier that wants an indicator can take `CFG_CONF_DONE` from J1-18, or drive an LED from any user I/O.
- The choice is recorded as Item M-9.

**Pull resistors:** these are the bias resistors that hold the JTAG and configuration pins at a defined level. They are
needed because those pins have no programmable weak pull-up in user mode (DS p. 14), so without a resistor they would
float once the FPGA is running.

| Pin | Why it needs bias (plain words) | Proposed bias (proposal Section 10) | Assumed? |
| --- | --- | --- | --- |
| TMS (16) | Held high, the JTAG logic stays in its idle/reset state when no programmer is plugged in | 10 kohm pull-up | Need from general JTAG practice; value assumed |
| TDI (19) | Stops a floating data input when no programmer is plugged in | 10 kohm pull-up | Value assumed |
| TCK (18) | Stops stray clock edges on the JTAG clock when no programmer is plugged in | Pull-up and pull-down footprints, one fitted (Item M-6) | Direction and value assumed |
| TDO (20) | Output; bias is optional | Series 0 ohm fitted, pull-up DNP | Assumed |
| nCONFIG (129) | Must sit high, or the FPGA may restart its configuration at random | 10 kohm pull-up | Value assumed |
| nSTATUS (136) | Assumed open-drain, so it needs a pull-up to read high | 10 kohm pull-up | Open-drain and value assumed |
| CONF_DONE (138) | Assumed open-drain, so it needs a pull-up to read high | 10 kohm pull-up | Open-drain and value assumed |
| JTAGEN (15) | Strap that sets whether the JTAG pins stay JTAG | Strap footprints (Item M-5) | Function and level assumed |
| CONFIG_SEL (126) | Strap that selects the boot image | Strap footprints, both DNP for now (Item M-5) | Function and level assumed |
| DEV_CLRn, DEV_OE, CRC_ERROR | Only if a design turns the function on | None on the module; the carrier biases them (CR-8) | Assumed |

- "Assumed" means the requirement or value is not in local sources. The Intel MAX 10 Pin Connection Guidelines (not local)
  give the required connections and values; until they are available, the 10M04SA reference board (non-authoritative) is the
  only local example: 10 kohm pull-ups on all four JTAG pins and 2.7 kohm pull-ups on nCONFIG, nSTATUS, CONF_DONE and
  DEV_CLRn (datasheet section 7).

**Recommendation:** keep the bias resistors on the module as in proposal Section 10, drop the status LED, and recheck every
value when the Pin Connection Guidelines are supplied.

### Item R3-28 - Other E144 densities (a caveat, not a disagreement)

- The owner's position is recorded: the `10M02SCE144` family parts share the same layout, so the module should already
  support them, and this is a non-issue (Entry 17 item 28).
- Caveat: only the 10M04SC E144 pin-out is in local sources (`10m04sc.xlsx` and `10m04sc.pdf`), and that is the only one the
  proposal was checked against. Nothing local shows the E144 pin-out of the 10M02SC, 10M08SC or 10M16SC, so their pin
  compatibility is not verified here. One local example shows that options can differ even within one density: the 10M04SA
  and 10M04SC differ at pins 3, 4 and 5 (datasheet section 7).
- What would confirm it: the Altera/Intel pin-out file for each density to be supported, in the same form as the local
  10M04SC file (for example a `10m02sc` xlsx or pdf from the same download source), or a Quartus pin-migration report for
  the E144 devices. With those, all 144 pins can be compared programmatically against this proposal.

**Recommendation:** no change to the proposal. Supply the other pin-out files when convenient; this does not block Round 1.

### Item R3-30 - MAX 10 documents still missing

The owner is happy with the datasheet and will look for text versions of what is missing (Entry 17 item 30). From datasheet
section 8, in priority order for the module:

| Priority | Document (not local) | What it fills |
| --- | --- | --- |
| 1 | Intel MAX 10 FPGA Device Family Pin Connection Guidelines | Required connection and bias of every pin type, VCCA filter, unused pins, exposed pad (Items R3-18, R3-21, M-5, M-6, M-17) |
| 2 | E144 package outline and land pattern drawing | Footprint, pin-1 marker and counting direction (Item M-14), exposed pad size, package height (Item M-10) |
| 3 | Intel MAX 10 FPGA Configuration User Guide | JTAGEN, JTAG pin sharing, nCONFIG pulse width, CONFIG_SEL and dual image, configuration pin reuse, POR delay |
| 4 | Intel MAX 10 Power Management User Guide | Power-up rules and POR levels |
| 5 | Early Power Estimator (EPE) or Quartus Power Analyzer | Supply current, 3V3_ENIG contact count (Item M-8), ferrite rating (Item M-17) |
| 6 | Intel MAX 10 FPGA Device Overview | Ordering-code decode, logic elements, memory, UFM, PLL count |
| 7 | Intel MAX 10 General Purpose I/O User Guide | Per-bank I/O standards, current limits and drive strengths |
| 8 | Intel MAX 10 Clocking and PLL User Guide | Which CLK pin feeds which PLL, DPCLK function (Item M-12) |
| 9 | Intel package thermal and reliability data | Thermal resistance, ESD rating, moisture sensitivity, reflow profile |
| 10 | Pin-out files for other densities | Item R3-28 |

- Also open: the meaning of "OBL" in the folder name `10m04sc_with_OBL` (datasheet section 8).
- Samtec: no local power derating data for the vertical QTS/QSS parts (`clarifications-r3.md` item 31).

### Item R3-31 - Samtec KiCad symbols, footprints and 3D models

**Result:** the owner is right. Symbols, footprints and 3D models for the QTS/QSS -025 and -050 vertical parts are already
in the repository library; nothing needs downloading for the proposed connectors. All paths are under
`src/Electronics/Library/`.

| Part (role) | Symbol | Footprint | 3D model |
| --- | --- | --- | --- |
| `QTS-025-01-L-D-A-GP-K-TR` (module, proposed) | `QTS-025-01-X-D-A-GP` in `SamacSys_Parts.kicad_sym:40920` and `SamacSys_Parts.lib:4556` | `SamacSys_Parts.pretty/SAMTEC_QTS-025-01-X-D-A-GP.kicad_mod` | `SamacSys_Parts.3dshapes/QTS-025-01-L-D-A-GP.stp` (copy in `3D_Models/`) |
| `QSS-025-01-L-D-A-GP-K` (carrier, proposed) | `QSS-025-01-L-D-A-GP` in `SamacSys_Parts.kicad_sym:31191` and `SamacSys_Parts.lib:3969` | `SamacSys_Parts.pretty/SAMTEC_QSS-025-01-L-D-A-GP.kicad_mod` | `SamacSys_Parts.3dshapes/QSS-025-01-L-D-A-GP.stp` (copy in `3D_Models/`) |
| QTS-025 without guide posts (Item M-11) | `QTS-025-01-L-D-A` in `SamacSys_Parts.kicad_sym:39830` and `SamacSys_Parts.lib:4488` | `SamacSys_Parts.pretty/SAMTEC_QTS-025-01-L-D-A.kicad_mod` | `SamacSys_Parts.3dshapes/QTS-025-01-L-D-A.stp` |
| QSS-025 without guide posts (Item M-11) | `QSS-025-X-X-D-A` in `SamacSys_Parts.kicad_sym:30101` and `SamacSys_Parts.lib:3901` | `SamacSys_Parts.pretty/SAMTEC_QSS-025-X-X-D-A.kicad_mod` | `SamacSys_Parts.3dshapes/QSS-025-01-L-D-A.stp` |
| -050 vertical parts | `QTS-050-01-L-D-A`, `QTS-050-01-X-D-A-GP-K-TR`, `QSS-050-X-X-D-A`, `QSS-050-01-L-D-A-GP` | Matching `SAMTEC_...` footprints in `SamacSys_Parts.pretty/` | Matching `.stp` files in `SamacSys_Parts.3dshapes/` |

- The footprints call their 3D model by file name only (for example line 91 of
  `SAMTEC_QTS-025-01-X-D-A-GP.kicad_mod`), so KiCad needs a 3D search path to `SamacSys_Parts.3dshapes/`. This was not
  checked inside KiCad.
- These are third-party library footprints. Whether they match Samtec's recommended PCB layout cannot be checked locally,
  because no Samtec land-pattern drawing is local (`clarifications-r3.md` item 31).
- Missing: only lead style -01 (5 mm stack) exists; any taller lead style (Item M-10) would need new library parts. No -075
  size exists. There is no MAX 10 E144 symbol, footprint or 3D model in the library (the owner is arranging one; Entry 16
  item 30).

**Recommendation:** use the listed -025 -A-GP parts. Download nothing for the connectors unless a different lead style is
chosen.

## Part B - Remaining Module Questions

### Item M-1 - Four connectors on one module versus the Samtec note

The local Samtec specification says the family is "Not recommended for applications in which multiple connectors are mated
to a single daughtercard. For more information, please contact `IPG@samtec.com`."
(`design/Datasheets/Samtec-qss-qts-product-specification.md:298`). The proposal uses four.

- (a) Keep 4 x QTS-025 with guide posts (-GP), 4 x M3 board-to-board standoffs (`XXXX-0515` for the 5 mm lead style; Samtec
  spec lines 384-392), and place all carrier sockets from one datum. Ask Samtec about the 4-connector arrangement before
  fabrication.
- (b) Fewer, longer connectors (for example 2 x -050). Still "multiple", so it does not remove the note, and it loses the
  owner's top/side/bottom layout.
- (c) One connector. With GND at every third position, one -050 carries 64 signals, which cannot expose all 99 FPGA signal
  pins plus power.

**Recommendation:** (a). The owner's layout needs several connectors; guide posts, standoffs and a common datum address the
alignment risk the note is about. The question to Samtec is the owner's to send.

### Item M-2 - Keying method

Four identical connectors on a square outline fit in four rotations. Proposal Section 12 shows the rotation check.

- (a) Move J4 3 mm towards the module centre (proposed). The set then fits in only one rotation, even if the connector
  bodies are not polarized.
- (b) Shift one connector along its edge instead.
- (c) Rely on Samtec body polarization. The polarizing section of the local specification is empty, so this is unconfirmed.
- (d) Use a different connector size on one edge. This breaks the "all connectors the same" intent.

**Recommendation:** (a), with (c) as an extra safeguard if Samtec confirms body polarization.

### Item M-3 - Spare (RSVD) contacts

The proposal has 24 spare signal contacts (J2 12, J3 5, J4 7), marked RSVD.

- (a) RSVD is NC on the module and on every carrier, kept for a future FPGA with more pins (proposed).
- (b) Make them GND for extra return paths. This uses them up for good.
- (c) Let carriers use them freely. Not useful: no FPGA pin is behind them.

**Recommendation:** (a). The separation checks already count RSVD as signal (proposal Section 7), so a future module can fill
them without breaking the GND rules.

### Item M-4 - Default fit of the configuration 0 ohm links

These are the links from nCONFIG, nSTATUS and CONF_DONE to J1 contacts 17, 16 and 18. Links on the module are 0 ohm parts
(Entry 17 item 12).

- (a) Fitted by default (proposed). A carrier can restart or watch configuration; a carrier that leaves the contacts NC is
  unaffected, because the pull-ups are on the module.
- (b) Not fitted by default. The pins stay isolated from carriers; using them needs a rework.

**Recommendation:** (a).

### Item M-5 - JTAGEN and CONFIG_SEL straps

Both stay on the module (Entry 17 item 18 for JTAGEN). Their required levels are not in local sources.

- JTAGEN (pin 15): pull-up and pull-down footprints.
  - (a) Fit a 10 kohm pull-up (`ERJ-2RKF1002X`, Consolidated_BOM line 80); the pull-down footprint stays DNP. Assumed to
    keep the JTAG pins as JTAG.
  - (b) As (a), plus a DNP 0 ohm link from pin 15 to a spare J2 contact (for example J2-39, position 20), so a carrier
    could control it later. Pin 15 is on package side L, which faces J2.
  - (c) 0 ohm straps instead of resistors.
- CONFIG_SEL (pin 126): pull-up and pull-down footprints.
  - (a) Both DNP until the Configuration User Guide is available (proposed for Round 1).
  - (b) Fit a 10 kohm pull-down by default. Assumed to select the first image.
- A floating CONFIG_SEL is not acceptable on a built board, so it must be settled before the schematic is captured.

**Recommendation:** JTAGEN (b); CONFIG_SEL (a) now, changing to (b) at capture if the guide is still missing.

### Item M-6 - JTAG bias values and TCK direction

- (a) TCK pull-down fitted, pull-up DNP. A pull-down on TCK is common Intel practice, often 1 kohm, but this is not in local
  sources; `ERJ-2RKF1001X` (1.00 kohm) already exists at Consolidated_BOM line 84.
- (b) TCK pull-up fitted (10 kohm), as on the 10M04SA reference board (non-authoritative).
- In both cases: 10 kohm pull-ups on TMS and TDI, a series 0 ohm on TDO with its pull-up DNP, and both TCK footprints placed,
  so the choice can change without a new board.

**Recommendation:** (a), to be confirmed from the Pin Connection Guidelines.

### Item M-7 - HID Input shortfall (3 contacts)

With the HID module turned 90 degrees on the PoC carrier, J3 faces Output (27 user I/O for a provisional demand of 24) and
J2 plus J4 face Input (45 user I/O for a provisional demand of 48), so Input is 3 short (proposal Section 14).

- (a) Take the 3 Input functions from J1 user I/O (proposed). J1 faces neither the Output nor the Input side, so the
  `clarifications-r3.md` item 24 rule (no Input functions on Output-facing pins) still holds.
- (b) Reduce the Input demand (experiment capacity, Entry 17 item 1).
- (c) Move Input functions to Output-facing pins. Not allowed by item 24.

**Recommendation:** (a). The demand figures are provisional and get rechecked when the PoC pin allocation is drawn.

### Item M-8 - Number of 3V3_ENIG contacts

The proposal uses 4 contacts (J1 contacts 3 to 6) at 1.3 A each (`Samtec-qss-qts-product-specification.md:138`). The
module's supply current is not in local sources (needs the EPE), and no derating data for the vertical parts is local.

- (a) 4 contacts (proposed).
- (b) 6 or 8 contacts, taken from J1 user I/O. Power on the side connectors would break the "power on the top connector"
  rule.
- (c) 2 contacts, giving 2 more J1 user I/O.

**Recommendation:** (a). It is generous for a 10M04, but this is the design going forward and a later, larger FPGA may need
more current. Revisit when an EPE figure is available.

### Item M-9 - CONF_DONE indicator LED

- (a) No LED on the module (proposed). A carrier can add one on `CFG_CONF_DONE` (J1-18) or on any user I/O.
- (b) DNP footprints for an LED, resistor and FET on CONF_DONE, as on the 10M04SA reference board.

**Recommendation:** (a); see Item R3-21.

### Item M-10 - Stack height, lead style and part heights

The candidates use lead style -01, a 5 mm stack (`Samtec-qss-qts-product-specification.md:384-397` lists 5, 8, 11, 16, 19
and 22 mm). The module is mounted parts-side down, so the gap must clear the tallest module part. The E144 package height is
not in local sources, and the carrier must keep the area under the module clear (proposal CR-11).

- (a) -01, 5 mm (proposed). The library parts exist only for -01 (Item R3-31).
- (b) A taller lead style. This needs new library parts and new BOM rows (candidate, owner approval needed).

**Recommendation:** (a), confirmed once the package drawing gives the FPGA height. TEMPEST review pending (Quinn): the
TEMPEST briefing may comment on stack height or shielding, and this choice should be rechecked against it.

### Item M-11 - Guide posts (-A-GP) versus plain (-A), and module size

| Footprint (repository library) | Courtyard length x width |
| --- | --- |
| `SAMTEC_QTS-025-01-X-D-A-GP` | 33.65 x 8.12 mm |
| `SAMTEC_QTS-025-01-L-D-A` | 20.5 x 8.13 mm |
| `SAMTEC_QSS-025-01-L-D-A-GP` | 31.4 x 8.5 mm |
| `SAMTEC_QSS-025-X-X-D-A` | 21.77 x 8.5 mm |

- (a) -A-GP on both sides, module about 55 x 55 mm (proposed). With guide posts, the connector lengths set the corner
  clearance: the smallest courtyard gap is 1.56 mm and the smallest hole keep-out gap is 0.43 mm (proposal Section 12).
  Both -GP parts are already in the Consolidated BOM (lines 248 and 164).
- (b) -A on both sides. The connector length no longer sets the outline, so the module could shrink to about 45 to 50 mm,
  limited by the FPGA fan-out and bypass space (a rough estimate). No vertical -A QTS/QSS part is in the BOM, so these
  would be candidates needing owner approval.

**Recommendation:** (a). The guide posts help align four connectors (Item M-1), and the parts are already in the BOM.

### Item M-12 - Clock contact positions

- (a) Topmost signal positions of J2 and J3, followed by a GND position (proposed; the owner's Entry 15 layout).
- (b) The end of J2 and J3 nearest the clock pins. The traces are shorter, but this moves away from the owner's "topmost"
  layout.
- (c) On J1 (the owner allowed this in Entry 17 item 17). J1 is full, so 6 J1 user I/O would have to move, and the clock
  traces would be longer, because no clock pin is on package side T.

**Recommendation:** (a), routing the clocks on L1 over the L2 GND plane and moving the crossing low-speed I/O to L4 (proposal
Section 11). Fall back to (b) if the layout shows the crossing is a problem.

### Item M-13 - DEV_CLRn, DEV_OE and CRC_ERROR as user I/O

- (a) Exposed as ordinary user I/O with their optional functions off by default; a carrier biases them if a design turns a
  function on (proposed; carrier rule CR-8). This gives 92 user I/O.
- (b) Treat them as configuration pins and keep them off the connector plan. This gives 89 user I/O (datasheet section
  3.8).

**Recommendation:** (a). Exposing them keeps every choice open for a future carrier.

### Item M-14 - Package pin-1 corner and counting direction

The package sides are inferred from the pair names in the pin-out (datasheet section 4); the package drawing is not local.

- (a) Proceed with the inferred sides and confirm them before the KiCad symbol and footprint are made (proposed).
- (b) Wait for the package drawing before going further.
- If the drawing shows the opposite counting direction, sides L and R swap. The contact map per connector stays valid; only
  the FPGA rotation, or which edge carries J2 and which J3, changes.

**Recommendation:** (a). The package drawing is priority 2 in Item R3-30.

### Item M-15 - Carrier mirroring convention

The maps use the module L1 (parts-side) view. The module is mounted parts-side down, so a carrier sees it mirrored (drawing
page 4).

- (a) The module L1 view is the master; carrier documents use the mirrored view of drawing page 4 (proposed).
- (b) Also publish carrier-view tables for each connector.
- Assumption to confirm before capture: QTS contact n mates QSS contact n. The local Samtec mated documentation has not
  been checked for this.

**Recommendation:** (a). Carrier QSS symbols then carry the same contact numbers and net names as the module QTS symbols.

### Item M-16 - Repository "GND bar at pins 25/26" wording

`design/Electronics/Controller/Board_Layout.md:89` and `design/Electronics/Stack-Output/Board_Layout.md:46` call contacts
25 and 26 the GND bar. They are ordinary contacts assigned to GND; the bar is the blade (Item R3-16).

- (a) Leave the files as they are and clarify the wording at PoC close-out (proposed). The electrical result (contacts 25
  and 26 on GND) is the same.
- (b) Correct the wording now. This needs a separate, approved change; those files are outside this discussion.

**Recommendation:** (a).

### Item M-17 - VCCA filter and bypass values

Proposal Section 9 uses a ferrite from 3V3_ENIG to a local `VCCA_FILT` net (candidate `BMC-Q2AY0600M`, Consolidated_BOM line
59; alternative `HI1206P121R-10`, line 170), 22 x 100 nF on VCC_ONE and VCCIO, 7 x 100 nF plus 1 x 10 uF on VCCA, and the
GRS 5 x 10 uF entry bank. Only "VCCA must be connected to VCC_ONE through a filter" is from the SC sources (DS p. 6-7
Table 6 note 1); the rest is assumed.

- (a) Use the proposal values until the Pin Connection Guidelines and PDN guidance are available, then recheck (proposed).
- (b) Hold the passive values open until those documents arrive.
- The VCCA current is not local, so the ferrite current rating is unchecked. Tying all 7 VCCA pins together is also an
  assumption (datasheet section 3.3).

**Recommendation:** (a).

## Part C - Answer Sheet

| Item | Topic | Recommendation |
| --- | --- | --- |
| R3-16 | GND bar and spacing rule | Rule makes sense; adopt the equivalent rule (blade plus position 13 to GND) |
| R3-18 | Configuration pins | (a) 3 status/control pins biased and linked to J1; 2 straps local; 3 optional pins as user I/O |
| R3-21 | Pull resistors and status LED | Keep the bias resistors; no LED |
| R3-28 | Other E144 densities | No change; supply other pin-out files to verify |
| R3-30 | Missing MAX 10 documents | Pin Connection Guidelines and package drawing first |
| R3-31 | Samtec library parts | Present; nothing to download for -01 -025 parts |
| M-1 | Four connectors versus the Samtec note | (a) keep 4 with -GP and standoffs; owner asks Samtec |
| M-2 | Keying | (a) J4 inset 3 mm |
| M-3 | Spare contacts | (a) RSVD, NC everywhere |
| M-4 | Configuration links | (a) fitted |
| M-5 | JTAGEN and CONFIG_SEL straps | JTAGEN (b); CONFIG_SEL (a), then (b) at capture if needed |
| M-6 | JTAG bias | (a) TCK pull-down, both footprints placed |
| M-7 | HID Input shortfall | (a) use 3 J1 user I/O |
| M-8 | 3V3 contact count | (a) 4 |
| M-9 | CONF_DONE LED | (a) none |
| M-10 | Stack height | (a) -01, 5 mm; TEMPEST review pending (Quinn) |
| M-11 | Guide posts and module size | (a) -A-GP, about 55 x 55 mm |
| M-12 | Clock positions | (a) topmost positions of J2 and J3 |
| M-13 | DEV_CLRn, DEV_OE, CRC_ERROR | (a) user I/O |
| M-14 | Pin-1 orientation | (a) proceed, confirm before footprint |
| M-15 | Carrier mirroring | (a) module L1 view is master |
| M-16 | Repository GND-bar wording | (a) clarify at close-out |
| M-17 | VCCA filter and bypass | (a) proposal values, recheck later |
