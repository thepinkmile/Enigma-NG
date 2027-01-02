# Typex and SIGABA — The Allied Rotor Machines That Were Never Broken

| Field | Value |
| ------- | ------- |
| What | Topic study: the British Typex and American SIGABA — rotor cipher machines developed independently of Enigma's lineage, never broken by the Axis, and the interoperability adapter (CCM) that let the Anglo-American alliance run both |
| When | 1936–1950s |
| Where | United Kingdom and Commonwealth; United States |
| Related | [TypeX machine configuration](../configurations/typex.md), [SIGABA configuration](../configurations/sigaba.md), [Combined Cipher Machine](../configurations/combined-cipher-machine.md), [TypeX enters service](../timeline/typex-enters-service-1937.md), [SIGABA enters service](../timeline/sigaba-enters-service-1941.md), [Frank Rowlett](../profiles/frank-rowlett.md), [William Friedman](../profiles/william-friedman.md) |

![Typex machine (representative)](../images/typex-machine.jpg)

## Why the Allies Built Their Own

Once Poland and Britain had broken military Enigma's wiring, the Allies faced a
choice: copy the German machine, or build something better. Both paths were
taken — British and French workshops produced working Enigma clones for
crib-running — but the services also fielded machines of their own design.
Neither Typex nor SIGABA was ever broken by the Axis powers, and no confirmed
capture of either in working condition with current keys is known.

## Typex — The British Machine

**Typex** grew out of pre-war work connecting cipher machinery to the
teleprinter networks that carried government and military traffic; it entered
RAF service in early **1937** (Mark I). Its design shared the
rotor-and-plugboard family resemblance with Enigma — the German press and Allied
intelligence often described it loosely as "an Enigma" — but diverged in the
details that mattered:

- **No reflector.** Typex stepped via a contact drum and its circuitry was not
  self-reciprocal, so the no-self-encipherment property that handed the Poles
  their first insight into Enigma did not apply.
- **Multiple independent rotor wirings** with stop-pin arrangements that gave a
  far larger key space than the three-rotor military Enigma.
- **Lamp banks and test keys** letting operators verify settings — a practical
  answer to the setup errors that plagued Enigma nets.
- Later marks added **plugboard stages** and grew rotor counts through the war
  (Marks I–VI across the period).

Typex became the workhorse of imperial communications: British forces, the
Commonwealth, and the diplomatic service ran their most sensitive traffic on it,
and American officers attached to the Allied cause trained on and exchanged
keying with it. Machine details for this project:
[configurations/typex.md](../configurations/typex.md).

## SIGABA — The American Machine

**SIGABA** (ECM Mark II; the Navy's equivalent designation followed Army
development) was the Signal Intelligence Service's answer to the problem of
protecting Washington's most sensitive traffic against the cryptanalytic
pressure the Japanese had shown against PURPLE. Under **William Friedman's**
Signal Intelligence Service — with **Frank Rowlett** among the designers — the
machine reached an unusual complexity:

- **Fifteen rotors in three banks of five** (verified 2027-01-01 against US Patent
  6,175,625 and the CSP 1100(C) Navy Operating Instructions): five 26-contact
  **cipher wheels** - the only wheels in the message path - five 26-contact **control
  wheels** fed by four constant live wires, and five stationary 10-contact **index
  wheels** that select which one to four cipher rotors advance per keystroke. The
  control-derived stepping was effectively **non-capturable**, so the stepping
  sequence could not be predicted or recreated from captured gear.
- No reflector and no lampboard: the signal passes one way through the cipher bank
  (encipher/decipher duality comes from a 26-pole mode switch), and output is printed
  on paper tape. No letter-fixed property to exploit.
- Adopted for **joint Army–Navy service in 1940–41** and used throughout the
  war for diplomatic and high-value military traffic; the PURPLE break and the
  "Magic" intercept programme ran alongside it, not on it.

Machine details: [configurations/sigaba.md](../configurations/sigaba.md).

![SIGABA machine (representative)](../images/sigaba-machine.jpg)

## The Combined Cipher Machine

Anglo-American operational overlap produced the
**Combined Cipher Machine (CCM)** — an adapter that let a Typex and a SIGABA (and, in some accounts,
other allied machines) exchange enciphered traffic by translating between the
two keying protocols under Combined Communications Board key lists, without
either side exposing its machine's internal rotor design. It is the clearest hardware symbol of the
intelligence alliance that Ultra and Magic fed. Details:
[configurations/combined-cipher-machine.md](../configurations/combined-cipher-machine.md).

## Assessment

The Axis never read Typex or SIGABA traffic at the scale — or perhaps at all —
that Enigma traffic was read by the Allies. Both machines traded Enigma's
portability and simplicity for key space and stepping irregularity, and the
wartime traffic volumes they carried (commonwealth command, US diplomatic and
theatre traffic) make them the strongest evidence that the family of rotor
machines could be made operationally secure — if the procedure and the
engineering allowed it.

## Sources

- Wikipedia: *Typex* — <https://en.wikipedia.org/wiki/Typex> (CC BY-SA 4.0)
- Wikipedia: *SIGABA* — <https://en.wikipedia.org/wiki/SIGABA> (CC BY-SA 4.0)
- US Patent 6,175,625 - Safford & Seiler, "Enciphering Machine", filed 15 Dec 1944, issued
  16 Jan 2001 - <https://patents.google.com/patent/US6175625B1/en> (primary; SIGABA bank
  structure and stepping chain)
- CSP 1100(C) - Navy Operating Instructions, Electric Code Machine Mark II, 16 May 1944
  (declassified; primary wartime operating document)
- Crypto Museum - "Electric cipher machine (ECM) Mark II / SIGABA" -
  <https://www.cryptomuseum.com/crypto/usa/sigaba/index.htm>
- NSA Cryptologic Museum / *SIGABA: A History and Statistical Analysis* lineage of published NSA histories (copyright; cited by title only)
- Deavours, Cipher A., and Kruh, Louis, *Machine Cryptography and Modern Cryptanalysis* (Artech House, 1985) (copyright; cited)
- Bletchley Park Trust — <https://www.bletchleypark.org.uk/> (factual reference)
