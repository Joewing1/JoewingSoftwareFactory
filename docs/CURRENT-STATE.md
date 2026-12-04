# CURRENT STATE — Virtual Software Company Platform

**Última actualització:** 2026-12-04  
**Fase actual:** Fita 1 — MVP inicial (`US-04` completada; següent: `US-05` / tancament de Fita 1)

## Què està implementat i verificat

- Repositori Git local (`main`) connectat a GitHub (`origin`).
- Documentació base i registre de decisions (`README.md`, `docs/CURRENT-STATE.md`, `docs/NEXT-ACTIONS.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`).
- Esquelet `.NET 10` (`VirtualSoftwareCompany.App` + `VirtualSoftwareCompany.Tests`).
- **Persistència SQLite + EF Core (`US-02`, `US-03`, `US-04`):**
  - Entitats `Project`, `ProjectTask`, `ActivityLogEntry` i `AgentDefinition` (`Domain/`).
  - `AppDbContext`, `ProjectService`, `TaskService`, `ActivityLogService` i `AgentService` (`Persistence/`) amb seed inicial de 5 agents i registre automàtic d'activitat a SQLite (`data/vsc.db`).
  - Contracte `ILocalModelClient` i `OllamaLocalModelClient` (`Providers/`) amb detecció passiva de models locals a `http://localhost:11434/api/tags`.
  - Dashboard (`/`), Projectes i tasques (`/projects`, amb assignació d'agents) i Agents i IA (`/agents`).
  - 12 proves unitàries i d'integració amb SQLite en memòria (`ProjectServiceTests.cs`, `TaskAndActivityTests.cs`, `AgentAndProviderTests.cs`) passant.

## Què NO està implementat encara (pendent de Fita 1 / fases futures)

- `US-05`: Revisió final, proves de fum de l'aplicació en execució i tancament documental de la Fita 1.
- `US-05`: Proves de domini/persistència i actualització documental.
- Execució real amb Ollama (Ollama no està instal·lat a l'entorn local actual).
- Director Agent conversacional complet, Project Ideas Manager, AI Opportunity Watchtower, integració de les 5 skills de seguretat i multiusuari.
