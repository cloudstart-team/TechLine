using System;

namespace TechLine.Sim
{
    [Serializable]
    public sealed class ItemSlot : IItemContainer
    {
        private string _itemId = string.Empty;
        private int _count;

        public int Capacity { get; }

        public ItemSlot(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            Capacity = capacity;
        }

        public string ItemId
        {
            get { return _itemId; }
        }

        public int Count
        {
            get { return _count; }
        }

        public bool TryPeek(out string itemId, out int count)
        {
            itemId = _itemId;
            count = _count;
            return count > 0;
        }

        public bool CanAccept(string itemId, int count)
        {
            if (count <= 0 || string.IsNullOrEmpty(itemId))
                return false;
            if (_count == 0)
                return count <= Capacity;
            return _itemId == itemId && _count + count <= Capacity;
        }

        public int Insert(string itemId, int count)
        {
            if (!CanAccept(itemId, count))
                return 0;
            if (_count == 0)
                _itemId = itemId;
            int added = Math.Min(count, Capacity - _count);
            _count += added;
            return added;
        }

        public int Extract(string itemId, int count)
        {
            if (count <= 0 || _count == 0 || _itemId != itemId)
                return 0;
            int taken = Math.Min(count, _count);
            _count -= taken;
            if (_count == 0)
                _itemId = string.Empty;
            return taken;
        }
    }
}
