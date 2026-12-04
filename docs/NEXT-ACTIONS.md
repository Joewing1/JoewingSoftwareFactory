# NEXT ACTIONS

## Immediat (Fita 1 — MVP)

1. **`US-03` — Gestió de Tasques i Historial d'Activitat:**
   - Afegir `ProjectTask` i `ActivityLogEntry` al domini i a `AppDbContext`.
   - Permetre crear tasques dins d'un projecte, canviar-ne l'estat i registrar l'activitat automàticament.
   - Afegir proves de persistència per a tasques i historial.
2. **`US-04` — Agents, connector base Ollama i Dashboard:**
   - Estructura inicial `AgentDefinition` i assignació a tasques.
   - Interfície `ILocalModelClient` preparada per a Ollama (comprovació passiva de disponibilitat).
3. **`US-05` — Revisió final i documentació de Fita 1:**
   - Verificació completa i actualització de `README.md` i `CURRENT-STATE.md`.

## Pendent de l'usuari

- (Opcional / Fita 2) Facilitar la ruta de les 5 skills de seguretat i instal·lar Ollama si es vol provar inferència local real.
