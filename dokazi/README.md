# Dokazi praktičnog dela master rada

Ogled poredi realizaciju CSV izvoza slobodnih termina uz direktne instrukcije
i uz GitHub Spec Kit. Oba pristupa koriste zajednički početni commit
`991fac0499e5c98ab4897b8e017484a8c47f2c1b` i plan provere CSV-CONTROL-V1.

| Oblast | Dokazi |
| --- | --- |
| Korisnička priča i kriterijumi prihvatanja | [Ručna verzija](02-Korisnicka-prica/02-rucna-verzija.txt.txt), [AI predlog](02-Korisnicka-prica/03-prvi-ai-predlog.txt.txt), [odluke nakon pregleda](02-Korisnicka-prica/04-odluke-nakon-pregleda.txt.txt) |
| Plan sprinta | [Referentni plan](03-Plan-sprinta/02-referentni-plan.txt.txt), [AI predlog](03-Plan-sprinta/03-prvi-ai-plan.txt.txt), [konačna odluka](03-Plan-sprinta/04-odluka-o-planu.txt.txt) |
| Simulirani Scrum događaji | [Daily](04-Scrum-dogadjaji/01-daily-ulaz.txt.txt), [Review](04-Scrum-dogadjaji/04-review-ulaz.txt.txt), [Retro](04-Scrum-dogadjaji/07-retro-ulaz.txt.txt), uz odgovore i provere u istom folderu |
| S2 — Kontrolni skup i priprema | [Opis i SQL skripta](05-Implementacija/00-Zajednicka-priprema/S2-kontrolni-skup.md) |
| S3 — Plan provere i rezultati | [Zajednički plan i rezultati oba pristupa](05-Implementacija/S3-plan-i-rezultati.md) |
| Direktne instrukcije | [Prompt](05-Implementacija/01-Direktne-instrukcije/01-prompt.txt), [izveštaj agenta](05-Implementacija/01-Direktne-instrukcije/02-prvi-izvestaj-codex.txt), [prvi diff](05-Implementacija/01-Direktne-instrukcije/03-prvi-diff.patch) |
| Spec Kit | [Principi](05-Implementacija/02-Spec-Kit/02-constitution.md), [specifikacija](05-Implementacija/02-Spec-Kit/03-spec.md), [korigovani plan](05-Implementacija/02-Spec-Kit/06-korekcije/plan.md), [korigovani zadaci](05-Implementacija/02-Spec-Kit/06-korekcije/tasks.md), [implementacija](05-Implementacija/02-Spec-Kit/07-implement-izvestaj.txt), [ručne provere](05-Implementacija/02-Spec-Kit/11-rucne-provere.txt), [Converge](05-Implementacija/02-Spec-Kit/12-converge-izvestaj.txt) |

Scrum ulazi, odgovori i njihove provere pripadaju simulaciji. Sati u planu
predstavljaju procene i kapacitet simuliranog sprinta. Izveštaji agenta
evidentiraju njegove implementacione i automatizovane provere. Ručne
HTTP/SQL ishode autor je izvršio i potvrdio tamo gde je to zabeleženo.
Sačuvani CSV ili JSON prikazuje sadržaj odgovora. Status HTTP zahteva,
vreme izvršavanja i SQL stanje pripisuju se izvoru koji ih potvrđuje.

## Implementacioni commitovi

- [Direktne instrukcije — `8e36eaf91442991fd2744804e0b5254be7c5a7e5`](https://github.com/petarpuaca/medical-appointment/commit/8e36eaf91442991fd2744804e0b5254be7c5a7e5)
- [Spec Kit — `810e4a563c2792e291788bba425832d25c1508f4`](https://github.com/petarpuaca/medical-appointment/commit/810e4a563c2792e291788bba425832d25c1508f4)

[Spisak izostavljenih i prilagođenih fajlova](OBJAVLJIVANJE.md) opisuje javnu
kopiju. Izveštaji koji navode nepriloženi fajl zadržavaju istorijsku referencu
iz originalne evidencije.
