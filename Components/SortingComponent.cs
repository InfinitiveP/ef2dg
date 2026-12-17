namespace ef2dg
{
    /// <summary>
    /// Draw-order settings of a world object for scenes with <see cref="Scene.YSortWorld"/> enabled.
    /// Without this component an object uses layer 0 and the automatic pivot.
    ///
    /// Objects are sorted by layer first (higher is drawn on top), then by pivot Y:
    /// the lower the pivot on screen, the closer the object is to the camera and the later it is drawn.
    /// </summary>
    public class SortingComponent : Component
    {
        /// <summary>Higher layers are drawn on top regardless of Y. Ground decals: -1, effects above everything: 1.</summary>
        public int SortingLayer { get; set; }

        /// <summary>
        /// true: pivot is the bottom of the PhysicsBody (the feet), or the bottom of the object's box when there is no body.
        /// false: pivot is the object's position. <see cref="PivotOffsetY"/> is added in both cases.
        /// </summary>
        public bool AutoPivot { get; set; } = true;

        /// <summary>Pivot shift along Y in world units, e.g. to the base of a tree trunk.</summary>
        public float PivotOffsetY { get; set; }

        public override void Draw(SpriteRenderer renderer, Camera camera) { }
    }
}
