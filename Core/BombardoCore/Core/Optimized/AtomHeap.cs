using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

// (100 * 1024 * 1024) / 24

namespace Bombardo.Core.Optimized
{
    public unsafe class AtomHeap
    {
        private int    _size;
        private IntPtr _heap;
        private Atom*  _heapFreeHead;
        private Atom*  _heapActive;
        private Atom*  _heapPassive;

        public List<IntPtr> ActiveAtoms = new List<IntPtr>();

        public AtomHeap(int size = 64 * 1024)
        {
            _size        = size;
            _heap        = Marshal.AllocHGlobal(sizeof(Atom) * _size * 2);
            _heapActive  = (Atom*)_heap;
            _heapPassive = _heapActive + _size;
            Initialize(_heapActive);
            Initialize(_heapPassive);
            _heapFreeHead = _heapActive;
        }

        ~AtomHeap()
        {
            Marshal.FreeHGlobal(_heap);
        }

        private void Initialize(Atom* heap)
        {
            // Build one straight list
            for (int i = 0; i < _size; i++)
                AtomUtils.SetUnused(&heap[i], &heap[i + 1]);
            AtomUtils.SetUnused(&heap[_size - 1], (Atom*)0);
        }

        public Atom* NewAtom()
        {
            var free = _heapFreeHead;
            if (_heapFreeHead != null && _heapFreeHead->IsUnused())
                _heapFreeHead = _heapFreeHead->Pair.tail;
            return free;
        }

        public void ExecuteGC()
        {
            // Swap heaps
            {
                Atom* temp = _heapActive;
                _heapActive  = _heapPassive;
                _heapPassive = temp;
                Initialize(_heapActive);
                _heapFreeHead = _heapActive;
            }

            // Move all active atoms (in use)
            foreach (var ptr in ActiveAtoms)
            {
                AtomIterator.WalkTreeLeft((Atom*)ptr, MoveAtom);
            }

            // Update links
            for (int i = 0; i < _size; i++)
            {
                Atom* moved = &_heapActive[i];
                if (moved->IsPair())
                {
                    moved->Pair.head = UnwoundLink(moved->Pair.head);
                    moved->Pair.tail = UnwoundLink(moved->Pair.tail);
                }
            }

            // Clear old atoms
            for (int i = 0; i < _size; i++)
            {
                Atom* moved = &_heapPassive[i];
                if (moved->IsUnused()) continue;
                if (moved->IsMoved()) continue;
                // Clear code
                // TODO: Add reference clearing
            }

            void MoveAtom(Atom* atom)
            {
                var movedAtom = NewAtom();
                *movedAtom = *atom;
                AtomUtils.SetMoved(atom, movedAtom);
            }

            Atom* UnwoundLink(Atom* atom)
            {
                return atom->IsMoved() ? atom->Pair.tail : atom;
            }
        }
    }
}