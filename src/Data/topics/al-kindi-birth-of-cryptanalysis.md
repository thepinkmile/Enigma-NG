# The Birth of Cryptanalysis — Al-Kindī and the Statistical Attack

| Field | Value |
| ------- | ------- |
| What | Topic study: the ninth-century Baghdad polymath al-Kindī and his treatise on extracting obscured correspondence — the first known use of statistical inference against a cipher, the invention of frequency analysis, and the ripple from medieval Baghdad through Renaissance manual-writing to the statistical thinking behind Bletchley Park |
| When | 9th century (exact dating of al-Kindī's life is debated between sources) |
| Where | Baghdad, in the Abbasid caliphate's scholarly milieu |
| Related | [Al-Kindī](../profiles/al-kindi.md), [Al-Kindī applies frequency analysis](../timeline/al-kindi-frequency-analysis-850.md), [The Caesar cipher](../topics/caesar-cipher.md), [Friedrich Kasiski](../profiles/friedrich-kasiski.md) |

## From Code-Makers to Code-Breakers

Ciphers were made long before anyone wrote down how to break them. The
transition from *code-makers* to *code-breakers* — from crafting secrets to
attacking them with method — is usually traced to **Abū Yūsuf Yaʿqūb ibn
Isḥāq al-Kindī**, the Arab polymath of ninth-century Baghdad whose life is
variously dated around the early to late 800s; sources differ on the exact
years, so the honest label is simply "the ninth century". Al-Kindī was one of
the greatest synthesizers of knowledge in the medieval world, translating and
extending Greek science into Arabic, and his interests ran from optics and
music to the arithmetic of decoding.

## The Treatise

Al-Kindī's cryptographic work survives in a treatise usually rendered as
*Risāla fī Istikhrāj al-Kutub al-Muʾammaha* — "On the Extraction of
Letters, or **On Deciphering Obscured Correspondence**". In it he addressed a
problem his contemporaries faced constantly: Arabic was written without short
vowel marks, so ciphered Arabic text lost even the vowels an attacker might
have hoped to exploit. His solution was to attack the *statistics of the
plaintext language* rather than the mechanics of the cipher — counting letter
frequencies in a sample of ciphertext and matching them against the known
frequency profile of Arabic letters. That step, from "the cipher hides the
message" to "the language leaks through the cipher", is the first known use of
statistical inference in cryptanalysis, and it is why al-Kindī's treatise is
credited with the **invention of frequency analysis** and, with it, the birth
of cryptanalysis as a discipline.

![Al-Kindī manuscript page (representative)](../images/al-kindi-manuscript.png)

## A Precursor: Al-Khalīl

Al-Kindī did not appear from nowhere. The early grammarian **al-Khalīl ibn
Aḥmad al-Farāhīdī** had already worked out systematic enumerations of
permutations and combinations in his studies of Arabic cryptography, laying
combinatorial groundwork that al-Kindī's statistical method could stand on.
One supplied the tools of counting; the other pointed them at the enemy's
letters.

## The Ripple Through History

The consequences travelled slowly but they travelled. Renaissance
manual-writers such as **Simonetta** (whose 1474 cipher manual is a landmark of
the tradition) inherited and refined cryptanalytic technique, and the
sixteenth-to-nineteenth-century tradition of examining ciphertext statistics
culminated in the great classical attacks of Kasiski and the others. The same
habit of mind — treating a cipher as a statistical object rather than an
impenetrable mystery — is what the Bletchley Park codebreakers would rely on
again, at industrial scale, in 1939–1945. A Baghdad scholar's insight into
letter frequencies sits, in a straight intellectual line, under the machinery
that helped end the Second World War.

## References

- [1] Wikipedia: *Al-Kindī* — <https://en.wikipedia.org/wiki/Al-Kindi>
- [2] Wikipedia: *Frequency analysis* — <https://en.wikipedia.org/wiki/Frequency_analysis>
- [3] Wikipedia: *Caesar cipher* — <https://en.wikipedia.org/wiki/Caesar_cipher>

## Sources

- Wikipedia: *Al-Kindī* — <https://en.wikipedia.org/wiki/Al-Kindi> (CC BY-SA 4.0)
- Wikipedia: *Frequency analysis* — <https://en.wikipedia.org/wiki/Frequency_analysis> (CC BY-SA 4.0)
- Wikipedia: *Caesar cipher* — <https://en.wikipedia.org/wiki/Caesar_cipher> (CC BY-SA 4.0)
