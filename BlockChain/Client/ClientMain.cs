using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses;
using ClientNS.ClientClasses.Utilities;
using ClientNS.InstanceHandler;
using ClientNS.InstanceHandlerClient;


namespace ClientNS
{
    public class ClientMain
    {
        static async Task Main(string[] args)
        {
            await Task.Delay(2000);
            try
            {
               
                int port = InstanceHandler.InstanceHandlerClient.ReadClientPort();      //usolidjeno


                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\t\t\t\t\t\t\t<<<<CLIENT>>>>");
                Console.ResetColor();

                int novac = MainRequests.EnterStartingSumOfMoney();
                string ID = MainRequests.EnterClientID();

                var client = new Client(novac,ID, port);
                
                ClientComands cc = new ClientComands(client);
                
                client.InitializeClient();

                client.StartMessageLoop();

                client.InitialMessage(ID, novac, port);
                ConsoleMessagesHandler.ClearCommandClient();
                do
                {
                    await Task.Delay(10);
                    ConsoleMessagesHandler.ListOfCommandsAvaliable();
                    string userInput = Console.ReadLine()!;
                    if(userInput != null)
                    {
                    cc.CommandOfTheClient(userInput);       //usolidjeno

                    }
                    
                } while (true);


            }
            catch(Exception) { }


        }
    }
}