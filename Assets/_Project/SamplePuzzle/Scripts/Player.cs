namespace SamplePuzzle
{
    public readonly struct Player
    {
        public SimId Id { get; }
        public FixVector2 Position { get; }
        public Fix64 MoveSpeed { get; }
        public Player(SimId id, FixVector2 position, Fix64 moveSpeed)
        {
            Id = id;
            Position = position;
            MoveSpeed = moveSpeed;
        }
    
    }
}
