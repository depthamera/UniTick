namespace SamplePuzzle
{
    public sealed class WallSpec : IEntitySpec
    {
        public FixVector2 Position { get; }
        public void Register(LevelDraft draft, SimId id)
        {
            draft.Walls.Add(new Wall(Position));
        }
    }    
}
