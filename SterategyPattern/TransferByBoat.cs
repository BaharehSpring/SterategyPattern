namespace SterategyPattern
{
    public class TransferByBoat : ITransferSterategy
    {
        public bool Transfer()
        {
            Console.WriteLine("Transfer By Boat!");
            return true;
        }
    }
}
