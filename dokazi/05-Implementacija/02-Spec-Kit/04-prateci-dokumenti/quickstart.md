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

## Stvarni HTTP i SQL Server

Pripremiti namensku jednokratnu SQL Server bazu sa postojećom šemom i
kontrolisanim testnim zapisima. Proveriti server i naziv baze pre starta.
Aplikacija pri pokretanju poziva postojeći seeder, pa se snimak stanja za
poređenje pravi **posle** starta i pripreme fixture-a, pre slanja zahteva.
Konekcija mora biti zadana samo u procesu provere. Ne koristiti konekciju
zajedničke lokalne baze, čak ni za kratku proveru.

```powershell
# U ovoj sesiji postaviti ConnectionStrings__MedicalAppointmentDB na namensku bazu.
if (-not $env:ConnectionStrings__MedicalAppointmentDB) { throw 'Nedostaje namenska SQL konekcija' }
dotnet run --project 'Backend/MedicalAppointment.Api/MedicalAppointment.Api.csproj' --launch-profile https
```

U drugoj sesiji koristiti HTTPS adresu prijavljenu pri pokretanju i pouzdan
razvojni sertifikat. Primeri za profil na portu 7001:

```powershell
curl.exe -sS -D - 'https://localhost:7001/api/Doctor/available-slots/export?startDate=2026-12-10&endDate=2026-12-11'
curl.exe -sS -D - 'https://localhost:7001/api/Doctor/available-slots/export?startDate=2026-12-10'
curl.exe -sS -D - 'https://localhost:7001/api/Doctor/available-slots?date=2026-12-10'
curl.exe -sS -D - 'https://localhost:7001/api/Appointment/export'
```

Prvi odgovor mora biti 200 sa CSV zaglavljima i očekivanim redovima.
Ponoviti za prazan period i tačne granice sa pripremljenim datumima.
Drugi odgovor mora biti 400 bez CSV-a. JSON pregled i CSV zakazanih
pregleda uporediti sa utvrđenim ponašanjem na istim podacima. Koristiti
isključivo sintetičke podatke u tim proverama. Za SQL Server proveriti
izvršenje upita, vrednosti na obe granice `datetime2` i isto stanje zapisa
pre i posle zahteva, uz log komandi da se potvrdi izostanak upisa.

Sačuvati komande i stvarne ishode. Kada nije dostupan bezbedan namenski SQL
Server, HTTP/SQL proveru evidentirati kao neizvršenu.
