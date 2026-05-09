using System.Runtime.CompilerServices;

namespace Bombardo.Core.Optimized
{
    public static class AtomExtensions
    {
#region Common Getters

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetAtomType(this ref Atom atom)
            => atom.Header & AtomType.Mask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetAtomTypeExtra(this ref Atom atom)
            => atom.Header & AtomType.ReverseMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsEmpty(this ref Atom atom)
            => atom.GetAtomType() == AtomType.Pair && atom.Pair.IsEmpty;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsPair(this ref Atom atom)
            => atom.GetAtomType() == AtomType.Pair;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsBool(this ref Atom atom)
            => atom.GetAtomType() == AtomType.Bool;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNumber(this ref Atom atom)
            => atom.GetAtomType() == AtomType.Number;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsSymbol(this ref Atom atom)
            => atom.GetAtomType() == AtomType.Symbol;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsString(this ref Atom atom)
            => atom.GetAtomType() == AtomType.String;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsFunction(this ref Atom atom)
            => atom.GetAtomType() == AtomType.Function;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsContext(this ref Atom atom)
            => atom.GetAtomType() == AtomType.Context;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNative(this ref Atom atom)
            => atom.GetAtomType() == AtomType.Native;

#endregion


#region Constructors

        public static void SetUnused(this ref Atom atom, long next)
        {
            atom.Header    = AtomType.Unused;
            atom.Pair.head = -2;
            atom.Pair.tail = next;
        }

        public static void SetMoved(this ref Atom atom, long next)
        {
            atom.Header    = AtomType.Moved;
            atom.Pair.head = -2;
            atom.Pair.tail = next;
        }

        public static void SetPair(this ref Atom atom, long head = -1, long tail = -1)
        {
            atom.Header    = AtomType.Pair;
            atom.Pair.head = head;
            atom.Pair.tail = tail;
        }

        public static void SetBool(this ref Atom atom, bool value)
        {
            atom.Header  = AtomType.Bool;
            atom.Boolean = value;
        }

        public static void SetSymbol(this ref Atom atom, string symbol)
        {
            atom.Header = AtomType.Symbol;
            atom.String = symbol;
        }

        public static void SetString(this ref Atom atom, string value)
        {
            atom.Header = AtomType.String;
            atom.String = value;
        }

        public static void SetContext(this ref Atom atom, Context context)
        {
            atom.Header  = AtomType.Context;
            atom.Context = context;
        }

        public static void SetNative(this ref Atom atom, object @object)
        {
            atom.Header = AtomType.Native;
            atom.Object = @object;
        }

#endregion


#region Number Constructors

        public static void SetNumber(this ref Atom atom, byte value)
        {
            atom.Header = AtomType.Number | Number.UINT_8;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, sbyte value)
        {
            atom.Header = AtomType.Number | Number.SINT_8;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, ushort value)
        {
            atom.Header = AtomType.Number | Number.UINT16;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, short value)
        {
            atom.Header = AtomType.Number | Number.SINT16;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, char value)
        {
            atom.Header = AtomType.Number | Number._CHAR_;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, uint value)
        {
            atom.Header = AtomType.Number | Number.UINT32;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, int value)
        {
            atom.Header = AtomType.Number | Number.SINT32;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, ulong value)
        {
            atom.Header = AtomType.Number | Number.UINT64;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, long value)
        {
            atom.Header = AtomType.Number | Number.SINT64;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, float value)
        {
            atom.Header = AtomType.Number | Number.SINGLE;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, double value)
        {
            atom.Header = AtomType.Number | Number.DOUBLE;
            atom.Number = Number.Create(value);
        }

        public static void SetNumber(this ref Atom atom, decimal value)
        {
            atom.Header = AtomType.Number | Number.DECIMAL;
            atom.Number = Number.Create(value);
        }

#endregion
    }
}