# Istraživanje tehničkog pristupa

| Odluka | Razlog | Razmotrena alternativa |
| --- | --- | --- |
| Dodati akciju u DoctorController i orkestraciju u DoctorService | Ovaj servis već koristi IAvailabilitySlotRepository i ICsvExporter. Globalni automatski odgovor za nevažeći ModelState je isključen, pa akcija eksplicitno proverava datume. | Novi kontroler, novi servis ili promena globalne validacije doneli bi širi zahvat. |
| Namenski upit u AvailabilitySlotRepository | JSON upit prihvata opcionog lekara i datum i vraća i zauzete termine. Metoda za rezervisanje traži konkretnog lekara i ograničava EndTime. | Nadogradnja bilo kog postojećeg upita rizikuje promenu semantike njegovih pozivalaca. |
| Namenska metoda u CsvExporter | Postojeća klasa vrši generisanje UTF-8 CSV-a. CSV zakazanih pregleda sadrži podatke pacijenta i koristi O format. | Preslikavanje zakazanih pregleda u slobodne termine vezalo bi različite ugovore. |
| InMemory za brze izolovane provere, SQL Server za verifikaciju providera | Direktni testovi pokrivaju poslovni tok bez startovanja aplikacije. Namenska SQL baza i stvarni HTTP zahtev pružaju dodatne dokaze o izvršenju upita i pipeline-a. | SQLite ima relacione karakteristike, ali uvodi drugi SQL provider i ne može potvrditi datetime2 ni SQL Server prevod. |
| Izostaviti gornji predikat za krajnji datum 9999-12-31 | Ni jedna datetime2 vrednost ne dostiže početak narednog dana, pa su rezultati ekvivalentni matematičkoj granici. | Odbijanje validnog datuma ili gornja granica na maksimalnom tick-u promenili bi odobreno pravilo. |

Izvori za ograničenja testova i vremenskog tipa:

- [EF Core strategije testiranja](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
- [ASP.NET Core integracioni testovi](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-8.0)
- [SQL Server datetime2](https://learn.microsoft.com/en-us/sql/t-sql/data-types/datetime2-transact-sql)
