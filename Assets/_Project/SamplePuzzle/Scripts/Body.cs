namespace SamplePuzzle
{
    public struct Body
    {
        public SimId Id { get; }
        public FixVector2 Position { get; internal set; }
        internal AABB Bounds { get; set; }
        internal bool Alive { get; set; }

        public Body(SimId id, FixVector2 position, AABB bounds, bool alive = true)
        {
            Id = id;
            Position = position;
            Bounds = bounds;
            Alive = alive;
        }
    }
}
