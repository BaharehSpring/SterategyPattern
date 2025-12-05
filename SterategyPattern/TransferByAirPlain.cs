namespace SterategyPattern
{
    public class TransferByAirPlain : ITransferSterategy
    {
        public bool Transfer()
        {
            Console.WriteLine("Transfer By AirPlain!");
            return true;
        }
    }
}
