# SIGABA (ECM Mark II / CSP-889)

| Field | Value |
| ------- | ------- |
| Who | Designed by William F. Friedman (US Army SIS) and Frank B. Rowlett (SIGGOO stepping); developed into the Navy ECM Mark II by Commander Laurance F. Safford and Commander Donald W. Seiler (US Navy OP-20-G) |
| What | American 15-rotor electromechanical cipher machine; considered the most secure cipher machine of WWII; used for all US high-command communications including Roosevelt-Churchill traffic; **never broken by any Axis power** |
| When | Designed 1935-1940; operational 1941-1959; patent US 6,175,625 filed 15 December 1944, issued 16 January 2001 |
| Where | Designed: US Army Signal Intelligence Service, Arlington Hall, Virginia, USA (38.8799°N, 77.1142°W); Navy development: OP-20-G, Washington DC (38.9383°N, 77.0868°W); deployed worldwide with US forces |
| Related | [TypeX](typex.md), [Combined Cipher Machine](combined-cipher-machine.md), [William Friedman](../profiles/william-friedman.md), [Frank Rowlett](../profiles/frank-rowlett.md), [SIGABA enters service 1941](../timeline/sigaba-enters-service-1941.md) |

> **✔ Verified 2027-01-01** - the mechanical and electrical description below was verified
> against US Patent 6,175,625 (Safford & Seiler) and the declassified CSP 1100(C) Navy Operating
> Instructions (16 May 1944), with three convergent open-source implementations as corroboration.
> Items marked UNVERIFIED could not be checked against primary sources. See `## Sources`.

## Overview

SIGABA (a cover name; official designations: **ECM Mark II** [Navy, CSP-888/CSP-889],
**CSP-2900** [Army variant]) was the American strategic cipher machine of WWII. It used
**15 rotors in three banks of five**, with a fully independent electrical control network
actuating the cipher rotors - dramatically more complex than Enigma or TypeX, and unbroken by
any Axis cryptanalytic service during the war.

SIGABA is the only major WWII cipher machine for which **no wartime break is recorded**,
confirmed by post-war TICOM interrogations of German and Japanese cryptanalysts.

## Design and Architecture (verified)

### The Three Rotor Banks

SIGABA used **15 rotors** arranged in three banks of five
(VERIFIED - patent; CSP 1100(C); Crypto Museum):

| Bank | Count | Contacts per face | Steps during a message? | Role |
| --- | --- | --- | --- | --- |
| Control ("stepping maze") | 5 | 26 | Yes - fixed cam cascade | Scrambles a 4-wire live control input into a pseudo-random stepping pattern |
| Index | 5 | **10** | **No** - set manually, never steps | Routes the control outputs into five magnet leads |
| Cipher ("alphabet maze") | 5 | 26 | Yes - any 1 to 4 of 5 per keystroke | The only bank in the message path; performs the encipherment |

The rotor **structure** is public (contact counts, interchangeability, "random" internal
wiring); the actual **wiring patterns were never publicly released** - only the structure is
known (VERIFIED - patent framing; absence across Crypto Museum and Wikipedia).

### The Stepping Control Chain

On every keystroke, an electrically independent chain computes which cipher rotors step
(VERIFIED - patent; CSP 1100(C) sections 203(d)-(e)):

1. **Four constant live wires** inject current into four of the 26 control-bank input paths
   (CSP-889 fixed signals historically labelled **F, G, H, I**; CSP-2900 uses six).
2. The four paths traverse the five 26-contact control wheels; the bank's 26 output paths are
   **hardwired into 9 leads** (the 26-to-9 grouping), which feed **9 of the 10 index-bank input
   paths**.
3. The stationary 10-contact index wheels re-route those signals; their **10 outputs are paired
   into 5 magnet leads** - pairs {0,9}, {1,2}, {3,4}, {5,6}, {7,8}.
4. Each lead drives **one of five stepping magnets**, so **any 1 to 4 of the 5 cipher rotors
   advance exactly one step per keystroke** - never zero, never all five. The CSP 1100(C)
   records that the index maze assigns five stepping ratios to the code wheels in 120 (= 5!)
   possible ways.

The message signal never enters this chain: it passes **one way through the cipher bank only**
(no reflector), and output is printed on **paper tape** - SIGABA has **no lampboard**. Encipher
and decipher are selected by a **26-pole mode switch** (Off, Plain, Reset, Encipher, Decipher)
that reverses which end of the maze the keyboard and printer connect to.

### The Control-Bank Cam Cascade

The control wheels step themselves by a fixed mechanical cascade (VERIFIED - patent "boss 122"
text; CSP 1100(C) section 203(d)(2)): the **centre wheel (3)** steps every keystroke; a cam
contact steps **wheel 4**; when wheels 3 and 4 are both at their contact, **wheel 2** steps -
"meterwise" operation, wheel 3 fast / 4 medium / 2 slow. **Wheels 1 and 5 never step during a
message.** This is the only fixed-speed portion of SIGABA stepping; the cipher-bank stepping it
drives is dynamic.

