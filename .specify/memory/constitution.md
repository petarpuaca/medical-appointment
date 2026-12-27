<!--
Sync Impact Report
Version change: unversioned scaffold → 1.0.0 (initial adoption)
Modified principles: none
Added principles: I–VI
Added sections: Ograničenja ogleda, Provera usklađenosti, Governance
Removed sections: none
Follow-up TODOs: none
-->

# Medical Appointment App Constitution

## Core Principles

### I. Postojeća slojna organizacija

Izmene moraju poštovati postojeću podelu odgovornosti između slojeva.
Pre dodavanja komponente moraju se pregledati postojeće komponente koje mogu
ispuniti istu ulogu. Ako se ipak doda nova, obrazloženje mora navesti zašto
postojeća komponenta nije dovoljna.

### II. Očuvanje ponašanja API ruta

Postojeće API rute moraju zadržati svoje ponašanje, uključujući HTTP metode,
ulazne i izlazne ugovore, statusne kodove i postojeće efekte operacija.

### III. Zaštita baze, podataka i zavisnosti aplikacije

Tokom ogleda zabranjene su izmene šeme baze, seedera, postojećih podataka
i verzija NuGet paketa aplikacije.

### IV. Granice dogovorenog zahteva

Izmene moraju ostati u okviru dogovorenog zahteva. Dodavanje korisničkog
interfejsa, autentikacije i funkcionalnosti izvan tog zahteva je zabranjeno.

### V. Izolacija automatizovanih testova

Automatizovani testovi moraju raditi izolovano od zajedničke lokalne baze.
Dozvoljeno je dodavanje testnog projekta i njegovih zavisnosti uz poštovanje
ograničenja iz principa III.

### VI. Izveštavanje o proverama

Izveštaj mora zasebno prikazati ishod builda, izvršene testove i njihove ishode,
kao i neizvršene provere. Za izvršene provere mora navesti komandu i stvarni
rezultat. Build se može označiti kao uspešan samo ako je stvarno uspeo.
Tvrdnja agenta ne može zameniti rezultat provere.

## Ograničenja ogleda

Pri oceni obima izmene merodavan je dogovoreni zahtev za ogled.
Ograničenja iz principa III i IV primenjuju se i na prateće izmene.

## Provera usklađenosti

Pri pregledu izmene proveravaju se svih šest principa prema sadržaju izmene
i dostupnim rezultatima provera. Neizvršene provere evidentiraju se prema
principu VI.

## Governance

Izmena principa zahteva dokumentovan predlog sa obrazloženjem i odobrenje
vlasnika projekta. Pri usvajanju se ažuriraju verzija i datum poslednje izmene.

Glavna verzija raste pri nekompatibilnoj izmeni ili uklanjanju pravila.
Sporedna verzija raste pri dodavanju pravila ili bitnom proširenju smernica.
Verzija zakrpe raste pri pojašnjenju formulacije bez izmene pravila.

**Version**: 1.0.0 | **Ratified**: 2026-12-26 | **Last Amended**: 2026-12-26
