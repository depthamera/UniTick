using System.Collections.Generic;

namespace SamplePuzzle
{
    public class LevelBuilder
    {
        private int _maxGhosts = 0;

        private SimIdAllocator _allocator = new();
        private List<IEntitySpec> entities = new();

        public LevelBuilder Add(IEntitySpec entity)
        {
            entities.Add(entity);
            return this;
        }
        

        public void SetMaxGhosts(int maxGhosts)
        {
            _maxGhosts = maxGhosts;
        }

        public LevelDefinition Build()
        {
            var draft = new LevelDraft
            {
                MaxGhosts = _maxGhosts
            };

            foreach (var entity in entities)
            {
                entity.Register(draft, _allocator.Next());
            }
   
            return new LevelDefinition(draft);
        }
    }
}
