# The Caesar Cipher — The Oldest Trick in the Book

| Field | Value |
| ------- | ------- |
| What | Topic study: the substitution cipher named for Julius Caesar — what the ancient sources actually say (and how the popular "shift of three" is a simplification), the mirror-image Atbash variant, why monoalphabetic ciphers fall to frequency analysis, and the cipher's surprising afterlife in ROT13 and inside Vigenère |
| When | c. 50 BC (Caesar's private correspondence); the technique's history runs to the present |
| Where | Ancient Rome; the method spread across the Mediterranean and beyond |
| Related | [Julius Caesar](../profiles/julius-caesar.md), [Caesar's cipher](../timeline/caesar-cipher-50bc.md), [The birth of cryptanalysis](../topics/al-kindi-birth-of-cryptanalysis.md), [Blaise de Vigenère](../profiles/blaise-de-vigenere.md) |

## A Cipher for Private Correspondence

The substitution cipher that bears Julius Caesar's name is, as far as the
surviving record shows, one of the oldest described ciphers in Western history.
Caesar used it — with a modification of the Latin alphabet — for private
correspondence with officials in Rome. The cipher's defining idea is simple:
replace each letter of the plaintext with another letter according to a fixed
rule, so that a message readable to the sender becomes gibberish to everyone
else. What looks naive today was, in a world of seals and couriers, a practical
way to keep letters confidential in transit.

## What the Sources Actually Say

The classical citation is Suetonius, *Life of Caesar* 56, which reports that
Augustus used a cipher of this kind — but with a rightward shift of one letter
and no wraparound, so that a Z at the end of the alphabet became AA rather
than starting again at A. Suetonius's account of *Caesar's* own usage describes
a shift in which the last four letters of the alphabet were moved to the front
for quick notes — the popular "shift of three" is a later simplification, so it
is worth phrasing the history carefully. Aulus Gellius, writing later, refers
to Caesar's remarks on his own letters surviving in the lost treatise on
Caesar's epistles by the grammarian Probus — evidence that the cipher was
attributed to Caesar in antiquity even before the texts we hold.

## Atbash: The Mirror Variant

Not every ancient substitution used a shift. **Atbash**, used with the Hebrew
alphabet, reverses it: the first letter takes the place of the last, the second
of the second-to-last, and so on. No key is needed at all — the rule is the
mirror itself — which shows that the essential idea is not the shift but the
fixed one-to-one remapping of letters.

![Portrait of Julius Caesar (representative)](../images/julius-caesar.jpg)

## Why It Falls: Frequency Analysis

The Caesar cipher is **monoalphabetic**: one plaintext letter always becomes
the same ciphertext letter. That makes letter frequencies in the ciphertext
match those of the plaintext language, and a solver who knows the language can
recover the mapping by counting. This weakness was not exploited in practice
until the ninth century, when al-Kindī founded the statistical attack we now
call frequency analysis — the subject of the companion topic
[The birth of cryptanalysis](../topics/al-kindi-birth-of-cryptanalysis.md).

## An Afterlife in Everyday Ciphers

The idea never died. **ROT13** — rotate every letter thirteen places — is the
Caesar cipher's direct descendant and survives as an internet-era spoiler
convention. And in the sixteenth century Blaise de Vigenère embedded simple
alphabet substitutions inside a polyalphabetic scheme, so the Caesar cipher
lives on as a component of far stronger systems, and as the standard first
lesson in every cryptography course.

## References

- [1] Wikipedia: *Caesar cipher* — <https://en.wikipedia.org/wiki/Caesar_cipher>
- [2] Wikipedia: *Atbash* — <https://en.wikipedia.org/wiki/Atbash>
- [3] Wikipedia: *Frequency analysis* — <https://en.wikipedia.org/wiki/Frequency_analysis>

## Sources

- Wikipedia: *Caesar cipher* — <https://en.wikipedia.org/wiki/Caesar_cipher> (CC BY-SA 4.0)
- Wikipedia: *Atbash* — <https://en.wikipedia.org/wiki/Atbash> (CC BY-SA 4.0)
- Wikipedia: *Frequency analysis* — <https://en.wikipedia.org/wiki/Frequency_analysis> (CC BY-SA 4.0)
- Suetonius, *The Twelve Caesars* (*Life of Caesar* 56) — ancient text, public domain, cited
- Aulus Gellius, *Attic Nights* — ancient text, public domain, cited via reference 1
