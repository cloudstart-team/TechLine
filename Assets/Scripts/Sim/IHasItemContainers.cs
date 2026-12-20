namespace TechLine.Sim
{
    public interface IHasItemContainers
    {
        IItemContainer InputContainer { get; }
        IItemContainer OutputContainer { get; }
    }
}
