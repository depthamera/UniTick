
namespace SamplePuzzle
{
    public readonly struct Door
    {
        public SimId Id { get; }
        public FixVector2 Position { get; }
        public SimId OpenedBy { get; }
        public bool IsOpen { get; } 

        public Door(SimId id, FixVector2 position, SimId openedBy)
        {
            Id = id;
            Position = position;
            OpenedBy = openedBy;
            IsOpen = false;
        }
    }
}
