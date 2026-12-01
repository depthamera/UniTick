namespace SamplePuzzle
{
    public class ButtonSpec : IEntitySpec
    {
        public FixVector2 Position { get; }
        public void Register(LevelDraft draft, SimId id)
        {
            draft.Buttons.Add(new Button(id, Position));
        }
    
    }
}
