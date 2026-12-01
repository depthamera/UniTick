using System;

namespace SamplePuzzle.Physics
{
    public readonly struct DynamicHandle : IEquatable<DynamicHandle>
    {
        internal int SlotIndex { get; }
        internal int Generation { get; }

        internal DynamicHandle(int slotIndex, int generation)
        {
            SlotIndex = slotIndex;
            Generation = generation;
        }

        public readonly bool Equals(DynamicHandle other) => 
            SlotIndex == other.SlotIndex && Generation == other.Generation;

        public override readonly bool Equals(object obj) =>
            obj is DynamicHandle other && Equals(other);

        public override readonly int GetHashCode() => HashCode.Combine(SlotIndex, Generation);

        public static bool operator ==(DynamicHandle a, DynamicHandle b) => a.Equals(b);
        public static bool operator !=(DynamicHandle a, DynamicHandle b) => !a.Equals(b);
    }
}
