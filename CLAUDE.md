# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A small Unity Editor extension that provides custom inspectors for UI Selectable-derived components. The scripts live under `SelectableEditor/` and must be placed inside an `Editor/` folder within a Unity project to compile correctly.

## Architecture

The pattern is a single base class + thin concrete editors:

- **`UISelectableBaseEditor`** — extends Unity's built-in `SelectableEditor`. The core problem it solves: Unity's `SelectableEditor` does not expose `ChildClassPropertiesGUI()` publicly, so subclasses can't call it to render their own serialized fields. This base class re-implements that behaviour by calling `DrawPropertiesExcluding(serializedObject, ...)` with the same exclusion list that `SelectableEditor` uses internally for its own properties.

- **`UIButtonEditor`, `UIToggleEditor`, `UISliderEditor`, `UIDropdownEditor`** — each is an empty class that just inherits `UISelectableBaseEditor` and declares a `[CustomEditor]` attribute targeting the project's custom component type (`UIButtonBase`, `UIToggleBase`, `UISlider`, `UIDropdown`). All logic lives in the base.

All editor classes live in the `Quantum.Editor` namespace. `UISlider` comes from the `EonRush.UI` namespace; the other target types are in `UnityEngine.UI`.

## Adding a new selectable editor

1. Create a new `.cs` file in `SelectableEditor/`.
2. Declare a class that extends `UISelectableBaseEditor`.
3. Apply `[CustomEditor(typeof(YourComponentType), true, isFallback = false)]`.
4. Add a corresponding `.meta` file (Unity requires one per asset).

No additional logic is needed unless the new inspector requires custom GUI beyond what `SelectableEditor` already draws.
