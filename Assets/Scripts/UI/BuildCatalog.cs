using TechLine.Sim;

namespace TechLine.UI
{
    public enum BuildType
    {
        Miner,
        Belt,
        Furnace,
        Inserter,
        Storage
    }

    public static class BuildCatalog
    {
        public static readonly BuildType[] All =
        {
            BuildType.Miner,
            BuildType.Belt,
            BuildType.Furnace,
            BuildType.Inserter,
            BuildType.Storage
        };

        public static Entity Create(BuildType type)
        {
            switch (type)
            {
                case BuildType.Miner: return new MinerEntity("iron_ore", 2);
                case BuildType.Belt: return new BeltEntity(1);
                case BuildType.Furnace: return new FurnaceEntity(4);
                case BuildType.Inserter: return new InserterEntity(2);
                case BuildType.Storage: return new StorageEntity(200);
                default: return null;
            }
        }

        public static string DisplayName(BuildType type)
        {
            switch (type)
            {
                case BuildType.Miner: return "采矿机";
                case BuildType.Belt: return "传送带";
                case BuildType.Furnace: return "熔炉";
                case BuildType.Inserter: return "机械臂";
                case BuildType.Storage: return "仓储";
                default: return string.Empty;
            }
        }

        public static string Hint(BuildType type)
        {
            switch (type)
            {
                case BuildType.Miner: return "产出铁矿，推给前方";
                case BuildType.Belt: return "每 Tick 向前进一格";
                case BuildType.Furnace: return "2 铁矿 → 1 铁板";
                case BuildType.Inserter: return "从后方搬到前方";
                case BuildType.Storage: return "容量 200";
                default: return string.Empty;
            }
        }
    }
}
