using System;
using System.Collections.Generic;

namespace Bombardo.Core.Optimized
{
    public unsafe delegate void AtomHandler(Atom* atom);
    
    public static unsafe class AtomIterator
    {
        public static void WalkList(Atom* root, AtomHandler Handler)
        {
            for (var head = root; head != null && head->IsPair(); head = head->Pair.tail)
            {
                Handler(head->Pair.head);
            }
        }

        public static void WalkTreeLeft(Atom* root, AtomHandler Handler)
        {
            var stack = new Stack<IntPtr>();
            stack.Push((IntPtr) root);
            while (stack.Count>0)
            {
                var atom = (Atom*) stack.Pop();
                if (atom == null) continue;
                if (atom->IsPair())
                {
                    stack.Push((IntPtr) atom->Pair.tail);
                    stack.Push((IntPtr) atom->Pair.head);
                }
                Handler(atom);
            }
        }

        public static void WalkTreeRight(Atom* root, AtomHandler Handler)
        {
            var stack = new Stack<IntPtr>();
            stack.Push((IntPtr) root);
            while (stack.Count>0)
            {
                var atom = (Atom*) stack.Pop();
                if (atom == null) continue;
                if (atom->IsPair())
                {
                    stack.Push((IntPtr) atom->Pair.head);
                    stack.Push((IntPtr) atom->Pair.tail);
                }
                Handler(atom);
            }
        }
    }
}