# The Long Arc — From One-Time Pads to Public Key

| Field | Value |
| ------- | ------- |
| What | Topic study: what came after Enigma — the one-time pad from Miller and Vernam through Mauborgne's random tape and Shannon's perfect secrecy, the Diffie–Hellman and RSA invention of public-key cryptography (with GCHQ's secret prior art), the rotor machine's stubborn afterlife in Soviet Fialka machines, and the Enigma lesson that the machine was sound but the system was not |
| When | 1882–1977 (with rotor successors to the 20th century) |
| Where | United States; United Kingdom; Soviet Union |
| Related | [Enigma in operational use](../topics/enigma-in-operational-use.md), [Enigma I (Wehrmacht)](../configurations/enigma-i-Wehrmacht.md), [William Friedman](../profiles/william-friedman.md), [The race to the rotor machine](../topics/the-race-to-the-rotor-machine.md) |

## Act One: The One-Time Pad

The theoretically perfect cipher predates the war it would vindicate.
**Frank Miller** described an unbreakable "telegraphic cipher code" in **1882**,
and **Gilbert Vernam** of AT&T re-invented the idea in **1917**: a teleprinter
system in which the plaintext was combined with a key by exclusive-OR, taking
**US Patent 1,310,719 on 22 July 1919**. What made Vernam's scheme more than a
curiosity was **Joseph Mauborgne's** insight that the key must be a **completely
random** tape, used once and destroyed — remove any pattern in the key and the
system breaks. The pad's unbreakability was proved by **Claude Shannon in 1941**
in a classified report (published only after the war): with a random, single-use
key as long as the message, the ciphertext leaks nothing — **perfect secrecy**.
The price is brutal in practice: keys must be generated randomly, distributed
safely, and never reused, which is why the pad served diplomatic and
espionage links rather than armies.

## Act Two: Public Key, or Locks with No Key

The deeper problem — how strangers can agree a secret over an open channel —
was solved in **1976** by **Whitfield Diffie and Martin Hellman**, whose
paper introduced public-key exchange; **Ralph Merkle's** "puzzles" (1978) gave
the field its name and a competing scheme. The idea had a classified earlier
life: **GCHQ's James Ellis, Clifford Cocks and Malcolm Williamson** had
developed equivalent concepts from **1969**, revealed only in **1997**.
Independently, **RSA** — Rivest, Shamir and Adleman — published its system in
**1977**, building on a secret equivalent Clifford Cocks had found in 1973 at
GCHQ. Public key ended the millennia-old requirement to share a secret before
sharing anything else, and underpins essentially all modern encryption.

## Act Three: The Rotors Lived On

Rotor machines did not retire with the Enigma. The Soviet Union built the
**Fialka (M-125)** family — a ten-rotor machine so trusted that it stayed
secret until around **2005**, decades after its users abandoned it. The
Hagelin lineage carried the stepping principle through commercial and military
machines for half a century, and Germany's own late-war work continued in
stepping machines such as the Siemens and Halske T52. Mechanical ciphers, in
short, had a long second act.

## The Lesson: The Machine Was Sound; the System Was Not

Enigma's engineers built a machine whose mathematics held up. What defeated it
was procedure: **repeated key settings**, message "depths" — blocks of the
same message sent under different settings at different stations — and human
shortcuts around the rules. The codebreakers at Bletchley and Warsaw exploited
*procedure*, not hardware. Every generation since has drawn the same moral:
a strong algorithm run through weak habits is a broken cipher, and the habit —
the system around the machine — is where security is won or lost.

## References

- [1] Wikipedia: *One-time pad* — <https://en.wikipedia.org/wiki/One-time_pad>
- [2] Wikipedia: *Diffie–Hellman key exchange* — <https://en.wikipedia.org/wiki/Diffie%E2%80%93Hellman_key_exchange>
- [3] Wikipedia: *RSA (cryptosystem)* — <https://en.wikipedia.org/wiki/RSA_(cryptosystem)>
- [4] Wikipedia: *Fialka (cipher machine)* — <https://en.wikipedia.org/wiki/Fialka>
- [5] Wikipedia: *Siemens and Halske T52* — <https://en.wikipedia.org/wiki/Siemens_and_Halske_T52>

## Sources

- Wikipedia: *One-time pad* — <https://en.wikipedia.org/wiki/One-time_pad> (CC BY-SA 4.0)
- Wikipedia: *Diffie–Hellman key exchange* — <https://en.wikipedia.org/wiki/Diffie%E2%80%93Hellman_key_exchange> (CC BY-SA 4.0)
- Wikipedia: *RSA (cryptosystem)* — <https://en.wikipedia.org/wiki/RSA_(cryptosystem)> (CC BY-SA 4.0)
- Wikipedia: *Fialka (cipher machine)* — <https://en.wikipedia.org/wiki/Fialka> (CC BY-SA 4.0)
- Wikipedia: *Siemens and Halske T52* — <https://en.wikipedia.org/wiki/Siemens_and_Halske_T52> (CC BY-SA 4.0)
- US Patent 1,310,719 (1919) — public-domain patent text, searchable via <https://patents.google.com/>
