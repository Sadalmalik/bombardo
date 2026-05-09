using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

// (100 * 1024 * 1024) / 24

namespace Bombardo.Core.Optimized
{
    public class AtomHeap
    {
        private int _size;
        private Atom[] _heapActive;
        private Atom[] _heapPassive;

        public AtomHeap(int size = 64 * 1024)
        {
            _size = size;
            _heapActive = new Atom[_size];
            _heapPassive = new Atom[_size];
            Initialize(_heapActive);
            Initialize(_heapPassive);
        }

        private void Initialize(Atom[] heap)
        {
            for (int i = 0; i < _size; i++)
                heap[i].SetUnused(i + 1);
            heap[_size-1].SetUnused(-1);
        }

        private void SwapHeaps()
        {
            (_heapActive, _heapPassive) = (_heapPassive, _heapActive);
        }

        public void ExecuteGC()
        {
            
        }
        
        public delegate void AtomHandler(ref Atom atom);
        
        public void WalkTree(long root, AtomHandler handler)
        {
            var stack = new Stack<long>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var address = stack.Pop();
                if (address<0) continue;
                handler(ref _heapActive[address]);
                if (!_heapActive[address].IsPair()) continue;
                
                
            }
            if (_heapActive[address].IsPair())
            {
                WalkTree()
            }
        }
    }
}