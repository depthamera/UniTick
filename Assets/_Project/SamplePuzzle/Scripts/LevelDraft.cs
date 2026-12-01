using System.Collections.Generic;

namespace SamplePuzzle
{
    public sealed class LevelDraft
    {

        public List<Door> Doors { get; internal set; } = new();
        public List<Button> Buttons { get; internal set; } = new();
        public List<Wall> Walls { get; internal set; } = new();
        public Player Player { get; internal set; }
        
        public int MaxGhosts { get; internal set; } = 0;

    }
}
