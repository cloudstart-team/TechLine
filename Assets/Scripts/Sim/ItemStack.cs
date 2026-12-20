using System;

namespace TechLine.Sim
{
    [Serializable]
    public readonly struct ItemStack
    {
        public readonly string ItemId;
        public readonly int Count;

        public ItemStack(string itemId, int count)
        {
            ItemId = itemId;
            Count = count;
        }

        public bool IsEmpty
        {
            get { return string.IsNullOrEmpty(ItemId) || Count <= 0; }
        }
    }
}
