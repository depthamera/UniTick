namespace SamplePuzzle
{
    public class DoorSpec : IEntitySpec
    {
        public FixVector2 Position { get; }
        public SimId OpenedBy { get; }
        
        public void Register(LevelDraft draft, SimId id)
        {
            draft.Doors.Add(new Door(id, Position, OpenedBy));
        }
    }
}
