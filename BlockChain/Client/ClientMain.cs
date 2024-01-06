using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ClientNS.ClientClasses;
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
                // int port = InstanceHandler.InstanceHandlerClient.ReadPort();
                int port = InstanceHandler.InstanceHandlerClient.ReadClientPort();      //usolidjeno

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
                    await Task.Delay(10);       //cisto mali delay da ovo sto je na liniji ispod bilo na dnu terminala 
                    Console.WriteLine("Unesite komande -> transakcija ili stanje");
                    string userInput = Console.ReadLine();
                    //cc.Command(userInput);
                    cc.CommandOfTheClient(userInput);       //usolidjeno
                    
                } while (true);


            }
            catch(Exception ex) { }


        }
    }
}