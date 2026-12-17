# Tilemap

🌐 **English** · [Русский](../../ef2dg_Docs/03_Modules/Tilemap.md)

`Tilemap` contains `Layers`, `TileConfigs`, `TileSizeInWorld` and `BasePixelSize`. A new map gets the `Background`, `Ground` and `Foreground` layers; by default only `Ground` has collisions enabled.

`DrawLayer` iterates only over cells inside the camera area plus a margin, gets the texture from [ResourceManager](../01_Core_Engine/ResourceManager.md) and applies scale, UV, flipping and animation settings. `HasCollision` checks `Solid`, `SlopeLeft` and `SlopeRight` tiles; `GetSlopeFloorY` returns the floor height for physics.

In the editor a tile is stored as an image path at grid coordinates. `TileSettings` are saved together with the level.

## Tile variants

A tile key may name a variant: `assets/Tiles/wall.png#narrow` is drawn with the `assets/Tiles/wall.png` texture but has its own `TileConfigs` entry — hitbox, flipping, scale. This gives one texture collision fitted to a specific cell. `Tilemap.TexturePathOf` returns the texture path.

Variants marked `#runtime:` (`Tilemap.RuntimeVariantMarker`) are placed by components during play, e.g. an obstacle footprint under a tree. `SceneSerializer` does not save such cells or their `TileConfigs` (`Tilemap.IsRuntimeTile`): Play Mode does not restore the scene, so otherwise a save would keep stale collision.
