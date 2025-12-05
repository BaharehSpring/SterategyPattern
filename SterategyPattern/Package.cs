namespace SterategyPattern
{
    public class Package
    {
        public string Name { get; set; }
        public int Weight { get; set; }
        public string Description { get; set; }
        public ITransferSterategy transferSterategy;
        public bool Transfer()
        {
            return transferSterategy.Transfer();
        }
    }
}
