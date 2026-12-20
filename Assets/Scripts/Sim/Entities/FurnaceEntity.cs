namespace TechLine.Sim
{
    public sealed class FurnaceEntity : Entity, IHasItemContainers
    {
        public const string InputItemId = "iron_ore";
        public const string OutputItemId = "iron_plate";
        public const int OrePerPlate = 2;

        private int _progress;
        private bool _smelting;

        public ItemSlot Input { get; }

        public ItemSlot Output { get; }

        public int SmeltTicks { get; }

        public IItemContainer InputContainer
        {
            get { return Input; }
        }

        public IItemContainer OutputContainer
        {
            get { return Output; }
        }

        public FurnaceEntity(int smeltTicks = 4)
        {
            SmeltTicks = smeltTicks;
            Input = new ItemSlot(8);
            Output = new ItemSlot(8);
        }

        public override void Tick(SimulationWorld world)
        {
            if (_smelting)
            {
                _progress++;
                if (_progress < SmeltTicks)
                    return;

                if (Output.CanAccept(OutputItemId, 1))
                {
                    Output.Insert(OutputItemId, 1);
                    _smelting = false;
                    _progress = 0;
                }
                return;
            }

            if (Input.Count >= OrePerPlate)
            {
                Input.Extract(InputItemId, OrePerPlate);
                _smelting = true;
                _progress = 0;
            }
        }
    }
}
