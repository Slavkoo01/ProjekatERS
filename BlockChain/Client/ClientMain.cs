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
            await Task.Delay(1000);
            try
            {
                int port = InstanceHandlerClient.ReadPort();
                Console.WriteLine($"Port: {port}");




                Console.WriteLine("\t\t\t\t\t\t\t<<<<CLIENT>>>>");

                Console.WriteLine("Izaberite kolicunu novca s kojom bi da pocnete");
                int novac = Int32.Parse(Console.ReadLine());

                Console.WriteLine("Unesite ime klijenta:");
                string ID = Console.ReadLine();

                var client = new Client(novac,ID, port);
                ClientComands cc = new ClientComands(client);

                

                client.InitializeClient();

                client.StartMessageLoop();

                client.InitialMessage(ID, novac, port);
                do
                {
                    Console.WriteLine("Unesite komande -> transakcija ili stanje");
                    string userInput = Console.ReadLine();
                    cc.Command(userInput);
                } while (true);


            }
            catch(Exception ex) { }


        }
    }
}