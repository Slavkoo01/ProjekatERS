namespace MinerNS.MinerClasses.IMiner
{
    internal interface IBlock
    {
        string currentHashID { get; set; }

        string ToString();
    }
}