using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Bombardo.Core.Optimized
{
    [StructLayout(LayoutKind.Explicit, Size = sizeof(decimal))]
    public struct Number
    {
        public const int UINT_8  = 0;
        public const int SINT_8  = 1;
        public const int UINT16  = 2;
        public const int SINT16  = 3;
        public const int _CHAR_  = 4;
        public const int UINT32  = 5;
        public const int SINT32  = 6;
        public const int UINT64  = 7;
        public const int SINT64  = 8;
        public const int SINGLE  = 9;
        public const int DOUBLE  = 10;
        public const int DECIMAL = 11;
        
        [FieldOffset(0)] public byte    val__uint8;
        [FieldOffset(0)] public sbyte   val__sint8;
        [FieldOffset(0)] public ushort  val_uint16;
        [FieldOffset(0)] public short   val_sint16;
        [FieldOffset(0)] public char    val___char;
        [FieldOffset(0)] public uint    val_uint32;
        [FieldOffset(0)] public int     val_sint32;
        [FieldOffset(0)] public ulong   val_uint64;
        [FieldOffset(0)] public long    val_sint64;
        [FieldOffset(0)] public float   val_single;
        [FieldOffset(0)] public double  val_double;
        [FieldOffset(0)] public decimal val_decimal;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(byte    value) => new Number{val__uint8 = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(sbyte   value) => new Number{val__sint8 = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(ushort  value) => new Number{val_uint16 = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(short   value) => new Number{val_sint16 = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(char    value) => new Number{val___char = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(uint    value) => new Number{val_uint32 = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(int     value) => new Number{val_sint32 = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(ulong   value) => new Number{val_uint64 = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(long    value) => new Number{val_sint64 = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(float   value) => new Number{val_single = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(double  value) => new Number{val_double = value};
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Number Create(decimal value) => new Number{val_decimal = value};
    }
}