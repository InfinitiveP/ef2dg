# Scene

🌐 **Русский** · [English](../../ef2dg_Docs_en/02_Architecture/Scene.md)

`Scene` — абстрактный контейнер уровня. Он содержит `Entities`, `Map`, `InstanceName`, `FilePath`, `ActiveCamera`, `SimulationPadding` и настройки освещения `Lighting` ([Освещение](../05_Guides/Освещение.md)). Наследник обязан реализовать `Load(ResourceManager, IInputContext)`.

`FixedUpdate` и `Update` вызывают одноимённые методы сущностей только в зоне камеры с запасом `SimulationPadding`, если у сущности не включён `AlwaysActive`.

Отрисовка разделена на фазы, которые `Engine` вызывает по отдельности:

1. `DrawWorld` — слои `Background` и `Ground`, видимые не-UI сущности, затем `Foreground`. Сущности идут в порядке иерархии, а при `YSortWorld = true` — по Y-сортировке (см. ниже);
2. освещение сцены (`LightingRenderer`), если оно включено;
3. `DrawEditorOverlay` — отладочные гизмо и хитбоксы поверх света;
4. `DrawUI` — сущности с `IsUI = true` экранной камерой; HUD не затемняется.

`Draw` сохранён и вызывает те же три фазы подряд без освещения.

## Y-сортировка

Для вида сверху включите `YSortWorld` (меню **Edit → Y-Sort World Objects**, сохраняется с уровнем). Тогда видимые сущности мира рисуются в таком порядке:

1. по слою [SortingComponent](../03_Modules/Каталог%20компонентов.md#sortingcomponent).`SortingLayer` — больший слой поверх;
2. по точке опоры: чем ниже она на экране, тем ближе объект к камере и тем позже он рисуется;
3. при равенстве — по порядку в иерархии.

Точка опоры по умолчанию — низ `PhysicsBody` (ноги), а без него — низ объекта: `Position.Y − Scale.Y / 2`. `SortingComponent.PivotOffsetY` сдвигает её, `AutoPivot = false` считает от `Position.Y`. В платформерах `YSortWorld` выключен: там нужен порядок иерархии. Сравнение доступно как `Scene.CompareDrawOrder`, точка опоры — `Scene.SortPivotY`.

`GameScene` создаёт стартового игрока при новой сцене. `UIScene` создаёт служебный тайлмап и использует элементы с `ButtonComponent`.
