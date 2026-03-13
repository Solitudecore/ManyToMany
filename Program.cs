using ManyToMany.Data;
using ManyToMany.Repositories;
using ManyToMany.Entities;
using System;
using System.Linq;

namespace ManyToMany
{
    public class Program
    {
        static void Main(string[] args)
        {
            var factory = new DbConnectionFactory();
            var repo = new CarRepository(factory);

            var cars = repo.GetCars();

            Console.WriteLine("===== Cars and Features =====\n");

            foreach (var car in cars)
            { 
                Console.WriteLine($"Car: {car.Title}");
                 
                if (car.Features != null && car.Features.Any())
                {
                    Console.WriteLine("Features:");
                    foreach (var feature in car.Features)
                    {
                        Console.WriteLine($" - {feature.Name}");
                    }
                }
                else
                {
                    Console.WriteLine("Features: None");
                }

                Console.WriteLine();  
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}