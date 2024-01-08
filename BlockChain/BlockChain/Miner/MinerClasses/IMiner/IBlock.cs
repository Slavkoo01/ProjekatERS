namespace MinerNS.MinerClasses.IMiner
{
    public interface IBlock
    {
        string currentHashID { get; set; }

        string ToString();
    }
}