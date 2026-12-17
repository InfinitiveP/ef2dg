# Scene

🌐 **English** · [Русский](../../ef2dg_Docs/02_Architecture/Scene.md)

`Scene` is the abstract level container. It holds `Entities`, `Map`, `InstanceName`, `FilePath`, `ActiveCamera`, `SimulationPadding` and the `Lighting` settings ([Lighting](../05_Guides/Lighting.md)). A derived class must implement `Load(ResourceManager, IInputContext)`.

`FixedUpdate` and `Update` call the matching entity methods only inside the camera area extended by `SimulationPadding`, unless the entity has `AlwaysActive` enabled.

Drawing is split into phases that `Engine` calls separately:

1. `DrawWorld` — the `Background` and `Ground` layers, visible non-UI entities, then `Foreground`. Entities follow the hierarchy order, or the Y-sort order when `YSortWorld = true` (see below);
2. scene lighting (`LightingRenderer`), if enabled;
3. `DrawEditorOverlay` — debug gizmos and hitboxes on top of the lighting;
4. `DrawUI` — entities with `IsUI = true`, drawn with the screen camera; the HUD is never darkened.

`Draw` is kept and simply calls the three drawing phases in a row, without lighting.

## Y-sorting

For a top-down view enable `YSortWorld` (menu **Edit → Y-Sort World Objects**, saved with the level). Visible world entities are then drawn in this order:

1. by [SortingComponent](../03_Modules/Component%20Catalog.md#sortingcomponent).`SortingLayer` — a higher layer is drawn on top;
2. by pivot: the lower it is on screen, the closer the object is to the camera and the later it is drawn;
3. on a tie — by hierarchy order.

The default pivot is the bottom of the `PhysicsBody` (the feet), or the bottom of the object without one: `Position.Y − Scale.Y / 2`. `SortingComponent.PivotOffsetY` shifts it, `AutoPivot = false` measures from `Position.Y`. Platformers keep `YSortWorld` off: they need the hierarchy order. The comparison is available as `Scene.CompareDrawOrder`, the pivot as `Scene.SortPivotY`.

`GameScene` creates a starter player for a new scene. `UIScene` creates a service tilemap and works with `ButtonComponent` elements.
