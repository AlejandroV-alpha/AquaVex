# Codex Game Studios

A game-development studio with 49 specialist roles and 74 reusable workflows.
Use the expertise needed for the task; do not activate the whole studio for a
small change. This repository supports Unity, Godot, and Unreal Engine.

## Start with the project

1. Read `project.yaml`, relevant `project.local.yaml` overrides, and the latest
   `production/session-state/active.md` if it exists. Confirm facts against files.
2. Read `.codex/docs/codex-runtime.md` before the first studio workflow or
   delegation. It defines the kit's runtime behavior and takes precedence over
   examples that assume other tools or repeated approval prompts.
3. Inspect the actual engine project before changing settings. Unity's
   `ProjectSettings/ProjectVersion.txt`, Godot's `project.godot`, and Unreal's
   `.uproject` files are evidence; the template's example versions are not.
4. Resolve settings with `bash .codex/hooks/yaml-helper.sh resolve_config`
   from this project root. Commands in skills are steps to run, not automatic
   shell interpolation. A failed helper is not an empty project.

## Technology Stack

- **Engine**: Unity 6000.5.6f1; verify against
  `ProjectSettings/ProjectVersion.txt` before engine-specific work.
- **Language**: C#.
- **Render Pipeline**: Universal Render Pipeline (URP) 17.5.0; confirm the
  installed project packages and renderer configuration before changing
  rendering code.
- **Gameplay Networking**: Photon Fusion is used and is the only authorized
  gameplay networking solution. Verify the installed Fusion API before use.
- **Version Control**: Git; preserve existing branch and release conventions.
- **Build System**: Unity Editor and Unity Build Pipeline; keep using the kit's
  project and engine detection mechanisms.
- **Asset Pipeline**: Unity Asset Import Pipeline with project-owned assets or
  assets generated with AI; detect the actual project pipeline before changing
  import or content workflows.

## Engine Version Reference

<!-- ENGINE-REFERENCE-IMPORT: setup-engine updates the explicit read below. -->
Read `docs/engine-reference/unity/VERSION.md` before engine-specific work.
Verify the actual engine version and current official API documentation when a
snapshot is stale.

## Workflows and roles

- Skills live in `.agents/skills/<name>/SKILL.md`. Invoke them as `$start`,
  `$setup-engine`, `$brainstorm`, `$dev-story`, `$code-review`, or `$help`.
  `/skills` is Codex's skill browser; studio skills do not add slash commands.
- Native agents live in `.codex/agents/*.toml`; their editable role guides are
  `.codex/roles/*.md`. Run `python3 tools/studio.py sync-agents` after editing a
  role guide. Agent models inherit the user's selected model.
- Use available Codex subagent tools for independent tasks with distinct file
  ownership. Give each agent its objective, inputs, allowed paths, and expected
  output. Wait for dependencies before integration. The parent owns completion.
- If native subagents or a named role are unavailable, read the role guide and
  perform the work in this session. Report this plainly; never invent a tool or
  claim an independent review occurred.
- Read `.codex/docs/coordination-rules.md` for larger multi-domain work and
  `.codex/docs/directory-structure.md` for engine-specific paths.

## Authorization and scope

An explicit request to implement, fix, configure, or run a workflow authorizes
ordinary reversible work required to complete it. Do not ask again before each
file edit. Resolve routine implementation details and keep working. Ask only
when a material decision is unresolved, the requested scope must expand, or a
destructive/external action lacks authorization. Existing approval carries
forward. User instructions override template preferences.

`modes.automation` tunes collaboration, not Codex permissions. The shipped
project uses `guided`; `collaborative` is available for users who want draft
approval at meaningful milestones. Never infer permission to publish, message
others, spend money, or weaken sandbox/approval policy from an automation mode.
Prepare a concrete result before asking for a necessary final approval.

## Coding and validation

- Follow existing architecture and naming. Keep gameplay tuning data separate
  from implementation when useful, and use frame-independent time calculations.
