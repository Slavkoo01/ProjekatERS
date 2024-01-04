namespace SmartContractNS.SmartContractClasses.Interfaces
{
    public interface ISmartContract
    {
        void Initialize();
        Task StartAsync();
    }
}