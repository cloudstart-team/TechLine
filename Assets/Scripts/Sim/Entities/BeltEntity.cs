namespace TechLine.Sim
{
    public sealed class BeltEntity : Entity, IHasItemContainers
    {
        public ItemSlot Buffer { get; }

        public IItemContainer InputContainer
        {
            get { return Buffer; }
        }

        public IItemContainer OutputContainer
        {
            get { return Buffer; }
        }

        public BeltEntity(int capacity = 1)
        {
            Buffer = new ItemSlot(capacity);
        }

        public override void Tick(SimulationWorld world)
        {
            if (Buffer.Count == 0)
                return;

            Entity target = world.GetAt(Position.Offset(Facing));
            if (target is IHasItemContainers containers && containers.InputContainer != null)
                world.QueueTransfer(Buffer, containers.InputContainer, Buffer.ItemId, Buffer.Count);
        }
    }
}
