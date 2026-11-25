# AquaVex Art Direction

## Visual identity

**Style:** Low Poly Sci-Fi Naval / Futuristic tactical naval combat.

The [ten approved Frontend references](GDD_AquaVex_v0.2.md#112-pantallas-modales-y-estados) define the pre-match presentation. Use dark angular panels, restrained luminous borders, cyan and orange details, and bold, slanted, legible display typography. Use the [approved full logo](../Assets/03_Art/UI/Logos/AquaVexLogo.png) for the main menu identity and the [approved Frontend typefaces](DECISIONES.md#tipografía-del-frontend).

Every visual element must belong to one coherent 3D low-poly sci-fi naval
world. The direction supports readable PvP action, tactical risk, and the
individual development scope defined by the [current GDD](GDD_AquaVex_v0.2.md), §§1, 10 and 12.

## Frontend icon family

The approved Híbrido naval equilibrado family uses white alpha masks for functional pictograms and contextual tint in Unity. Naval identity comes from the angular geometry, team emblems and map anchor. Use distinct shapes for confirming, readiness, warning, error, shutdown and leaving a room. Keep illumination on the UI components. The [frontend asset specification](UI_ASSET_SPEC.md#iconografía-de-frontend-etapa-261) records the import profile and its current coverage.

Use the [measured frontend profiles](Auditorias/UI_UX_Global/04_TIPOGRAFIA_COLOR_E_ILUMINACION.md#perfiles-verificados-en-263) for hierarchy, semantic color and halo falloff. Use local surface samples to check contrast on gradients or composite backgrounds. Preserve the upper reflection and bevel depth on legacy navigation and configuration plates. Apply the active halo only to its existing confirmation and selection roles.

## Shape and silhouettes

- Use angular, economical geometry with recognizable silhouettes.
- Design futuristic military ships with a clear primary hull, readable weapon
  profile, and distinct team markers.
- Design drones as compact, stylized technological forms that remain legible
  against the sea and islands at gameplay distance.
- Build islands and rocks from simplified low-poly masses; avoid dense small
  geometry that does not improve navigation or combat readability.
- Keep hero shapes (ships, drones, weapons) visually dominant; make supporting
  scenery simpler and less contrasty.

## Materials, lighting, and effects

- Use simple URP materials with restrained roughness, metallic response, and
  color variation.
- Prefer few material slots, low geometric detail, and optimized effects.
- Keep the ocean visually simplified so ships, drones, projectiles, and impacts
  remain readable.
- Use lighting and atmospheric contrast to separate silhouettes without adding
  unnecessary realism.
- Effects must communicate gameplay states clearly and remain performance aware.

## Palette

| Role | Color |
| --- | --- |
| Deep world / UI foundation | `#101A2B` |
| Interactive accent / technology | `#12BFCB` |
| Team A | `#3F82C5` |
| Team B / contextual warning | `#F0A245` |
| Error / danger / destructive action | `#E65D60` |
| Success / connected / ready / confirmation | Green. Exact production hex pending. |

Existing swatches remain the working base. The mockups use gradients and glow. Their pixel colors do not establish exact production tokens. Team B uses orange in all team identifiers. Pair team and status colors with text or distinct symbols. Use connection styling for the real state and omit quality indicators until measured. The four lobby references share one composition, and the two exit references share one modal adapted by role. Follow the GDD when an illustrative label, icon, or button state conflicts with a functional rule.

Use the palette consistently across models, materials, environments, UI,
lighting, and VFX. Team and interactive states must also use shape, icon,
outline, placement, animation, or sound cues; color alone is insufficient.
Adjust colors after contrast and legibility testing while preserving their
semantic roles.

## HUD and presentation

- Use a futuristic, minimal, screen-space HUD with clear hierarchy and strong
  legibility during combat.
- Keep typography, icons, panels, alerts, and feedback effects consistent with
  the angular naval language.
- Reserve high contrast and accent colors for actionable or urgent information.
- Keep tablet, lobby, spectator, result, boat, and drone views visually related.

## Production boundaries

- Apply this direction to original project assets or assets generated with AI.
- Do not introduce third-party prefabricated resources.
- Do not change mechanics agreed in the GDD; art supports existing gameplay
  states and feedback only.
- Treat this document as a visual constraint for future assets, scenes, UI,
  lighting, and effects. Validate readability in playtests before locking
  palette or detail budgets.

## GDD basis

This document specifies the approved art direction in detail and complements the
[current GDD](GDD_AquaVex_v0.2.md), §§1, 10, 11 and 12.
