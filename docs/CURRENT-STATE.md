# CURRENT STATE — Virtual Software Company Platform

**Última actualització:** 2026-12-04  
**Fase actual:** Fita 1 — MVP inicial (`US-03` completada; següent: `US-04`)

## Què està implementat i verificat

- Repositori Git local (`main`) connectat a GitHub (`origin`).
- Documentació base i registre de decisions (`README.md`, `docs/CURRENT-STATE.md`, `docs/NEXT-ACTIONS.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`).
- Esquelet `.NET 10` (`VirtualSoftwareCompany.App` + `VirtualSoftwareCompany.Tests`).
- **Persistència SQLite + EF Core (`US-02` i `US-03`):**
  - Entitats `Project`, `ProjectTask` i `ActivityLogEntry` (`Domain/`).
  - `AppDbContext`, `ProjectService`, `TaskService` i `ActivityLogService` (`Persistence/`) amb registre automàtic d'activitat a SQLite (`data/vsc.db`).
  - Dashboard (`/`) amb mètriques de projectes/tasques i feed d'activitat recent; pàgina `/projects` amb gestió de projectes, tasques i historial.
  - 7 proves d'integració amb SQLite en memòria (`ProjectServiceTests.cs`, `TaskAndActivityTests.cs`) passant.

## Què NO està implementat encara (pendent de Fita 1 / fases futures)

- `US-04`: Catàleg inicial d'agents, connector base Ollama i Dashboard.
- `US-05`: Proves de domini/persistència i actualització documental.
- Execució real amb Ollama (Ollama no està instal·lat a l'entorn local actual).
- Director Agent conversacional complet, Project Ideas Manager, AI Opportunity Watchtower, integració de les 5 skills de seguretat i multiusuari.
