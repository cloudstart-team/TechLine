namespace TechLine.Sim
{
    public sealed class StorageEntity : Entity, IHasItemContainers
    {
        public Inventory Items { get; }

        public IItemContainer InputContainer
        {
            get { return Items; }
        }

        public IItemContainer OutputContainer
        {
            get { return Items; }
        }

        public StorageEntity(int capacity = 200)
        {
            Items = new Inventory(capacity);
        }

        public override void Tick(SimulationWorld world)
        {
        }
    }
}