### Why This Architecture Was Unbreakable (1940s cryptanalysis)

Enigma's weakness was regular, predictable stepping. SIGABA's control chain made cipher-rotor
motion **pseudo-random with no exploitable period** at 1940s scale:

- No two successive keypresses had a predictable relationship (1-4 of 5 rotors step, selected by
  a live 4-wire cascade through two further rotor banks).
- There was no message indicator procedure leaking daily key information.
- With 1940s technology, the effective keyspace was unattackable; modern analysis (Lasry,
  *Cryptologia* 2023, cited via Crypto Museum - the paper itself UNVERIFIED from the research
  environment) shows SIGABA falls to meet-in-the-middle attacks only with contemporary computing.

## CSP-889 vs CSP-2900

The only significant production variant (VERIFIED - open-source implementation constants):
CSP-2900 uses **6 injection lines** instead of 4, a different control-to-index wiring, and
**alternating step direction** per cipher rotor - but keeps the same five stepping magnets and
paired output structure.

## Physical Description

- **Size**: desktop unit, larger and heavier than Enigma
- **Input**: typewriter keyboard
- **Output**: printed paper tape (like TypeX; no lampboard)
- **Rotors**: cipher and control wheels 26 contacts per face; index wheels 10 contacts per face
- **Weight**: approximately 50 lbs (23 kg)

The machine required **two operators** for optimal use - one to type, one to manage the tape.

## Operational Security Protocols

SIGABA machines were handled under strict protocols:

- Each machine was serialised and its location tracked continuously
- In the event of imminent capture, operators were required to **destroy the machine** -
  dedicated thermite charges were provided
- Rotors and key settings were distributed separately from machines under armed guard
- No SIGABA machine was **ever captured intact by Axis forces** during WWII - a record that
  contributed to the traffic remaining secure

## Roosevelt-Churchill Communications

SIGABA was used for the most sensitive Allied communications, including:

- **Roosevelt-Churchill transatlantic traffic** (alongside the separate SIGSALY voice
  encryption system for telephone)
- **Eisenhower's SHAEF headquarters** communications
- All US Joint Chiefs of Staff traffic
- Combined Allied command communications (via the CCM adapter with British TypeX)

## Post-War and Retirement

SIGABA remained in US service well into the **Cold War era**, with final retirement in **1959**,
replaced by the KL-7 (AFSAM-7). Its operating principles were not declassified until **2000**;
the patent issued **16 January 2001** - 57 years after filing. The rotor **wiring patterns**
remain unpublished; only the machine's structure is documented.

Surviving machines are held at:

- **National Cryptologic Museum**, Fort Meade, Maryland, USA
- **National Security Agency** (not publicly displayed)

## Sources

Mechanical/electrical claims above carry the following citations (ContentReference-compatible):

- US Patent 6,175,625 - Safford & Seiler, "Enciphering Machine", filed 15 Dec 1944, issued
  16 Jan 2001 - <https://patents.google.com/patent/US6175625B1/en>
  (primary: bank structure, 4 live wires, 26-to-9 grouping, five stepping magnets, cam cascade,
  mode switch, reset circuit)
- CSP 1100(C) - Navy Operating Instructions, Electric Code Machine Mark II, 16 May 1944
  (declassified; primary wartime operating document: sections 203(c)-(e), 204)
- Crypto Museum - "Electric cipher machine (ECM) Mark II / SIGABA" -
  <https://www.cryptomuseum.com/crypto/usa/sigaba/index.htm> (bank contacts, tape output, CCM
  variants, literature list)
- Wikipedia - "SIGABA" - <https://en.wikipedia.org/wiki/SIGABA> (CC BY-SA 4.0; secondary,
  cross-checked against the patent)
- Pekelney, R., ECMApp.java (1996) - CONTROL_INDEX_889 / INDEX_MAG tables, CSP-889/2900
  constants (open-source corroboration)
- Lasry, G. & Bouchaudy, sigabajf (2024) - CTRL_INDX / IDX_TO_AVC / INJECTION / AVC_DIRECT /
  avance_ctrl (open-source corroboration)
- hckme4/SigabaMK2 - C implementation; F/G/H/I fixed inputs; 1-4-of-5 cipher rotor stepping
  (open-source corroboration)
- Rowlett, Frank B. *The Story of Magic* (Aegean Park Press, 1998) - SIGGOO history (cited)
- Budiansky, Stephen. *Battle of Wits* (Free Press, 2000) - operational history (cited)
- Mucklow, Timothy J., "The SIGABA/ECM II Cipher Machine: A Beautiful Idea", NSA CCH, 2015 -
  **UNVERIFIED** (not directly readable from the research environment; cited via Crypto Museum)
- Lasry, "A Practical Meet-in-the-Middle Attack on SIGABA", Cryptologia 47(1), 2023 -
  **UNVERIFIED** (cited via Crypto Museum)
