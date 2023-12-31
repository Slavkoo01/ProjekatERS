using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses;
using ClientNS.InstanceHandler;


namespace ClientNS
{
    public class ClientMain
    {
        static async Task Main(string[] args)
        {           
            try
            {
                int port = InstanceHandlerClient.ReadPort();
                Console.WriteLine($"Port: {port}");
               



                Console.WriteLine("\t\t\t\t\t\t\t<<<<CLIENT>>>>");
                var client = new Client();
            client.Initialize(IPAddress.Loopback, 25000);
            client.StartMessageLoop();
                Console.WriteLine(Client.brOtvorenihKiljenata);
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