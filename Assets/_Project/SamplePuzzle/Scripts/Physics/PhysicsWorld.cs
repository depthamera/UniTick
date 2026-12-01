using SamplePuzzle.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEditor.Graphs;
using UnityEngine;

namespace SamplePuzzle.Physics
{
    public class PhysicsWorld
    {
        private readonly List<DynamicBody> _OLD_dynamicBodies = new();
        private readonly List<FixedBody> _OLD_staticBodies = new();
        private readonly List<FixedBody> _OLD_triggerBodies = new();

        public IDynamicBodyHandle OLD_CreateDynamicBody(FixVector2 position, FixVector2 size, FixVector2 offset)
        {
            var bounds = GetBounds(size, offset);

            var body = new DynamicBody(
                position: position,
                bounds: bounds);

            _OLD_dynamicBodies.Add(body);

            return body;
        }

        public IBodyHandle CreateFixedBody(FixVector2 position, FixVector2 size, FixVector2 offset)
        {
            var bounds = GetBounds(size, offset);

            var body = new FixedBody(
                position: position,
                bounds: bounds);

            _OLD_staticBodies.Add(body);

            return body;
        }

        public IBodyHandle CreateTriggerBody(FixVector2 position, FixVector2 size, FixVector2 offset)
        {
            var bounds = GetBounds(size, offset);
            var body = new FixedBody(
                position: position,
                bounds: bounds);
            _OLD_triggerBodies.Add(body);
            return body;
        }

        public void Place(IDynamicBodyHandle handle, FixVector2 targetPosition)
        {
            if (_OLD_dynamicBodies.Find(x => ReferenceEquals(x, handle)) is not DynamicBody body)
            {
                throw new ArgumentException("현재 월드에 존재하지 않는 오브젝트");
            }

            var bounds = body.Bounds.Translate(targetPosition);
            foreach (var staticBody in _OLD_staticBodies)
            {
                var staticBounds = staticBody.Bounds.Translate(staticBody.Position);
                if (bounds.Intersects(staticBounds))
                {
                    throw new ArgumentException("배치하려는 위치에 이미 오브젝트가 있음");
                }
            }

            body.Position = targetPosition;
        }

        public void ResolveMove()
        {
            foreach (var body in _OLD_dynamicBodies)
            {
                var move = body.PendingMove;
                var position = body.Position;

                if (move.X != Fix64.Zero)
                {
                    position.X += move.X;
                    var bounds = body.Bounds.Translate(position);

                    foreach (var other in _OLD_staticBodies)
                    {
                        var otherBounds = other.Bounds.Translate(other.Position);
                        if (!otherBounds.Intersects(bounds)) continue;

                        if (move.X > Fix64.Zero)
                            position.X = otherBounds.Min.X - body.Bounds.Max.X;
                        else
                            position.X = otherBounds.Max.X - body.Bounds.Min.X;

                        bounds = body.Bounds.Translate(position);
                    }
                }

                if (move.Y != Fix64.Zero)
                {
                    position.Y += move.Y;
                    var bounds = body.Bounds.Translate(position);

                    foreach (var other in _OLD_staticBodies)
                    {
                        var otherBounds = other.Bounds.Translate(other.Position);
                        if (!otherBounds.Intersects(bounds)) continue;

                        if (move.Y > Fix64.Zero)
                            position.Y = otherBounds.Min.Y - body.Bounds.Max.Y;
                        else
                            position.Y = otherBounds.Max.Y - body.Bounds.Min.Y;

                        bounds = body.Bounds.Translate(position);
                    }
                }

                body.Position = position;
                body.PendingMove = FixVector2.Zero;
            }
        }

        private static AABB GetBounds(FixVector2 size, FixVector2 offset)
        {
            var half = size / Fix64.FromInt(2);
            return new AABB(
                min: offset - half,
                max: offset + half);
        }

        public void CheckOverlaps(List<IBodyHandle> result)
        {
            Debug.Log($"Checking overlaps: {_OLD_dynamicBodies.Count} dynamic bodies, {_OLD_triggerBodies.Count} trigger bodies.");
            result.Clear();

            foreach (var dynamicBody in _OLD_dynamicBodies)
            {
                var dynamicBounds = dynamicBody.Bounds.Translate(dynamicBody.Position);
                foreach (var triggerBody in _OLD_triggerBodies)
                {
                    var triggerBounds = triggerBody.Bounds.Translate(triggerBody.Position);
                    if (dynamicBounds.Intersects(triggerBounds))
                    {
                        result.Add(triggerBody);
                    }
                }
            }
        }

        public void RemoveDynamicBody(IBodyHandle ghost)
        {
            if (ghost is not DynamicBody dynamicBody)
            {
                throw new ArgumentException("Ghost must be a DynamicBody.");
            }

            if (!_OLD_dynamicBodies.Remove(dynamicBody))
            {
                throw new ArgumentException("The specified ghost is not part of the world.");
            }
        }

        private struct SlotEntry { public int BodyIndex; public int Generation; }
        private readonly struct DeadDynamicBodyHandler : ICompactHandler<Body>
        {
            private readonly RefList<SlotEntry> _slots;
            private readonly RefList<int> _bodyToSlots;
            private readonly RefList<int> _freeSlots;

            public DeadDynamicBodyHandler
                (RefList<SlotEntry> slots, RefList<int> bodyToSlots, RefList<int> freeSlots)
            {
                _slots = slots;
                _bodyToSlots = bodyToSlots;
                _freeSlots = freeSlots;
            }

            public readonly bool ShouldRemove(ref Body item) => !item.Alive;
            public readonly void OnRemoved(int index, ref Body item)
            {
                var slotIndex = _bodyToSlots[index];
                _freeSlots.Add(slotIndex);
            }

            public void OnMoved(int from, int to)
            {
                var slotIndex = _bodyToSlots[from];

                _slots[slotIndex].BodyIndex = to;
                _bodyToSlots[to] = slotIndex;
            }
        }

