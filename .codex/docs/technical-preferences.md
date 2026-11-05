# Technical Preferences

<!-- project.yaml at the repo root is the machine-readable source of truth for
     engine, specialists, naming, performance, platform, and testing.framework.
     This file is the human-readable LEGACY FALLBACK: agents and skills resolve
     each key from project.yaml first and fall back here only when the
     project.yaml key is absent. $setup-engine dual-writes both.
     Forbidden patterns and allowed libraries are NOT migrated — they live only
     in this file. Populated by $setup-engine; updated as decisions are made. -->

## Engine & Language

- **Engine**: Unity 6000.5.6f1
- **Language**: C#
- **Rendering**: Universal Render Pipeline (URP) 17.5.0
- **Physics**: PhysX
- **Networking**: Photon Fusion is planned and is the only authorized gameplay networking solution; verify the installed API before use.

## Input & Platform

<!-- Written by $setup-engine. Read by $ux-design, $ux-review, $test-setup, $team-ui, and $dev-story -->
<!-- to scope interaction specs, test helpers, and implementation to the correct input methods. -->

- **Target Platforms**: [TO BE CONFIGURED — e.g., PC, Console, Mobile, Web]
- **Input Methods**: [TO BE CONFIGURED — e.g., Keyboard/Mouse, Gamepad, Touch, Mixed]
- **Primary Input**: [TO BE CONFIGURED — the dominant input for this game]
- **Gamepad Support**: [TO BE CONFIGURED — Full / Partial / None]
- **Touch Support**: [TO BE CONFIGURED — Full / Partial / None]
- **Platform Notes**: [TO BE CONFIGURED — any platform-specific UX constraints]

## Naming Conventions

- **Classes**: PascalCase
- **Variables**: camelCase; use `_camelCase` for private fields and descriptive names throughout
- **Signals/Events**: PascalCase using `On<Event>` when applicable
- **Files**: PascalCase and aligned with the primary type when applicable
- **Scenes/Prefabs**: PascalCase; preserve the existing project structure and naming
- **Constants**: SCREAMING_SNAKE is the kit default, but this remains unverified for existing AquaVex code; do not rename existing identifiers solely to enforce it

## Performance Budgets

- **Target Framerate**: [TO BE CONFIGURED]
- **Frame Budget**: [TO BE CONFIGURED]
- **Draw Calls**: [TO BE CONFIGURED]
- **Memory Ceiling**: [TO BE CONFIGURED]

## Testing

- **Framework**: Unity Test Framework 1.7.0 (NUnit-based)
- **Minimum Coverage**: [TO BE CONFIGURED]
- **Required Tests**: Balance formulas, gameplay systems, networking (if applicable)

## Forbidden Patterns

<!-- Add patterns that should never appear in this project's codebase -->
- Follow the mandatory SOLID and explicit C# rules in `AGENTS.md`.
- Do not use gameplay networking systems other than Photon Fusion.

## Allowed Libraries / Addons

<!-- Add approved third-party dependencies here -->
- Photon Fusion is planned but must not be installed or treated as available until its real project version is verified.

## Architecture Decisions Log

<!-- Quick reference linking to full ADRs in docs/architecture/ -->
- [No ADRs yet — use $architecture-decision to create one]

## Engine Specialists

<!-- Written by $setup-engine when engine is configured. -->
<!-- Read by $code-review, $architecture-decision, $architecture-review, and team skills -->
<!-- to know which specialist to spawn for engine-specific validation. -->

- **Primary**: unity-specialist
- **Language/Code Specialist**: unity-specialist
- **Shader Specialist**: unity-shader-specialist
- **UI Specialist**: unity-ui-specialist
- **Additional Specialists**: unity-dots-specialist, unity-addressables-specialist
- **Routing Notes**: Read `docs/engine-reference/unity/VERSION.md` before engine-specific work and preserve AquaVex's existing `Assets` structure.

### File Extension Routing

<!-- Skills use this table to select the right specialist per file type. -->
<!-- If a row says [TO BE CONFIGURED], fall back to Primary for that file type. -->

| File Extension / Type | Specialist to Spawn |
|-----------------------|---------------------|
| Game code (primary language) | unity-specialist |
| Shader / material files | unity-shader-specialist |
| UI / screen files | unity-ui-specialist |
| Scene / prefab / level files | unity-specialist |
| Native extension / plugin files | unity-specialist |
| General architecture review | Primary |
