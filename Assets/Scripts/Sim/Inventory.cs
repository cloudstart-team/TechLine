using System;
using System.Collections.Generic;

namespace TechLine.Sim
{
    public sealed class Inventory : IItemContainer
    {
        private readonly Dictionary<string, int> _items = new Dictionary<string, int>();

        public int Capacity { get; }

        public Inventory(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            Capacity = capacity;
        }

        public int Count
        {
            get
            {
                int total = 0;
                foreach (KeyValuePair<string, int> pair in _items)
                    total += pair.Value;
                return total;
            }
        }

        public int ItemTypes
        {
            get { return _items.Count; }
        }

        public IReadOnlyCollection<string> ItemIds
        {
            get { return _items.Keys; }
        }

        public int GetCount(string itemId)
        {
            return _items.TryGetValue(itemId, out int count) ? count : 0;
        }

        public bool TryPeek(out string itemId, out int count)
        {
            foreach (KeyValuePair<string, int> pair in _items)
            {
                if (pair.Value > 0)
                {
                    itemId = pair.Key;
                    count = pair.Value;
                    return true;
                }
            }
            itemId = string.Empty;
            count = 0;
            return false;
        }

        public bool CanAccept(string itemId, int count)
        {
            return count > 0 && !string.IsNullOrEmpty(itemId) && Count + count <= Capacity;
        }

        public int Insert(string itemId, int count)
        {
            if (!CanAccept(itemId, count))
                return 0;
            int added = Math.Min(count, Capacity - Count);
            _items[itemId] = GetCount(itemId) + added;
            return added;
        }

        public int Extract(string itemId, int count)
        {
            if (count <= 0)
                return 0;
            int available = GetCount(itemId);
            int taken = Math.Min(count, available);
            if (taken <= 0)
                return 0;
            int remaining = available - taken;
            if (remaining == 0)
                _items.Remove(itemId);
            else
                _items[itemId] = remaining;
            return taken;
        }
    }
}
