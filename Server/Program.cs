using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Server.Models;
using System.Linq;

namespace Server
{
    class Program
    {
        static void Main(string[] args)
        {
            var listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("Server started, waiting for connections...");

            while (true)
            {
                var client = listener.AcceptTcpClient();
                Console.WriteLine("Client connected");

                var stream = client.GetStream();
                using var reader = new StreamReader(stream, Encoding.UTF8);
                using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                string requestJson = reader.ReadLine();
                var command = JsonSerializer.Deserialize<CarCommand>(requestJson);

                string response = HandleCommand(command);
                writer.WriteLine(response);

                client.Close();
            }
        }

        static string HandleCommand(CarCommand command)
        {
            using var context = new CarContext();

            switch (command.Method)
            {
                case HttpMethods.GET:
                    if (command.Car?.Id > 0)
                    {
                        var car = context.Cars.Find(command.Car.Id);
                        return car != null ? JsonSerializer.Serialize(car) : "Car not found.";
                    }
                    else
                    {
                        var cars = context.Cars.ToList();
                        return JsonSerializer.Serialize(cars);
                    }

                case HttpMethods.POST:
                    context.Cars.Add(command.Car);
                    context.SaveChanges();
                    return "Car added.";

                case HttpMethods.PUT:
                    var existing = context.Cars.Find(command.Car.Id);
                    if (existing != null)
                    {
                        existing.Make = command.Car.Make;
                        existing.Model = command.Car.Model;
                        existing.Year = command.Car.Year;
                        existing.VIN = command.Car.VIN;
                        existing.Color = command.Car.Color;
                        context.SaveChanges();
                        return "Car updated.";
                    }
                    return "Car not found.";

                case HttpMethods.DELETE:
                    var carToDelete = context.Cars.Find(command.Car.Id);
                    if (carToDelete != null)
                    {
                        context.Cars.Remove(carToDelete);
                        context.SaveChanges();
                        return "Car deleted.";
                    }
                    return "Car not found.";

                default:
                    return "Invalid method.";
            }
        }
    }
}
