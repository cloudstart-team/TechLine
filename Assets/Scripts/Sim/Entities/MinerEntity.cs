namespace TechLine.Sim
{
    public sealed class MinerEntity : Entity, IHasItemContainers
    {
        private int _progress;

        public string ItemId { get; }

        public int IntervalTicks { get; }

        public int ProducedCount { get; private set; }

        public ItemSlot Output { get; }

        public IItemContainer InputContainer
        {
            get { return null; }
        }

        public IItemContainer OutputContainer
        {
            get { return Output; }
        }

        public MinerEntity(string itemId, int intervalTicks = 2, int outputCapacity = 8)
        {
            ItemId = itemId;
            IntervalTicks = intervalTicks;
            Output = new ItemSlot(outputCapacity);
        }

        public override void Tick(SimulationWorld world)
        {
            if (_progress < IntervalTicks)
                _progress++;

            if (_progress >= IntervalTicks && Output.CanAccept(ItemId, 1))
            {
                Output.Insert(ItemId, 1);
                ProducedCount++;
                _progress = 0;
            }

            if (Output.Count == 0)
                return;

            Entity target = world.GetAt(Position.Offset(Facing));
            if (target is IHasItemContainers containers && containers.InputContainer != null)
                world.QueueTransfer(Output, containers.InputContainer, Output.ItemId, Output.Count);
        }
    }
}
