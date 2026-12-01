using System;
using System.Collections.Generic;
using UnityEngine;

namespace SamplePuzzle.Collections
{
    public class RefList<T> where T : struct
    {
        private T[] _items;
        private int _count;

        public RefList(int capacity = 16) => _items = new T[capacity];
        public int Count => _count;
        public ref T this[int i] { 
            get
            {
                if ((uint)i >= (uint)_count) throw new IndexOutOfRangeException();
                return ref _items[i];
            }
        }


        public ref T Add()
        {
            if (_count == _items.Length)
                Array.Resize(ref _items, _items.Length * 2);

#if UNITY_ASSERTIONS
            ref var item = ref _items[_count + 1];
            Debug.Assert(EqualityComparer<T>.Default.Equals(item, default), "새로 추가된 원소가 기본값으로 초기화되지 않음");
#endif

            return ref _items[_count++];
        }

        public void Clear() {
            Array.Clear(_items, 0, _items.Length);
            _count = 0;
        }

        public void Compact<THandler>(ref THandler handler)
            where THandler : struct, ICompactHandler<T>
        {
            int write = 0;

            for (int read = 0; read < _count; ++read) 
            {
                ref T item = ref _items[read];

                if (handler.ShouldRemove(ref item))
                {
                    handler.OnRemoved(read, ref item);
                    continue;
                }
                    

                if (write != read) 
                {
                    _items[write] = item;
                    handler.OnMoved(read, write);
                }

                write++;
            }

            Array.Clear(_items, _count, _count - write);
            _count = write;
        }

        public void Add(in T item) => Add() = item;

        public bool TryPopBack(out T result)
        {
            if (_count > 0) {
                result = _items[--_count];
                return true;
            }

            result = default;
            return false;
        }

        public void Fill(T item)
        {
            for (int i = 0; i < _count; i++)
            {
                _items[i] = item;
            }
        }

        public void Resize(int count)
        {
            if(count < 0) throw new ArgumentOutOfRangeException(nameof(count));

            if(count > _items.Length)
                Array.Resize(ref _items, count);

            while(_count < count)
                _items[_count++] = default;

            _count = count;
        }
    }
}
