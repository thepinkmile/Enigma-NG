# CLIFF FCR7350 S16N-PC 4 mm Panel Socket

## Source

- **Source PDF:** [S16NPC-datasheet_FCR7350.pdf](S16NPC-datasheet_FCR7350.pdf)
- **Generated Markdown:** `S16NPC-datasheet_FCR7350.md`
- **Page count:** 1
- **Conversion method:** automated local PDF text extraction with pypdf/pdfplumber

## PDF Metadata

| Field | Value |
| :--- | :--- |
| Title | 4mm Panel Socket S16N-PC |
| Author | Cliff Electronic Components - C.Jones |
| Subject | 4mm Panel Socket S16N-PC |
| Creator | Not provided in PDF metadata |
| Producer | Microsoft: Print To PDF |

## Gap-filled from PDF

**Last Updated:** 2026-12-02

Source: [PDF page 1](S16NPC-datasheet_FCR7350.pdf#page=1), CLIFF issue 4, July 2025.
The automated text omitted the mechanical drawing. Dimensions below were read from that drawing;
all dimensions are millimetres. This is a source transcription, not an approved PCB footprint.

| Property | Confirmed from PDF page 1 |
| :--- | :--- |
| Manufacturer | Cliff Electronic Components Limited |
| Owner variants | `FCR7350B`: black; `FCR7350R`: red |
| Interface | 4 mm shrouded socket; explicitly mates with shrouded or unshrouded plugs; gold plated |
| Published rating | 1 kV CAT III, 24 A; this component rating does not confer that rating on the PoC assembly |
| Mounting | Right-angle PCB through-hole arrangement, with four outer PCB stand-offs and a centreline terminal; no threaded panel nut or solder-tag mounting shown |
| PCB hole pattern | Four outer diameter 1.20 holes on a 10.16 x 10.16 pattern; centreline diameter 2.20 hole for the diameter 2.00 terminal |
| Centreline hole position | 13.50 behind the body shoulder, 3.80 ahead of the rear outer-hole row; front face to shoulder 14.35 |
| Pin/stand-off detail | Outer pin tip thickness 0.80; shoulder width 1.5; body stand-off 0.80; lead projection 4.40 from the body-bottom datum |
| Body envelope | Width 12.0, body height 11.5, barrel outside diameter 11.0; axial lengths 14.35 + 19.0 = 33.35 overall (sum derived from drawing) |
| PCB-relative height | 11.5 body + 0.80 stand-off = 12.30 nominal above PCB, derived; socket axis 6.30 REF above PCB (5.5 above body bottom) |
| Plug cavity dimensions | Diameter 9.00 shroud opening; diameter 4.40 contact opening as drawn; 20.0 axial dimension shown in section |
| Compliance marking | RoHS |

The four outer positions are labelled **PCB STAND OFF x4**. Do not silently convert their mechanical
depiction into an assumed electrical pin map. The centreline terminal and stand-offs need correct
pad/net assignment, confirmed from the actual part/manufacturer information before footprint approval.
The diameter 1.20/2.20 PCB holes are drawing values, not specified copper-pad diameters.
Finished-hole tolerance, annular rings, plating assignment and solder fillets remain engineering/fab work.

### Unconfirmed or unspecified in the supplied one-page source

- **Contact resistance:** no numerical value or measurement conditions provided.
- **Maximum PCB or panel thickness:** not stated. The 4.40 lead projection is not a board-thickness rating.
- **Panel cut-out and panel-retention arrangement:** not specified; the 11.0 barrel outside diameter
  must not be relabelled as a recommended panel-hole size.
- **Mounting torque:** no value or nut/thread shown; do not invent a tightening instruction.
- **Dimensional tolerances, allowable insertion/withdrawal loads, temperature range and current derating:**
  not supplied. The drawing dimensions are nominal, not guaranteed maximum keep-outs.

### PoC application boundary

Voltage rating readily exceeds the 5.5 V operating ceiling. The 24 A rating can be compared with the
completed PoC current/protection budget, but existing R9 Section 3 (OPT-PROTECT) and Section 5.6.3
do not establish a numerical chosen bench-current limit. It must not be inferred from a fuse MPN.
Confirm the actual 4 mm lead fit, red/black polarity labels, spacing for plug shrouds and fingers,
body/lead keep-outs and local PCB mechanical support against insertion forces.
These are engineering checks, not a request for the owner to redesign the mounting.

Owner Entry 39 specifies post-delivery **hand fitting** of both large THT parts: exclude them from
fabricator assembly population. The supplier codes/pre-order status are owner-provided procurement
facts recorded in the discussion README, not independent manufacturer or stock validation.

## Extracted Technical Index

This markdown datasheet is meant to reduce the need to reopen the PDF during design work.
It preserves design-relevant extracted snippets first, followed by page-by-page text so the source content remains locally searchable.

### Part number and ordering information

- No reliable text snippet was automatically extracted for this category. Review the raw page text below.

### Pin, pad, and connection designations

- No reliable text snippet was automatically extracted for this category. Review the raw page text below.

### Specifications, ratings, and operating conditions

- No reliable text snippet was automatically extracted for this category. Review the raw page text below.

### Dimensions, package, and mechanical information

- No reliable text snippet was automatically extracted for this category. Review the raw page text below.

### Formulas, equations, and configurable calculations

- No reliable text snippet was automatically extracted for this category. Review the raw page text below.

### Reference designs, applications, and examples

- No reliable text snippet was automatically extracted for this category. Review the raw page text below.

## Page-by-Page Extracted Content

### Page 1

```text
CLIFF
Cliﬀ Electronic Components Limited,76 Holmethorpe Avenue, Holmethorpe Ind. Estate,Redhill, Surrey 1 2 U.K.RH PFTel: +44 (0)1737 771375 Fax: +44 (0)1737 766012
© 07/2025 .4CLIFF ISS For further information, contact sales@cliﬀuk.co.uk
4mm PANEL SOCKET S16N-PC FCR7350B - S16N-PC Black4mm shrouded socket. Mates with shrouded or unshrouded plugs. Gold platedRated: 1KV CAT III - 24AFCR7350R - S16N-PC Red4mm shrouded socket. Mates with shrouded or unshrouded plugs. Gold platedRated: 1KV CAT III - 24AFCR7350G - S16N-PC Green4mm shrouded socket. Mates with shrouded or unshrouded plugs. Gold platedRated: 1KV CAT III - 24AFCR7350L - S16N-PC Blue4mm shrouded socket. Mates with shrouded or unshrouded plugs. Gold platedRated: 1KV CAT III - 24AFCR7350W - S16N-PC White4mm shrouded socket. Mates with shrouded or unshrouded plugs. Gold platedRated: 1KV CAT III - 24A
FCR7350N - S16N-PC Brown4mm shrouded socket. Mates with shrouded or unshrouded plugs. Gold platedRated: 1KV CAT III - 24Awww.cliﬀuk.co.ukRoHSFCR7350Y - S16N-PC Yellow4mm shrouded socket. Mates with shrouded or unshrouded plugs. Gold platedRated: 1KV CAT III - 24A
```
