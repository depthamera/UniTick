namespace SamplePuzzle
{
    public sealed class PlayerSpec : IEntitySpec
    {   

        public FixVector2 Position { get; }
        public Fix64 MoveSpeed { get; }

        public PlayerSpec(FixVector2 startPosition, Fix64 moveSpeed)
        {
            Position = startPosition;
            MoveSpeed = moveSpeed;
        }

        public void Register(LevelDraft draft, SimId id)
        {
            draft.Player = new Player(id, Position, MoveSpeed);
        }
    }
}
