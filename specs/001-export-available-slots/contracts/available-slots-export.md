# HTTP ugovor za izvoz slobodnih termina

- `GET /api/Doctor/available-slots/export?startDate=2026-12-10&endDate=2026-12-11`
- Oba parametra su obavezni kalendarski datumi u formatu `YYYY-MM-DD`.
  Jednaki datumi su dozvoljeni i predstavljaju jedan dan.
- **200** — CSV datoteka, `text/csv`, UTF-8. Predloženi naziv preuzimanja
  je `available-slots.csv`. Zarez razdvaja polja, a vremena koriste format
  `yyyy-MM-ddTHH:mm:ss`. Puna pravila izbora su u [specifikaciji](../spec.md).
- **400** — Datum nedostaje, prazan je, neispravan je ili je period obrnut.
  Odgovor ne sadrži CSV datoteku.

Prvi red je `DoctorId,StartTime,EndTime`. Ako nema redova, to je ceo sadržaj.
Redosled podataka nije kriterijum prihvatanja. Ponovljene vrednosti istog
query parametra ostaju nedefinisane kao u izveštaju o specifikaciji.
