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

1. Pick the next item from `roadmap.md`.
2. Copy `_templates/feature/` to `specs/YYYY-MM-DD-feature-name/`.
3. Write `requirements.md` → review.
4. Write `plan.md` → review.
5. Write `validation.md` → review.
6. Implement following the plan.
7. Run the validation checklist; mark the feature **Done** in `roadmap.md`.

The general specs (`mission.md`, `tech-stack.md`, `roadmap.md`) are living documents — update them when a feature changes a decision.
