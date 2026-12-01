using System;

namespace SamplePuzzle.Physics
{
    public readonly struct MoveRequest : IEquatable<MoveRequest>
    {
        public DynamicHandle Handle { get; }
        public FixVector2 Pending { get; }
        public MoveRequest(DynamicHandle handle, FixVector2 pending)
        {
            Handle = handle;
            Pending = pending;
        }


        public readonly bool Equals(MoveRequest other) => 
            Handle == other.Handle && Pending == other.Pending;

        public override readonly bool Equals(object obj) => obj is MoveRequest other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Handle, Pending);

        public static bool operator ==(MoveRequest a, MoveRequest b) => a.Equals(b);
        public static bool operator !=(MoveRequest a, MoveRequest b) => !a.Equals(b);
    }
}
