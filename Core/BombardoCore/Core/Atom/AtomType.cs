using System.Runtime.CompilerServices;

namespace Bombardo.Core
{
    public static class AtomType
    {
        public const int Undefined = -1;
        public const int Pair      = 0;
        public const int Symbol    = 1;
        public const int String    = 2;
        public const int Bool      = 3;
        public const int Number    = 4;
        public const int Function  = 5;
        public const int Context   = 6;
        public const int Native    = 7;

        public static string ToString(int type)
        {
            switch (type)
            {
                case Pair:     return "List";
                case Symbol:   return "Symbol";
                case String:   return "String";
                case Bool:     return "Bool";
                case Number:   return "Number";
                case Function: return "Function";
                case Context:  return "Context";
                case Native:   return "Native";
                default:       return "Undefined";
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsEmpty(this Atom atom)
            => atom.type == AtomType.Pair && atom.pair.IsEmpty;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsPair(this Atom atom)
            => atom.type == AtomType.Pair;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsSymbol(this Atom atom)
            => atom.type == AtomType.Symbol;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsString(this Atom atom)
            => atom.type == AtomType.String;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsBool(this Atom atom)
            => atom.type == AtomType.Bool;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNumber(this Atom atom)
            => atom.type == AtomType.Number;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsFunction(this Atom atom)
            => atom.type == AtomType.Function;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsContext(this Atom atom)
            => atom.type == AtomType.Context;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNative(this Atom atom)
            => atom.type == AtomType.Native;
    }
}