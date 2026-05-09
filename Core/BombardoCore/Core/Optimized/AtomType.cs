namespace Bombardo.Core.Optimized
{
    public static class AtomType
    {
        public const int Mask        = 0x7F000000;
        public const int ReverseMask = 0x00FFFFFF;
        public const int Unused      = 0 << 24; // Allocation special
        public const int Moved       = 1 << 24; // GC special
        public const int Pair        = 2 << 24;
        public const int Bool        = 3 << 24;
        public const int Number      = 4 << 24;
        public const int Symbol      = 5 << 24;
        public const int String      = 6 << 24;
        public const int Function    = 7 << 24;
        public const int Context     = 8 << 24;
        public const int Native      = 9 << 24;

        public static string ToString(int type)
        {
            switch (type)
            {
                case Unused:   return "Unused";
                case Moved:    return "Moved";
                case Pair:     return "List";
                case Bool:     return "Bool";
                case Number:   return "Number";
                case Symbol:   return "Symbol";
                case String:   return "String";
                case Function: return "Function";
                case Context:  return "Context";
                case Native:   return "Native";
                default:       return "Undefined";
            }
        }
    }
}