- Keep normal C# statements on one line; wrap only lines that are too long to
  read comfortably. Preserve the project's established brace style.
- Put Unity code under `Assets/` or appropriate `Packages/`; Unreal module code
  under `Source/<Module>/`; Godot may use `src/`. Preserve an existing layout.
- Make validation proportional to the change. Test meaningful behavior and
  regressions; avoid tests that only mirror trivial implementation.
- A parse/build check is not a playtest. Player-visible game changes need a real
  engine run and retained observation where available. State precisely when an
  engine, device, or tool is absent and what was not tested.
- For framework changes, run `python3 tools/studio.py validate` and relevant
  tests under `tools/tests/`. `studio-tests/` evaluates the studio; game tests
  remain in their engine's proper test directories.

## AquaVex Assets organization

- Project-owned top-level folders under `Assets/` use two-digit numeric prefixes,
  such as `00_Scenes`, `01_Scripts`, and `02_Prefabs`. Preserve the existing
  structure; do not rename, move, or reorganize current folders.
- Before creating a file, reuse the appropriate existing category. If a new
  top-level category is necessary, use the next available number and a
  descriptive name; do not create empty or unnecessary categories.
- Internal subfolders are not numbered. Name them in PascalCase and organize
  them by feature or responsibility without duplicating equivalent folders.
- Place every project-owned file in its corresponding category and avoid loose
  files in the `Assets/` root. Preserve `_SO/` for ScriptableObjects.
- Do not store project-owned files directly in numbered top-level categories
  such as `00_Scenes`, `01_Scripts`, or `02_Prefabs`. Put every new file in a
  descriptive PascalCase subfolder; reuse existing folders and create one only
  when needed. Unity `.meta` files are exempt and stay beside their assets or
  folders. Move assets through Unity while preserving their GUIDs and references.
- Unity-generated folders and Photon or other third-party package content are
  exempt. Never rename, move, or reorganize their files to match this convention.

## AquaVex C# Coding Standards and SOLID Architecture

These AquaVex-specific rules are mandatory and take precedence over generic
coding-style guidance elsewhere in this document when a rule is more specific.

### 1. SOLID as the primary design priority

- Apply all five SOLID principles when designing systems.
- SRP: each class must have one clear responsibility.
- OCP: favor extension without unnecessarily modifying existing code.
- LSP: implementations must preserve the behavior expected by their
  abstractions.
- ISP: keep interfaces small and focused.
- DIP: depend on abstractions when there is a concrete need for decoupling.
- Favor composition over unnecessary inheritance.
- Separate gameplay, networking, configuration, and presentation concerns.
- Avoid giant classes, circular dependencies, and unnecessary coupling.
- Do not introduce interfaces, design patterns, or extra layers without a
  concrete justification. SOLID does not mean overengineering.

### 2. Explicit and readable C#

- Prioritize clarity over reducing the number of lines.
- Use four spaces for indentation.
- Put opening braces on their own line.
- Use braces for every `if`, `else`, `for`, `foreach`, `while`, and similar
  block.
- Avoid ternary `?:` operators.
- Avoid null-conditional `?.` operators.
- Avoid null-coalescing `??` and `??=` operators.
- Avoid nullable `?` syntax when explicit checks can provide the same
  correctness.
- Do not use expression-bodied methods with `=>`.
- Avoid complex lambdas, nested expressions, and LINQ chains that are difficult
  to read.
- Use traditional methods, explicit conditions, and clear returns.
- Do not deliver `...`, pseudocode, incomplete implementations, or placeholder
  code.
- Do not compress multiple statements onto one line.
- Use descriptive names and maintain a consistent style.
- Do not use accented characters in identifiers, code comments, or technical
  strings.

### 3. Mandatory XML documentation

- Every method must include an XML `/// <summary>` comment.
- This includes public, private, and protected methods, constructors, and Unity
  lifecycle methods.
