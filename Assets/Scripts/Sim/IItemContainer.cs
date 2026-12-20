namespace TechLine.Sim
{
    public interface IItemContainer
    {
        int Count { get; }
        int Capacity { get; }

        bool TryPeek(out string itemId, out int count);

        bool CanAccept(string itemId, int count);

        int Insert(string itemId, int count);

        int Extract(string itemId, int count);
    }
}
