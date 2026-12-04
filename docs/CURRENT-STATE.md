# CURRENT STATE — Virtual Software Company Platform

**Última actualització:** 2026-12-04  
**Fase actual:** Fita 1 — MVP inicial **COMPLETADA** (`US-01` a `US-05`)

## Què està implementat i verificat

- Repositori Git local (`main`) connectat a GitHub (`https://github.com/Joewing1/JoewingSoftwareFactory.git`).
- Documentació base i continuïtat (`README.md`, `docs/CURRENT-STATE.md`, `docs/NEXT-ACTIONS.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`).
- Aplicació `.NET 10` (Blazor Web App + EF Core + SQLite) amb:
  - `Domain/`: `Project`, `ProjectTask`, `ActivityLogEntry`, `AgentDefinition`.
  - `Persistence/`: `AppDbContext`, `ProjectService`, `TaskService`, `ActivityLogService`, `AgentService` (amb seed inicial de 5 agents i registre automàtic d'activitat a `data/vsc.db`).
  - `Providers/`: `ILocalModelClient` i `OllamaLocalModelClient` per comprovar passivament `http://localhost:11434/api/tags`.
  - UI Blazor: Dashboard (`/`), Projectes i tasques (`/projects`) i Agents i IA (`/agents`).
- Verificació:
  - `dotnet test`: **12/12 proves passades** (SQLite en memòria + proves de client Ollama).
  - Prova de fum web: rutes `/`, `/projects` i `/agents` responent HTTP `200`.

## Què NO està implementat encara (ajornat a Fita 2+)

- Execució real de prompts/tasques contra Ollama o LM Studio (requereix instal·lar Ollama i autoritzar proves amb models locals).
- Director Agent conversacional (entrevista funcional, recerca i planificació assistida).
- Execució aïllada en Git worktrees.
- Integració de les 5 skills de seguretat (`security-orchestrator`, `application-security-local-development`, `application-security-testing`, `application-security-production`, `security-watchtower`).
- `Project Ideas Manager`, `AI Opportunity Watchtower`, multiusuari i integracions externes (`n8n`, `Azure Boards`).
