namespace SamplePuzzle
{
    public readonly struct Button
    {
        public SimId Id { get; }
        public FixVector2 Position { get; }

        public Button(SimId id, FixVector2 position)
        {
            Id = id;
            Position = position;
        }
    }
}
