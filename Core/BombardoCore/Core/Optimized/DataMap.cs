using System.Collections.Generic;

namespace Bombardo.Core.Optimized
{
    // Objects holder for C# GC
    public class DataMap<TData>
    {
        private static DataMap<TData> _instance;
        public static DataMap<TData> Instance
        {
            get => _instance ??= new DataMap<TData>();
        }

        private Dictionary<TData, int> _dict;

        public DataMap()
        {
            _dict = new Dictionary<TData, int>();
        }

        public bool Check(TData data)
        {
            return _dict.TryGetValue(data, out var count) && count > 0;
        }

        public void Add(TData data)
        {
            if (!_dict.TryGetValue(data, out var count))
                count = 0;
            _dict[data] = count + 1;
        }

        // Return true if no more entries left
        public bool Remove(TData data)
        {
            if (!_dict.TryGetValue(data, out var count))
                return true;
            if (count > 1)
            {
                _dict[data] = count - 1;
                return false;
            }
            _dict.Remove(data);
            return true;
        }
    }
}