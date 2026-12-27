# Tasks: CSV izvoz slobodnih termina

**Ulaz** — [specifikacija](spec.md), [plan](plan.md), [istraživanje](research.md),
[model podataka](data-model.md), [HTTP ugovor](contracts/available-slots-export.md),
[vodič za proveru](quickstart.md) i [projektni principi](../../.specify/memory/constitution.md).

**Oznake** — `[P]` označava zadatke koji mogu teći paralelno nakon zajedničkih
preduslova. `[US1]` označava jedinu korisničku priču, prioritet P1.
Putanje u zadacima su u odnosu na koren repozitorijuma.

## Faza 1 — Priprema

- [X] T001 Dodati zaseban xUnit projekat za .NET 8 u `Backend/MedicalAppointment.Tests/MedicalAppointment.Tests.csproj`, sa EF Core InMemory 8.0.0 i potrebnim referencama na postojeće projekte. Uključiti ga u `Backend/MedicalAppointment.slnx`. Zavisnosti testova pripadaju samo testnom projektu.

## Faza 2 — Preduslov za testove

- [X] T002 U `Backend/MedicalAppointment.Tests/Fixtures/IsolatedDbFixture.cs` pripremiti jedinstvenu memorijsku bazu po slučaju, determinističke podatke i mogućnost ponovnog čitanja iz svežeg konteksta. Testovi direktno sastavljaju potrebne komponente, bez pokretanja aplikacije ili seedera.

## Faza 3 — US1 Preuzimanje slobodnih termina (P1)

**Cilj** — Recepcija preuzima CSV sa slobodnim terminima svih lekara za tražene datume.

**Nezavisna provera** — Nad izolovanim podacima za najmanje dva lekara direktno
pozvati novu akciju i proveriti CSV rezultat, sve rubne slučajeve i obe regresije.
Poređenje redova mora uključiti sadržaj i broj redova bez uslova o redosledu.

### Automatizovani testovi

- [X] T003 [P] [US1] U `Backend/MedicalAppointment.Tests/AvailableSlotsExportActionTests.cs` napisati testove akcije prema [HTTP ugovoru](contracts/available-slots-export.md). Pokriti izostavljanje svakog parametra i oba, prazne vrednosti, nepostojeći datum, pogrešan format, razmake i obrnut period. Proveriti 400 bez datoteke i bez poziva servisa. Za ispravan zahtev proveriti rezultat datoteke, uključujući zahtev za jedan dan.
- [X] T004 [P] [US1] U `Backend/MedicalAppointment.Tests/AvailableSlotsSelectionTests.cs` proveriti servis i stvarni repozitorijum nad InMemory skupom. Pokriti više lekara, zauzete termine, prošlost, jedan dan i više dana, početke neposredno oko obe ponoći, preklapanje preko granica i krajnji datum `9999-12-31`. Proveriti da se pri izvozu ne pokušava upis i da je stanje iz svežeg konteksta isto pre i posle.
- [X] T005 [P] [US1] U `Backend/MedicalAppointment.Tests/AvailableSlotsCsvTests.cs` proveriti CSV bajtove i rezultat preuzimanja kroz saradnju slojeva za popunjen skup, skup bez termina i skup samo sa zauzetim terminima. Proveriti UTF-8, zareze, tačno zaglavlje i tri kolone, invariant format vremena pod drugom kulturom i odsustvo podataka o pacijentima.
- [X] T006 [P] [US1] U `Backend/MedicalAppointment.Tests/AvailableSlotsJsonRegressionTests.cs` proveriti postojeću akciju pregleda termina sa i bez opcionih parametara za lekara i datum. Potvrditi postojeća DTO polja i uključivanje zauzetih termina.
- [X] T007 [P] [US1] U `Backend/MedicalAppointment.Tests/AppointmentCsvRegressionTests.cs` proveriti postojeći izvoz zakazanih pregleda sa sintetičkim podacima. Potvrditi `text/csv`, naziv `appointments.csv`, postojeće zaglavlje i polja, format `O` i postojeće ponašanje za navodnike i zareze.

### Realizacija korisničke priče

- [X] T008 [P] [US1] Dodati namenski asinhroni upit u `Backend/MedicalAppointment.Domain/IRepositories/IAvailabilitySlotRepository.cs` i `Backend/MedicalAppointment.Infrastructure/Repositories/AvailabilitySlotRepository.cs`. Primeniti [model podataka](data-model.md) za `AvailablilitySlot.DoctorId` (svi lekari), `AvailablilitySlot.IsBooked` (samo slobodni) i `AvailablilitySlot.StartTime` (presuda o ulasku u period). Koristiti `AsNoTracking` i postojeći skup termina, bez upisa i bez poziva postojećih metoda za rezervaciju.
- [X] T009 [P] [US1] Proširiti `Backend/MedicalAppointment.Application/ExportCSV/ICsvExporter.cs` i `Backend/MedicalAppointment.Infrastructure/ExportCSV/CsvExporter.cs` namenskom metodom sa postojećim DTO-om. Mapirati [model podataka](data-model.md) za `Red CSV-a.DoctorId`, `Red CSV-a.StartTime` i `Red CSV-a.EndTime` iz odgovarajućih `AvailablilitySlot.DoctorId`, `AvailablilitySlot.StartTime` i `AvailablilitySlot.EndTime`. Koristiti ugovoreni UTF-8 format, invariant prikaz vremena i zaglavlje i pri praznom skupu. Postojeće metode exportera zadržavaju svoje ponašanje.
- [X] T010 [US1] Dodati orkestraciju u `Backend/MedicalAppointment.Application/IServices/IDoctorService.cs` i `Backend/MedicalAppointment.Application/Services/DoctorService.cs`. Iz proverenih `Period zahteva.startDate` i `Period zahteva.endDate` prema [modelu podataka](data-model.md) izračunati UTC granice, uključujući maksimalan datum prema [planu](plan.md). Pozvati namenski upit, mapirati postojeći DTO i pozvati exporter. SQL vremena tretirati kao UTC bez lokalne konverzije i bez filtera prema sadašnjem trenutku.
- [X] T011 [US1] U `Backend/MedicalAppointment.Api/Controllers/DoctorController.cs` dodati GET akciju iz [HTTP ugovora](contracts/available-slots-export.md). Eksplicitno proveriti obaveznost, tačan format i redosled `Period zahteva.startDate` i `Period zahteva.endDate` prema [modelu podataka](data-model.md), zatim vratiti ugovoreni 400 ili datoteku. Zadržati postojeću JSON akciju i globalno MVC podešavanje.

