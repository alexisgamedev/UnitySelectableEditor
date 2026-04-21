# Unity Selectable Editor

Custom Unity Editor inspectors for `Selectable`-derived UI components.

## The Problem

Unity's built-in `SelectableEditor` draws the standard Selectable properties (Interactable, Transition, Navigation, etc.), but it calls `ChildClassPropertiesGUI()` internally to render any extra fields defined on subclasses. That method is not publicly accessible, so if you write a custom `[CustomEditor]` that extends `SelectableEditor`, your subclass's own serialized fields never appear in the Inspector.

## The Solution

`UISelectableBaseEditor` works around this by replicating the exclusion list that `SelectableEditor` uses internally, then calling `DrawPropertiesExcluding(serializedObject, excludedPaths)` to render everything else — which is exactly what the inaccessible method does.

```
SelectableEditor (Unity built-in)
    └── UISelectableBaseEditor   ← fixes the missing-fields problem
            ├── UIButtonEditor
            ├── UIToggleEditor
            ├── UISliderEditor
            └── UIDropdownEditor
```

Each concrete editor is an empty class that only carries a `[CustomEditor]` attribute. All inspector logic lives in the base.

## Usage

Drop the `SelectableEditor/` folder into any `Editor/` directory inside your Unity project. To add a custom inspector for another `Selectable` subclass:

```csharp
[CustomEditor(typeof(YourComponent), true, isFallback = false)]
public class YourComponentEditor : UISelectableBaseEditor { }
```
