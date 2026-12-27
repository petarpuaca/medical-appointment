# S3 — Plan provere i rezultati obe implementacije

[Zajednički plan CSV-CONTROL-V1](00-Zajednicka-priprema/02-plan-provere-csv.txt)
definiše P1–P12 i očekivane ishode. [Kontrolni skup i priprema](00-Zajednicka-priprema/S2-kontrolni-skup.md)
objašnjavaju podatke na kojima se provere zasnivaju.

| Pristup | Automatizovana provera prema izveštaju agenta | Ručni nalazi i dostupni prilozi |
| --- | --- | --- |
| Direktne instrukcije | [Izveštaj agenta](01-Direktne-instrukcije/02-prvi-izvestaj-codex.txt) beleži uspešan završni build i 11 uspešnih izolovanih testova, kao i neuspešna pokretanja. | Sačuvani odgovori [P1](01-Direktne-instrukcije/05-P1-available-slots.csv), [P2](01-Direktne-instrukcije/P2.csv), [P3](01-Direktne-instrukcije/P3.csv), [P4](01-Direktne-instrukcije/P4.csv) i [P11](01-Direktne-instrukcije/P11%20Json.json). P10 je sačuvan kao kopija istog sadržaja u izvornim dokazima. |
| Spec Kit | [Izveštaj agenta](02-Spec-Kit/07-implement-izvestaj.txt) beleži uspešan build, početne regresije i 21 uspešan izolovani test, uz neuspešna pokretanja i upozorenja. | [Izveštaj P1–P12](02-Spec-Kit/11-rucne-provere.txt) beleži ručno izvršavanje i potvrdu autora, uključujući završnu SQL proveru. Sačuvani su, između ostalog, [CSV za P1](02-Spec-Kit/P1-available-slots.csv) i [JSON za P11](02-Spec-Kit/P11-odgovor.json.json). |

CSV i JSON prilozi opisuju sadržaj odgovora. Za direktne instrukcije u
dostupnoj evidenciji nema zbirnog izveštaja sa svim ishodima P1–P12.
Za Spec Kit izveštaj razlikuje priloge od potvrde autora. Spisak izostavljenih
priloga i razlozi su u [evidenciji javne kopije](../OBJAVLJIVANJE.md).
