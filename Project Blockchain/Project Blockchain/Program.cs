using Project_Blockchain;

Block block1 = new Block();
Block block2 = new Block();
Block block3 = new Block();
Block block4 = new Block("25", "prasilda", "44");
Block block5 = new Block("532", "Austerlitz", "42");

block1.SetPodaci("sunday 22:25 Bills Chiefs MY superbowl");
block1.SetId("0");
block1.SetId_prethodnog("3");
block2.SetPodaci("Nisam ti ja yankee serife");
block2.SetId("52");
block2.SetId_prethodnog("5");
block3.SetPodaci("Zar ti nisam rekao da imam drvenu glavu");
block3.SetId("2");
block3.SetId_prethodnog("666");

Client c1 = new Client();
Client c2 = new Client("12", "7 time superbowl champion", DateTime.Now);

Console.WriteLine(c1.ToString());
Console.WriteLine(c2.ToString());


BlockChain chain = new BlockChain();
chain.AddBlock(block1);
chain.AddBlock(block2);
chain.AddBlock(block3);
chain.AddBlock(block4);
chain.AddBlock(block5);
chain.AddClient(c2);

Console.WriteLine(chain.ToString()); 

Console.WriteLine("pojedinacni blokovi _______________________");
//Console.WriteLine(Block.ToString(block1));
Console.WriteLine(block1.ToString());
Console.WriteLine(block2.ToString());
Console.WriteLine(block3.ToString());

string num = "1";
Hashing_Function hs = new Hashing_Function();

Console.WriteLine(Hashing_Function.ComputeSha256Hash(num));





