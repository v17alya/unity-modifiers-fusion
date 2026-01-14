# Gamenator Modifier System

A data-driven modifier framework for Unity: buffs, effects, and special items with Addressables-backed visuals and optional Fusion networking.

## Contents
- [Features](#features)
- [Requirements](#requirements)
- [Quick Start](#quick-start)
- [Special Items](#special-items)
- [Movement Buffs](#movement-buffs)
- [Folder Structure](#folder-structure)

## Features
- ScriptableObject-driven modifier data and configs
- Runtime loader for activation, expiry, and cleanup
- Built-in implementations for movement buffs, effects, and special items
- Optional VFX spawner with beam/impact/audio helpers

## Requirements
- Unity 2021.3+ (LTS recommended)
- Addressables package (`com.unity.addressables`)
- Photon Fusion (required for the networked controllers)

## Quick Start
1. Import the package into your Unity project.
2. Create `ModifierData` assets for buffs/effects.
3. Add a `ModifierDatabase` for each data type and reference your assets.
4. Implement `IModifierPlayer` on the player object.
5. Add `ModifierEffectsController`, `ModifierBuffsController`, and `ModifiersManager` to your player.
6. Trigger modifiers via `ModifiersManager.ActivateModifier`.

## Special Items
Special item buffs use enums to stay self-contained:
- `ModifierSpecialItemType`
- `ModifierSpecialItemClass`

Extend these enums to match your game's item catalog and implement `IModifierSpecialItemHandler` to spawn/remove items.

## Movement Buffs
Implement `IModifierMovementTarget` on a component that owns movement speed. The movement buff multiplies `MovementSpeed` on activation and restores it on deactivation.

## Folder Structure
- `Runtime/Core` — core abstractions, configs, runtime logic
- `Runtime/Implementation` — concrete buff/effect logic and controllers
- `Runtime/Prefabs` — optional prefabs/assets
- `Editor` — editor-only validation helpers
