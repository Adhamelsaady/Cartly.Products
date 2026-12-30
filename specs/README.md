# Specs

This project follows **spec-driven development**: every change starts as a written spec, is reviewed, and only then is implemented.

## Layout

```
specs/
├── mission.md          # Why this service exists, who it serves, what's in/out of scope
├── tech-stack.md       # Languages, frameworks, infrastructure, conventions
├── roadmap.md          # Ordered list of features, with status
├── _templates/
│   └── feature/        # Copy this folder to start a new feature
│       ├── requirements.md
│       ├── plan.md
│       └── validation.md
└── YYYY-MM-DD-feature-name/
    ├── requirements.md # WHAT: user stories, acceptance criteria, constraints
    ├── plan.md         # HOW: design, files touched, step-by-step tasks
    └── validation.md   # PROOF: tests, manual checks, definition of done
```

## Feature folder naming

`YYYY-MM-DD-kebab-case-name` — the date is the day the spec is started, e.g. `2026-12-28-product-catalog-crud`.
Sorting by name gives chronological order.

## Workflow

This project uses the global **`sdd`** Claude Code skill (`~/.claude/skills/sdd`). Say "we're using SDD" and Claude follows it.

1. **Spec**: draft `requirements.md`, `plan.md` and `validation.md` for the next roadmap item → review.
2. **Approve**: answer the open questions; decisions are recorded; status `Approved`.
3. **Implement**: follow `plan.md` step by step; clean build.
4. **Validate**: run every check, record results; the feature becomes `Done`.
5. **Amend** at any time direction changes: update the specs first, then the code.

Status lifecycle: `Draft — awaiting review` → `Approved` → `Done`. Roadmap: `Planned` → `In Spec` → `In Progress` → `Done`.

The general specs (`mission.md`, `tech-stack.md`, `roadmap.md`) are living documents. Update them when a feature changes a decision.
