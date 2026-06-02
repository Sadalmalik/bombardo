using System;
using System.Collections.Generic;
using Bombardo.Core.Optimized;
using Atom = Bombardo.Core.Optimized.Atom;

namespace Bombardo.Tests
{
    public static class Program
    {
        private static HashSet<string> m_Pool;

        public static unsafe void Main(string[] argsArray)
        {
            m_Pool = new HashSet<string>();
            var heap = new AtomHeap(100);

            Atom* head1 = null;
            Atom* head2 = null;
            Atom* list1 = null;
            Atom* list2 = null;
            for (int i = 0; i < 15; i++)
            {
                var node = CreatePair();
                
                if (list1 != null) list1->Pair.tail = node;
                if (head1 == null) head1 = node;
                list1 = node;
                list1->Pair.head = CreateString($"Left-{i}");
                
                node = CreatePair();
                
                if (list2 != null) list2->Pair.tail = node;
                if (head2 == null) head2            = node;
                list2            = node;
                list2->Pair.head = CreateString($"Right-{i}");
            }

            Console.WriteLine("List 1:");
            AtomIterator.WalkList(head1, atom => Console.WriteLine($"  {atom->Header} : {atom->String}"));
            
            Console.WriteLine("List 2:");
            AtomIterator.WalkList(head2, atom => Console.WriteLine($"  {atom->Header} : {atom->String}"));

            Atom* CreatePair(Atom* head = null, Atom* tail = null)
            {
                var pair = heap.NewAtom();
                AtomUtils.SetPair(pair, head, tail);
                return pair;
            }

            Atom* CreateString(string str)
            {
                m_Pool.Add(str);
                var pair = heap.NewAtom();
                AtomUtils.SetString(pair, str);
                return pair;
            }
        }
    }
}