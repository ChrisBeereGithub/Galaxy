## Verification & Token Guardrails
- Do not run test runners (`dotnet test`, `npm test`, `jest`, `vitest`, `playwright`, `cypress`) or `next build` unless explicitly requested.
- Do not create/edit test files or read test projects/directories to construct filters unless asked.
- Verify Next.js/TS with `npx tsc --noEmit` (max 1 fix-and-recheck cycle); verify .NET with `dotnet build --no-restore` on the affected project (max 2 failed cycles).
- In the final reply, include at most one guessed `dotnet test --filter` command from the changed symbol name (or omit it).

## Read & Search Limits
- Exclude `bin/`, `obj/`, `node_modules/`, `.next/`, `Migrations/`, and `*.Designer.cs` from searches and reads.
- Read only the specific file/method needed; do not dump full files, `package-lock.json`, or entire `.csproj` trees into context.

## Output Format
- Reply concisely: **Changed** (file paths), **Verified** (command + pass/fail), **Notes/Blockers** (max 100 words).
- Do not echo unchanged code or write step-by-step recaps of what you already did.
