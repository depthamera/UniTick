namespace SamplePuzzle
{
    public readonly struct Wall
    {
        public FixVector2 Position { get; }
        public Wall(FixVector2 position)
        {
            Position = position;
        }
    }
}
