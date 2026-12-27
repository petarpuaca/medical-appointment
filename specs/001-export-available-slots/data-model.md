# Model podataka

| Struktura | Polja i uloga |
| --- | --- |
| Postojeći `AvailablilitySlot` | `Id`, `DoctorId` (veza sa lekarom), `StartTime`, `EndTime`, `IsBooked`. SQL vremenska polja su `datetime2` i u ovom izvozu predstavljaju UTC. |
| Period zahteva | Dva validna datuma, `startDate` i `endDate`. Početak termina mora biti na početnoj granici ili posle nje, a pre ponoći dana nakon krajnjeg datuma. |
| Red CSV-a | `DoctorId`, `StartTime`, `EndTime` iz postojećeg DTO-a, tim redosledom. Podaci o pacijentima ne ulaze u upit ni u datoteku. |

Izvoz je čitanje. Status zauzetosti i veze ostaju kakvi su bili pre zahteva.
Nove tabele, kolone, indeksi i migracije nisu potrebni. Za precizan format
odgovora vidi [HTTP ugovor](contracts/available-slots-export.md).
