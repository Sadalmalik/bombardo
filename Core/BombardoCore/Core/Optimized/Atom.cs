using System;
using System.Runtime.InteropServices;

namespace Bombardo.Core.Optimized
{
    // @formatter:off
    // 16 bytes
    [StructLayout(LayoutKind.Auto, Pack = 1, Size = 2 * sizeof(long))]
    public unsafe struct Pair
    {
        public Atom* head;
        public Atom* tail;

        public bool IsEmpty => head == null && tail == null;
    }

    //  Header | Metadata | Content
    // 4 bytes | 4 bytes  | 16 bytes
    [StructLayout(LayoutKind.Explicit, Pack = 1, Size = 24)]
    public unsafe struct Atom
    {
        [FieldOffset(0)]               public int Header;
        [FieldOffset(sizeof(int))]     public int Metadata;
        
        [FieldOffset(2 * sizeof(int))] public Pair Pair;
        [FieldOffset(2 * sizeof(int))] public string String;
        [FieldOffset(2 * sizeof(int))] public bool Boolean;
        [FieldOffset(2 * sizeof(int))] public Number Number;
        [FieldOffset(2 * sizeof(int))] public Function Function;
        [FieldOffset(2 * sizeof(int))] public Context Context;
        [FieldOffset(2 * sizeof(int))] public object Object;
    }
    // @formatter:on
}