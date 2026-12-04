# NEXT ACTIONS

## Fita 2 (proposta per a la següent etapa)

1. **Integració real amb model local (Ollama):**
   - Consultar especificacions de hardware (amb autorització de l'usuari) per recomanar un model local lleuger.
   - Instal·lar Ollama i verificar un model local.
   - Afegir execució bàsica de prompts des de `ILocalModelClient` (p. ex. `/api/chat` o `/api/generate`) i mostrar la resposta al Dashboard / detall de tasca.
2. **Revisió de seguretat:**
   - Revisar i integrar progressivament les 5 skills de seguretat quan l'usuari en faciliti l'accés.
3. **Migracions EF Core:**
   - Substituir `EnsureCreatedAsync()` per EF Core Migrations formals abans d'entrar en evolució continuada de dades.
4. **Director Agent — Fase 1 (Discovery assistit):**
   - Flux inicial d'entrevista funcional dins de l'app per generar projectes i User Stories estructurades.
