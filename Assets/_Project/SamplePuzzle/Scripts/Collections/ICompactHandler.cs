namespace SamplePuzzle.Collections
{
    public interface ICompactHandler<T> where T : struct
    {
        public bool ShouldRemove(ref T item);
        public void OnRemoved(int index, ref T item);
        public void OnMoved(int from, int to);
    }
}
