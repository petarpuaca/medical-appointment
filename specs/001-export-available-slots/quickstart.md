# Vodič za proveru nakon implementacije

## Izolovani automatizovani testovi

Potreban je .NET 8 runtime i SDK koji podržava postojeći `.slnx`.
Iz korena repozitorijuma pokrenuti sledeće nakon dodavanja predloženog projekta:

```powershell
dotnet build 'Backend/MedicalAppointment.slnx'
dotnet test 'Backend/MedicalAppointment.Tests/MedicalAppointment.Tests.csproj'
```

Testovi koriste zasebnu memorijsku bazu po slučaju i kontrolisane podatke.
Ne pokreću `Program.cs` ni seeder. Očekuje se uspeh scenarija iz [plana](plan.md),
uz zasebnu evidenciju ishoda builda i broja prošlih i neuspešnih testova.

## Kasnija ručna provera kroz HTTP i SQL Server

Za ogled koristiti postojeću bazu `MedicalAppointment_Master_Baseline` i već
pripremljeni kontrolni skup iz zajedničkog plana `02-plan-provere-csv.txt`
(CSV-CONTROL-V1). Koraci se izvršavaju redom. Dva pristupa ne pokretati
istovremeno na istom portu. Očekivanja ispod predstavljaju plan provere.

### Preduslovi i evidencija kontrolnog skupa

1. Pre pokretanja API-ja proveriti efektivnu konekciju procesa, uključujući
   server/instancu i katalog `MedicalAppointment_Master_Baseline`. Proveriti
   da razvojni profil ne preusmerava konekciju. Koristiti postojeći pristup
   i izvršavati samo čitanja pri proveri kontrolnih podataka.
2. Čitanjem proveriti uslove pod kojima postojeći startup seeder pokušava
   upis. Ako startup zahteva upis ili se ne može potvrditi da će proći bez
   upisa, stati pre pokretanja i evidentirati ručnu proveru kao neizvršenu.
   Koristiti postojeću šemu i podatke bez migracija, pripreme nove baze,
   ponovnog izvršavanja SQL skripte ili generisanja podataka.
3. Pre starta aplikacije evidentirati istih šest termina i povezano
   zakazivanje. Za termine zabeležiti identitet, lekara, početak, kraj i
   zauzetost. Nakon ručnih zahteva ponoviti isto čitanje i uporediti stanje
   sa zapisom pre starta. Ako kontrolni skup nedostaje ili odstupa od plana,
   evidentirati odstupanje i pogođene provere. Podaci se ne popravljaju.
4. Za P12 sačuvati HTTP status i tip datoteke izvoza zakazanih pregleda na
   početnom kodu pre izmene i posle izmene. Ako početni dokaz nije dostupan,
   evidentirati koji deo poređenja nije izvršen.

Kontrolni lekar je `71000000-0000-0000-0000-000000000001`. Vremena su UTC.

| Termin | Početak | Kraj | IsBooked |
| --- | --- | --- | --- |
| T1 | 2027-06-14 23:30 | 2027-06-15 00:00 | false |
| T2 | 2027-06-15 00:00 | 2027-06-15 00:30 | false |
| T3 | 2027-06-15 09:00 | 2027-06-15 09:30 | false |
| T4 | 2027-06-15 09:30 | 2027-06-15 10:00 | true, ima zakazivanje |
| T5 | 2027-06-16 23:30 | 2027-06-17 00:00 | false |
| T6 | 2027-06-17 00:00 | 2027-06-17 00:30 | false |

### HTTP i SQL provere P1–P12

Po ispunjenju preduslova pokrenuti API sa potvrđenom konekcijom u tom
procesu. Za profil `https` iz korena repozitorijuma važi:

```powershell
dotnet run --project 'Backend/MedicalAppointment.Api/MedicalAppointment.Api.csproj' --launch-profile https
```

Koristiti HTTPS adresu prijavljenu pri startu i pouzdan razvojni sertifikat.
P1–P10 koriste `GET /api/Doctor/available-slots/export`. Za P1–P4 porediti
ceo skup redova bez uslova o redosledu ili filtriranja po lekaru.

| Provera | Zahtev ili pregled | Očekivani ishod |
| --- | --- | --- |
| P1 | `startDate=2027-06-15&endDate=2027-06-16` | 200, tačno T2, T3 i T5 (3 reda). |
| P2 | `startDate=2027-06-15&endDate=2027-06-15` | 200, tačno T2 i T3 (2 reda). |
| P3 | `startDate=2027-06-16&endDate=2027-06-16` | 200, tačno T5 (1 red). |
| P4 | `startDate=2027-06-18&endDate=2027-06-18` | 200, samo zaglavlje (0 redova). |
| P5 | `startDate=2027-06-16&endDate=2027-06-15` | 400, bez CSV-a. |
| P6 | Samo `endDate=2027-06-16` | 400, bez CSV-a. |
| P7 | Samo `startDate=2027-06-15` | 400, bez CSV-a. |
| P8 | Bez oba datuma | 400, bez CSV-a. |
| P9 | Pregled CSV-a iz P1 | UTF-8, zarez, `DoctorId,StartTime,EndTime`, vremena `yyyy-MM-ddTHH:mm:ss` po UTC konvenciji, bez podataka o pacijentu. |
| P10 | Ponoviti P1 i uporediti SQL evidenciju | Isti skup. Šest kontrolnih termina i povezano zakazivanje ostaju nepromenjeni. |
| P11 | `GET /api/Doctor/available-slots?doctorId=71000000-0000-0000-0000-000000000001&date=2027-06-15` | Postojeći JSON pregled vraća T2, T3 i T4, sa `IsBooked=true` na T4. |
| P12 | `GET /api/Appointment/export` pre i posle izmene | 200 i CSV u oba slučaja. |

Primer P1 za profil na portu 7001:

```powershell
curl.exe -sS -D - 'https://localhost:7001/api/Doctor/available-slots/export?startDate=2027-06-15&endDate=2027-06-16'
```

Za P1–P12 sačuvati prvi i konačni rezultat, komande, odstupanja, razloge i
obim dorade ako je bilo korekcija. Status svake provere evidentirati
zasebno. Za neizvršene provere, uključujući rubne slučajeve koje postojeći
skup ne pokriva, navesti razlog. Ishode ove faze evidentirati odvojeno od
builda i izolovanih automatizovanih testova.
