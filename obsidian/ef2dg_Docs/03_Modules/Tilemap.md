# Tilemap

🌐 **Русский** · [English](../../ef2dg_Docs_en/03_Modules/Tilemap.md)

`Tilemap` содержит `Layers`, `TileConfigs`, `TileSizeInWorld` и `BasePixelSize`. Новая карта получает слои `Background`, `Ground` и `Foreground`; коллизии по умолчанию включены только у `Ground`.

`DrawLayer` перебирает только клетки в области камеры с запасом, получает текстуру из [ResourceManager](../01_Core_Engine/ResourceManager.md) и применяет настройки масштаба, UV, отражения и анимации. `HasCollision` проверяет тайлы с `Solid`, `SlopeLeft` и `SlopeRight`; `GetSlopeFloorY` возвращает высоту пола для физики.

В редакторе тайл хранится как путь к изображению по координатам сетки. Настройки `TileSettings` сохраняются вместе с уровнем.

## Варианты тайлов

Ключ тайла может называть вариант: `assets/Tiles/wall.png#narrow` рисуется текстурой `assets/Tiles/wall.png`, но имеет свою запись в `TileConfigs` — хитбокс, отражение, масштаб. Так одна текстура получает коллизию под конкретную клетку. Путь к текстуре даёт `Tilemap.TexturePathOf`.

Варианты с меткой `#runtime:` (`Tilemap.RuntimeVariantMarker`) ставят компоненты во время игры, например след препятствия под деревом. `SceneSerializer` не сохраняет такие клетки и их `TileConfigs` (`Tilemap.IsRuntimeTile`): Play Mode не восстанавливает сцену, и без этого после сохранения осталась бы устаревшая коллизия.
