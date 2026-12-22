# Banburismus — Hut 8's Statistical Breakthrough (1941)

| Field | Value |
| ------- | ------- |
| Who | Alan Turing, Hugh Alexander, Peter Twinn and Hut 8 (Naval Section), Bletchley Park |
| What | Turing invents "banburismus" — a sequential statistical technique using Hollerith punched cards and Banbury sheets to find message *depths* (two messages enciphered on the same daily key) in Naval Enigma traffic — enabling a continuous read of the Kriegsmarine's Enigma from mid-1941, months before the U-110 capture |
| When | Developed spring 1941; naval Enigma (Dolphin/Shark predecessor traffic) read continuously from around June–July 1941 |
| Where | Bletchley Park, Buckinghamshire (51.9975°N, 0.7406°W) — "Banbury" was the hut's cover name, after Banbury cakes |
| Related | [Alan Turing](../profiles/alan-turing.md), [U-110 Capture](u110-capture-1941.md), [M4 "Shark" Blackout](m4-blackout-1942.md) |

## The Depth Problem

Naval Enigma messages were often sent **twice**: once in the operational key, once as a
**re-enciphered copy** ("repeat") on the same daily key for units that had missed the first
transmission. Two messages enciphered on the same key share their rotor settings — and their
*depth*: the number of positions the scrambler had turned before typing began. If a cryptanalyst
could find two messages with the same depth, subtracting them cancelled the rotor wiring entirely
and left a chain of plugboard-and-self differences — the raw material for solving the day's key.

Finding those pairs by inspection was hopeless: the candidate space ran to millions per message.

## Turing's Answer: Sequential Probability

Turing's insight (spring 1941) was to treat depth-finding as a **statistical hypothesis test**.
For any candidate depth, the difference chain shows an excess of "same letter" hits — because a
correct depth aligns two Enigma encipherments of similar plaintext. Turing turned this into a
**sequential probability ratio test**: keep a running score for each candidate depth, add or
subtract evidence for each letter pair, and stop as soon as the evidence crosses a threshold.
The average work per candidate collapses compared to testing every letter of every pair — the
same idea later formalised as sequential analysis.

## The Banbury Sheets and the Hollerith Machinery

The technique was mechanised on **Hollerith punched-card machinery** borrowed from the Census:
"Banbury sheets" carried the running scores, and card-reading machines churned through thousands
of candidate depths per day. The name stuck — the section was "Banbury" after the hut, and the
technique after the treatise Turing wrote on it in secret.

## The Payoff

With banburismus plus crib-dragging, Hut 8 achieved a **continuous read of Naval Enigma** from
around **June–July 1941** — the intelligence that fed convoy re-routing, the Cape Matapan strike
and, eventually, the U-559 crisis of October 1942. When the M4 blackout began in February 1942,
the loss of that read was felt as a national emergency; the techniques Turing's team had built to
get it made the recovery (Shark broken December 1942) possible at all.

Banburismus is a landmark of what we now call **information theory in action**: Turing reduced a
mechanical cipher problem to a statistical inference problem — the intellectual bridge from the
Enigma race to modern cryptanalysis.

## Sources

- Hinsley, F.H. et al. *British Intelligence in the Second World War*, Vol. II (HMSO, 1979)
- Sale, Andrew. *The Secret War Beneath the Sea* (Bloomsbury)
- Turing, Alan. "The Applications of Probability to Cryptography" (1941/1942, unpublished wartime report)
- Wikipedia: <https://en.wikipedia.org/wiki/Banburismus>