## Faza 4 — Završne provere

### Build i izolovani automatizovani testovi

- [X] T012 Pokrenuti završni `dotnet build 'Backend/MedicalAppointment.slnx'` prema `specs/001-export-available-slots/quickstart.md`. Evidentirati izlazni kod i stvarni ishod builda.
- [X] T013 Pokrenuti `dotnet test 'Backend/MedicalAppointment.Tests/MedicalAppointment.Tests.csproj'` za sve automatizovane testove, uključujući ponovno izvršavanje T006 i T007, i evidentirati broj izvršenih, uspešnih, neuspešnih i preskočenih testova. Potvrditi da izvršavanje koristi samo izolovane memorijske fixture-e.

### Kasnija ručna HTTP/SQL provera

- [X] T014 U kasnijoj ručnoj proveri koristiti `Backend/MedicalAppointment.Api/Program.cs` i `specs/001-export-available-slots/quickstart.md` za P1–P12 iz zajedničkog plana CSV-CONTROL-V1 nad postojećim skupom u `MedicalAppointment_Master_Baseline`. Pre starta proveriti cilj konekcije i uslove postojećeg seedera. Čitanjem evidentirati šest termina i povezano zakazivanje pre starta i ponovo posle zahteva. Ako startup zahteva upis ili se rad bez upisa ne može potvrditi, stati i evidentirati proveru kao neizvršenu. Koristiti postojeće podatke i šemu bez generisanja, migracija ili izmena. Evidentirati ishode stvarnog HTTP/SQL toka i slučajeve koje postojeći skup ne može potvrditi. **Evidencija** — Ručne provere P1–P12 i završnu SQL proveru izvršio je i potvrdio korisnik. Ishodi i dostupni prilozi su navedeni u 11-rucne-provere.txt.

### Evidencija

- [X] T015 Prema `.specify/memory/constitution.md` i `specs/001-export-available-slots/quickstart.md` u završnom izveštaju realizacije odvojeno navesti build, automatizovane testove i ručnu HTTP/SQL proveru. Za izvršeno navesti komande i rezultate. Ako T014 još nije sproveden, navesti ga kao neizvršen sa razlogom i dopuniti izveštaj kada se izvrši.

## Zavisnosti i redosled

- T001 → T002. T003–T007 mogu se pisati paralelno, u odvojenim fajlovima.
  Početne regresije T006 i T007 izvršiti nad neizmenjenim aplikacionim kodom
  pre uključivanja T003–T005 koda koji još ne može da se kompajlira. Potom
  uključiti nove testove i zasebno evidentirati očekivani neuspeh pre
  implementacije, uključujući pad kompilacije ako metode još ne postoje.
  Završni T013 ponavlja sve automatizovane testove, uključujući obe regresije.
- Posle pripreme testova, T008 i T009 mogu teći paralelno. T010 zavisi od oba,
  a T011 od završenog servisa T010.
- T011 → T012 → T013. T014 je kasnija ručna provera nakon uspešnog builda i
  automatizovanih testova i zavisi od bezbednog pristupa kontrolnoj bazi.
- T015 sledi T012 i T013. Ako se T014 izvrši kasnije, njegov stvarni ishod se
  naknadno beleži. Postoji jedna priča i nema zavisnosti od drugih priča.

## Paralelni primer — US1

Posle T002, T003–T007 mogu se pisati paralelno jer imaju različite testne
fajlove, koriste zaključeni ugovor i ne dele stanje memorijske baze.
T008 i T009 diraju različite interfejse i implementacije. Oba moraju biti
gotova pre povezivanja u servisu.

## Strategija realizacije

MVP je US1 u punom odobrenom obimu. Najpre pripremiti izolovane testove,
zatim realizovati upit i exporter, povezati ih u servisu i dodati API akciju.
Potvrditi priču i regresije buildom i automatizovanim testovima. Ručnu proveru
voditi zasebno prema raspoloživosti bezbednog pristupa kontrolnoj bazi.

## Pokrivenost zahteva

| Zahtev | Zadaci |
| --- | --- |
| FR-001 | T003, T010, T011, T014 |
| FR-002 | T004, T008, T014 |
| FR-003 | T004, T008, T010, T014 |
| FR-004 | T003, T005, T009, T011, T014 |
| FR-005 | T003, T011, T014 |
| FR-006 | T004, T005, T008, T009, T010, T014 |
| FR-007 | T006, T007, T014 |
| FR-008 | T001, T002, T003, T004, T005, T006, T007, T013 |
