# CURRENT STATE — Virtual Software Company Platform

**Última actualització:** 2026-12-04  
**Fase actual:** Fita 1 — MVP inicial (`US-02` completada; següent: `US-03`)

## Què està implementat i verificat

- Repositori Git local (`main`) connectat a GitHub (`origin`).
- Documentació base i registre de decisions (`README.md`, `docs/CURRENT-STATE.md`, `docs/NEXT-ACTIONS.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`).
- Esquelet `.NET 10` (`VirtualSoftwareCompany.App` + `VirtualSoftwareCompany.Tests`).
- **Persistència SQLite + EF Core (`US-02`):**
  - Entitat `Project` (`Domain/Project.cs`) amb `ProjectStatus`.
  - `AppDbContext` i `ProjectService` (`Persistence/`) amb `IDbContextFactory<AppDbContext>` i inicialització automàtica a `data/vsc.db`.
  - Dashboard inicial (`/`) i gestió de projectes (`/projects`) per crear, llistar, consultar i actualitzar l'estat dels projectes.
  - 4 proves d'integració amb SQLite en memòria (`ProjectServiceTests.cs`) passant.

## Què NO està implementat encara (pendent de Fita 1 / fases futures)

- `US-03`: Tasques (`ProjectTask`) i registre d'activitat (`ActivityLogEntry`).
- `US-04`: Catàleg inicial d'agents, connector base Ollama i Dashboard MVP.
- `US-05`: Proves de domini/persistència i actualització documental.
- Execució real amb Ollama (Ollama no està instal·lat a l'entorn local actual).
- Director Agent conversacional complet, Project Ideas Manager, AI Opportunity Watchtower, integració de les 5 skills de seguretat i multiusuari.
