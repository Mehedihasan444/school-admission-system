# Admission web app

React and TypeScript client for the School Management API. See the [main README](../README.md) for the full system.

```bash
pnpm install
pnpm dev      # http://localhost:5173, expects the API on http://localhost:8080
```

When running outside Docker, add `http://localhost:5173` to `CORS_ALLOWED_ORIGINS` on the API.

| Command | Purpose |
|---|---|
| `pnpm test` | Unit and component tests |
| `pnpm lint` | ESLint |
| `pnpm typecheck` | TypeScript |
| `pnpm format:check` | Prettier |
| `pnpm build` | Production build |

- `app/` holds the start page of each role and `app/layout/` the sidebar, header and footer. A role's pages and their addresses are listed in `AdminHome`, `TeacherHome` and `StudentHome`.
- `features/` holds the sign-in, class, hold, student, teacher, section, subject, routine, attendance, exam, fee, notice and dashboard features. Each exposes its public parts through `index.ts`.
- `shared/` holds the API client, Bangla text and common hooks.
- `components/ui/` holds generic shadcn/ui primitives.
- `public/config.js` sets the API address at runtime, so one image works in every environment.