        private RefList<Body> _staticBodies;
        private RefList<Body> _dynamicBodies;
        private RefList<SlotEntry> _statics = new();
        private RefList<SlotEntry> _dynamicSlots = new();
        private DeadDynamicBodyHandler _deadBodyHandler = new();
        private RefList<int> _dynamicBodyToSlots = new();
        private RefList<int> _freeSlots = new();
        private RefList<FixVector2> _pendingVectors = new();
        private RefList<ulong> _pendingBits = new();


        private ref Body LookUp(DynamicHandle handle)
        {
            ref var slot = ref _dynamicSlots[handle.SlotIndex];

            Debug.Assert(slot.Generation == handle.Generation, "죽은 핸들");
            return ref _staticBodies[slot.BodyIndex];
        }

        private void SweepDeadBodies()
        {
            _dynamicBodies.Compact(ref _deadBodyHandler);
            _pendingVectors.Resize(_dynamicBodies.Count);
            _pendingBits.Resize(_dynamicBodies.Count >> 6 + 1);
        }

        public DynamicHandle CreateDynamicBody(SimId id, FixVector2 position, FixVector2 size)
        {
            int bodyIndex = _dynamicBodies.Count - 1;
            ref var body = ref _dynamicBodies.Add();
            body.Position = position;
            var half = size / Fix64.FromInt(2);
            body.Bounds = new AABB(-half, half);

            if (!_freeSlots.TryPopBack(out var slotIndex))
            {
                slotIndex = _dynamicSlots.Count;
                _dynamicSlots.Add();
            }

            ref var slot = ref _dynamicSlots[slotIndex];
            slot.BodyIndex = bodyIndex;
            _dynamicBodyToSlots[bodyIndex] = slotIndex;

            return new DynamicHandle(slotIndex, slot.Generation);
        }

        public bool RemoveDynamicBody(DynamicHandle handle)
        {
            ref var slot = ref _dynamicSlots[handle.SlotIndex];

            if (handle.Generation != slot.Generation)
            {
                return false;
            }

            slot.Generation++;
            _staticBodies[slot.BodyIndex].Alive = false;

            return true;
        }

        private void MoveDynamicBody(int bodyIndex, FixVector2 pending)
        {
#if UNITY_ASSERTIONS
            Debug.Assert(_dynamicBodies[bodyIndex].Alive, "죽은 바디를 이동시키려 함");
#endif

            ref var body = ref _dynamicBodies[bodyIndex];
            var position = body.Position;

            if (pending.X != Fix64.Zero)
            {
                position.X += pending.X;
                var bounds = body.Bounds.Translate(position);

                for (int i = 0; i < _statics.Count; ++i)
                {
                    var staticBody = _staticBodies[_statics[i].BodyIndex];
                    var otherBounds = staticBody.Bounds.Translate(staticBody.Position);
                    if (!otherBounds.Intersects(bounds)) continue;

                    if (pending.X > Fix64.Zero)
                        position.X = otherBounds.Min.X - body.Bounds.Max.X;
                    else
                        position.X = otherBounds.Max.X - body.Bounds.Min.X;

                    bounds = body.Bounds.Translate(position);
                }
            }

            if (pending.Y != Fix64.Zero)
            {
                position.Y += pending.Y;
                var bounds = body.Bounds.Translate(position);

                for (int i = 0; i < _statics.Count; ++i)
                {
                    var staticBody = _staticBodies[_statics[i].BodyIndex];
                    var otherBounds = staticBody.Bounds.Translate(staticBody.Position);
                    if (!otherBounds.Intersects(bounds)) continue;

                    if (pending.Y > Fix64.Zero)
                        position.Y = otherBounds.Min.Y - body.Bounds.Max.Y;
                    else
                        position.Y = otherBounds.Max.Y - body.Bounds.Min.Y;

                    bounds = body.Bounds.Translate(position);
                }
            }
        }

        public void Step(IReadOnlyList<MoveRequest> requests)
        {
            SweepDeadBodies();

            foreach(var request in requests)
            {
                int bodyIndex = _dynamicSlots[request.Handle.SlotIndex].BodyIndex;
                int word = bodyIndex >> 6;
                int bit = bodyIndex & 63;

#if UNITY_ASSERTIONS
                Debug.Assert(request.Handle.Generation == _dynamicSlots[request.Handle.SlotIndex].Generation, "죽은 핸들: " + request.Handle.SlotIndex);
#endif

                _pendingVectors[bodyIndex] = request.Pending;
                _pendingBits[word] |= (1ul << bit);
            }

            for(int w = 0; w < _pendingBits.Count; ++w)
            {
                ulong bits = _pendingBits[w];
                while(bits != 0)
                {
                    int b = math.tzcnt(bits);
                    int bodyIndex = (w << 6) | b;
                    MoveDynamicBody(bodyIndex, _pendingVectors[bodyIndex]);
                    bits &= bits - 1;
                }

                _pendingBits[w] = 0;
            }
        }
    }
}