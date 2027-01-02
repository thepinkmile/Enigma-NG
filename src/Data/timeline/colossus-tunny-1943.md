# Colossus and the Lorenz Ciphers (1943–1944)

| Field | Value |
| ------- | ------- |
| Who | Tommy Flowers (Post Office Research Station, Dollis Hill); Max Newman; William Tutte; Bletchley Park Test Head; US Navy analogues (Baker/NATOC context) |
| What | The first programmable electronic digital computer — Colossus — is built to read the Lorenz "Tunny" cipher machine traffic (Hitler's high-command teleprinter links), proving that electronic computation could defeat electromechanical ciphers |
| When | Colossus Mark 1 operational December 1943 (first success at Wanborough, breaking the "Ziggurats" key); Mark 2 in 1944; programme effectively ended by VE-Day |
| Where | Bletchley Park, Buckinghamshire (51.9975°N, 0.7406°W); Post Office Research Station, Dollis Hill, London (51.555°N, 0.2375°W) [corrected 2027-01-01: raw 51.555°N, -0.2375°W] |
| Related | [Bletchley Park Established](bletchley-park-1939.md), [Alan Turing](../profiles/alan-turing.md) (contemporary Hut 8 work), [Ultra Declassified](ultra-declassification-1974.md) |

## The Problem: Tunny

While Bletchley's Hut 8 and Hut 6 fought the Enigma, the Special List Section attacked the
**Lorenz SZ40/SZ42** ("Tunny") teleprinter cipher used for Hitler's most secret communications
with his commanders. Tunny was not a rotor machine: it combined a five-wheel **Wheel** (chaining)
stage with a twelve-wheel **Massey** stream system, producing a key stream of enormous period.
Classical Bombe-style methods could not touch it.

## The Insight: Statistical Cryptanalysis of the Key Stream

**William Tutte** and his team realised that if enough known-plaintext ("cribs") could be aligned
against Tunny ciphertext, the *differences* between plaintext and ciphertext revealed the key
stream's structure directly — a statistical, not mechanical, attack. The bottleneck was labour:
aligning cribs across thousands of characters per message was far beyond hand or electro-mechanical
means at the required speed.

## The Machine

**Tommy Flowers**, a Post Office engineer who had built telephone exchange equipment, argued that
**electronic valves** — not relays — were the only practical technology. Against the scepticism of
establishment figures (including a famous visit from Winston Churchill's scientific adviser that
went badly at first), Flowers built **Colossus Mark 1** at Dollis Hill and installed it at
Bletchley in **December 1943**. It read paper tape, ran Tutte's alignment routines over a hundred
times faster than any human team, and broke the key of the "Ziggurats" messages within days.

Mark 2 (1944) added paper-tape reader speed-ups and grew to 1,600 valves across ten cabinets.
Between them, the two Colossus machines read Tunny traffic for the remainder of the war —
including, it is now believed, messages relating to the V-1 campaign and the Ardennes offensive.

## Secrecy and Legacy

Colossus was so secret that it was not officially acknowledged until **2000** — the 1974 Ultra
declassification deliberately omitted it to protect source. Only two of the ten Mark 2 machines
survive (one at The National Museum of Computing, Bletchley Park). Historians now regard Colossus
as the first **programmable electronic digital computer**, predating Manchester's Baby and
ENIAC in operational effect, and it remains the clearest wartime example of the principle the
whole Enigma-NG project embodies: *the cipher machine race is won by computation, not by the
machine alone*.

## Sources

- Burnley, Ian. *The Secret War* and *Colossus: The Secret Story* (Bloomsbury)
- Sellon, Paul. *The Colossus of Bletchley Park* (Pen & Sword)
- Wikipedia: <https://en.wikipedia.org/wiki/Colossus_computer>, <https://en.wikipedia.org/wiki/Lorenz_cipher>