- Each summary must briefly describe what the method does.
- Use one short, clear sentence.
- Do not write lengthy explanations or needlessly repeat the method name.
- Do not use accented characters in code comments.

### 4. Unity and Photon Fusion architecture

- Apply SOLID to `MonoBehaviour` and `NetworkBehaviour` components as well.
- Keep gameplay behavior separate from network synchronization when
  appropriate.
- Use Photon Fusion exclusively for gameplay networking.
- Never invent APIs; always verify the real APIs for the installed version.
- Keep balance values configurable.
- Respect the GDD and do not introduce new mechanics without authorization.
- Do not use third-party prefabricated resources. All assets must be original
  project assets or generated with AI.

### 5. Maintenance and validation

- Avoid overengineering and premature abstractions.
- Implement small, verifiable changes.
- Do not perform refactors unrelated to the task.
- Check compilation and errors through Unity CLI when appropriate.
- Do not commit or push without authorization.
- Default to one agent and `minimal` rigor to reduce Codex consumption. Use
  additional agents only when explicitly authorized or when the task clearly
  requires independent work under the coordination rules.

## Conditional rules

Markdown in `.codex/rules/` is reference material, not automatically matched
Codex policy. Explicitly read the matching rule before changing that area:

| Area | Read |
| --- | --- |
| Gameplay, movement, combat | `.codex/rules/gameplay-code.md` |
| Engine/core systems | `.codex/rules/engine-code.md` |
| AI or networking | `.codex/rules/ai-code.md` or `.codex/rules/network-code.md` |
| UI or shaders | `.codex/rules/ui-code.md` or `.codex/rules/shader-code.md` |
| Design or narrative | `.codex/rules/design-docs.md` or `.codex/rules/narrative.md` |
| Data, scenes, resources | `.codex/rules/data-files.md` or `.codex/rules/scene-files.md` |
| Game tests, prototypes | `.codex/rules/test-standards.md` or `.codex/rules/prototype-code.md` |
| Studio skills, role memory | `.codex/rules/skill-authoring.md` or `.codex/rules/agent-memory.md` |

Native command policies use `.rules` files. Codex's sandbox and approvals are
the access controls; Markdown instructions and hooks are not full boundaries.

## Design Decisions and Documentation

- `docs/` is the Obsidian vault and shared documentation source for AquaVex.
- Before implementing a feature, consult the relevant sections of
  [DECISIONES.md](docs/DECISIONES.md), [TASKS.md](docs/TASKS.md), and the
  [current GDD v0.2](docs/GDD_AquaVex_v0.2.md).
- For UI work, also consult [ART_DIRECTION.md](docs/ART_DIRECTION.md),
  [UI_ASSET_SPEC.md](docs/UI_ASSET_SPEC.md), and the
  [approved Frontend mockups](docs/Mockups/Frontend/).
- Change approved decisions or record new decisions only after explicit user
  approval. Distinguish approved design, implementation, and validation.
  Mockups do not establish that a feature has been implemented.
- Update `docs/TASKS.md` when a development task is complete and verified.
- Use relative Markdown links compatible with Obsidian and GitHub. Reference
  source documents without duplicating their full contents in `AGENTS.md`.
- Do not commit or push without user authorization.

## State and handoff

Before implementing features, consult `docs/TASKS.md` and update it in the same
development task. Mark `[x]` only after implementation and verification; leave
incomplete or unverified work pending. Add tasks only with justification, and
do not change existing IDs or remove tasks without justification.

Use `docs/ART_DIRECTION.md` as the visual constraint for AquaVex assets, scenes,
UI, lighting, and effects; keep it consistent with the GDD.

Keep useful progress in `production/session-state/active.md` when session state
is enabled. After context loss, reread it and verify against actual files.
Read `.codex/docs/context-management.md` when a task needs a longer checkpoint.
Helpers in `.codex/scripts/` emit observations, never verdicts. Interpret their
findings with effective project settings. Finish with what changed, what was
verified, and concrete remaining limitations.
