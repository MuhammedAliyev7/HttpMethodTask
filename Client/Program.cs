using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Client.Models;

namespace Client
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Connecting to server...");
            var client = new TcpClient("127.0.0.1", 5000);
            var stream = client.GetStream();

            using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
            using var reader = new StreamReader(stream, Encoding.UTF8);

            // GETbyID 
            var request = new CarCommand
            {
                Method = HttpMethods.GET,
                Car = new Car { Id = 1 } 
            };

            // GET all cars
            /*
            var request = new CarCommand
            {
                Method = HttpMethods.GET,
                Car = new Car() 
            };
            */

            // POST a new car
            /*
            var request = new CarCommand
            {
                Method = HttpMethods.POST,
                Car = new Car
                {
                    Make = "BMW",
                    Model = "X5",
                    Year = 2024,
                    VIN = "VIN005",
                    Color = "Silver"
                }
            };
            */

            string json = JsonSerializer.Serialize(request);
            writer.WriteLine(json);

            string response = reader.ReadLine();
            Console.WriteLine("Server response:");
            Console.WriteLine(response);

            client.Close();
        }
    }
}
