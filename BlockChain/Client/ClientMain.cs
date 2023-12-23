using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses;

namespace ClientNS
{
    public class ClientMain
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("\t\t\t\t\t\t\t<<<<CLIENT>>>>");

                var client = new Client();
                client.InitializeClient();          

                client.StartMessageLoop();
                do
                {
                    Console.WriteLine("Unesite poruku");
                    string userInput = Console.ReadLine();
                    await client.Send(Encoding.UTF8.GetBytes(userInput));                
                } while (true);

           
            }catch(Exception ex) { }

        }
    }
}