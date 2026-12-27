# Feature Specification: CSV izvoz slobodnih termina

**Feature Branch**: `thesis-speckit`
**Created**: 2026-12-26
**Status**: Draft
**Input**: Zahtev za izvoz slobodnih termina svih lekara za izabrani period.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Preuzimanje slobodnih termina (Priority: P1)

Kao zaposleni na recepciji, želim da preuzmem CSV sa slobodnim terminima za
izabrani period, kako bih pregledao raspored izvan aplikacije.

**Why this priority**: Izvoz omogućava da recepcija pregleda raspoloživost svih
lekara u jednoj datoteci izvan aplikacije.

**Independent Test**: Sa izolovanim testnim podacima za najmanje dva lekara,
preuzeti izvoz za poznat period i uporediti sadržaj sa očekivanim slobodnim
terminima. Redosled se zanemaruje, a broj i sadržaj redova moraju se poklapati.

**Acceptance Scenarios**:

1. Kada period sadrži slobodne i zauzete termine više lekara, ispravan zahtev
   vraća HTTP 200 i tačno slobodne termine svih lekara čiji početak pripada
   periodu. Termin koji je počeo ranije ostaje izostavljen čak i ako se
   preklapa s periodom. Termin koji počinje unutar perioda ostaje uključen
   i kada se završava posle perioda.
2. Kada su datumi jednaki, početak u 00:00 UTC tog dana je uključen, a početak
   u 00:00 UTC sledećeg dana je isključen. Isto pravilo važi za spoljne
   granice višednevnog perioda.
3. Kada ispravan zahtev nema odgovarajuće termine, odgovor je HTTP 200 i
   CSV sadrži samo zaglavlje.
4. Kada bilo koji datum nedostaje, nije validan kalendarski datum u tačnom
   formatu ili je krajnji datum pre početnog, odgovor je HTTP 400 bez CSV-a.
5. Izvoz sadrži samo tri ugovorene kolone, koristi propisani format i ne
   menja stanje baze. Slobodni termini se izvoze i za period u prošlosti.
6. Postojeći JSON pregled termina i CSV izvoz zakazanih pregleda i dalje
   daju iste rezultate za iste ulaze i početno stanje.

### Edge Cases

- Izostavljen, prazan ili neispravan parametar, uključujući nepostojeći datum
  kao što je `2026-02-30` i format bez vodeće nule kao što je `2026-2-03`.
- Početak termina neposredno pre, tačno na, odnosno neposredno posle granice
  perioda. Za isključenje je merodavan početak termina.
- Ispravan period u kojem postoje samo zauzeti termini daje CSV samo sa
  zaglavljem.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001** — Sistem mora izložiti `GET /api/Doctor/available-slots/export`
  sa obaveznim query parametrima `startDate` i `endDate`. Oba parametra
  moraju biti validni datumi u tačnom formatu `YYYY-MM-DD`. Krajnji datum
  mora biti jednak početnom ili posle njega.
- **FR-002** — Izvoz mora obuhvatiti sve lekare i samo termine za koje je
  `IsBooked = false`. Filtriranje po lekaru je van obima.
- **FR-003** — Uslov ulaska u period mora biti `StartTime` od 00:00 UTC
  početnog datuma uključivo do 00:00 UTC dana nakon krajnjeg datuma
  isključivo. Vrednosti vremena iz postojećih `datetime2` polja tumače se
  kao UTC. Trenutni datum i vreme ne utiču na izbor.
- **FR-004** — Ispravan zahtev mora vratiti HTTP 200 i CSV datoteku u UTF-8,
  sa zarezom kao separatorom i zaglavljem `DoctorId,StartTime,EndTime`.
  Oba vremena moraju biti zapisana kao `yyyy-MM-ddTHH:mm:ss`.
  Redosled redova nije kriterijum prihvatanja. Ako nema pogodaka,
  datoteka mora sadržati samo zaglavlje.
- **FR-005** — Zahtev sa nedostajućim ili neispravnim datumom, uključujući
  obrnuti period, mora vratiti HTTP 400 bez CSV datoteke.
- **FR-006** — Izvoz ne sme sadržati podatke o pacijentima ni menjati
  stanje baze pri obradi zahteva.
- **FR-007** — Postojeći JSON pregled termina i postojeći CSV izvoz
  zakazanih pregleda moraju zadržati svoje ponašanje.
- **FR-008** — Automatizovani testovi moraju pokriti FR-001 do FR-007 i
  sve scenarije prihvatanja. Moraju koristiti kontrolisane testne podatke
  izolovane od zajedničke lokalne baze. Regresione provere moraju obuhvatiti
  obe postojeće funkcionalnosti iz FR-007.

### Key Entities *(include if feature involves data)*

- **Termin** — Pripada lekaru i ima vreme početka, vreme završetka i oznaku
  zauzetosti. Izvozi se identifikator lekara i oba vremena.
- **Period izvoza** — Početni i krajnji kalendarski datum određuju koje
  početke termina treba uključiti.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001** — Za svaki validan testni period, 100% očekivanih slobodnih
  termina je u datoteci, uz nula dodatnih redova.
- **SC-002** — Svaka uspešno preuzeta datoteka ima tačno tri ugovorene kolone
  i propisani format. Svaki validan period bez pogodaka daje samo zaglavlje.
- **SC-003** — Nijedan zahtev iz testnih scenarija sa neispravnim datumima
  ne daje CSV datoteku.
- **SC-004** — Nijedan izvoz ne otkriva podatke o pacijentima ili menja stanje
  podataka. Oba postojeća pregleda daju iste rezultate u regresionim proverama.

## Assumptions

- Izvoz se oslanja na podatke o postojećim terminima lekara.
- Važi svih šest principa iz `constitution.md` v1.0.0. Pri eventualnoj
  realizaciji mora se pregledati postojeća slojna organizacija i mogućnost
  ponovne upotrebe postojećih komponenti. Šema, seeder, postojeći podaci
  i verzije NuGet paketa aplikacije ostaju zaštićeni. Dozvoljen je testni
  projekat sa sopstvenim zavisnostima. Izveštaj o realizaciji mora navesti
  stvarni ishod builda, izvršene testove i neizvršene provere zasebno.
- Korisnički interfejs i autentikacija su van obima ovog zahteva.
