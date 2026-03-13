using Dapper;
using ManyToMany.Data;
using ManyToMany.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManyToMany.Repositories
{
    public class CarRepository
    {
        private readonly DbConnectionFactory _factory;

        public CarRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }

        public List<Car> GetCars()
        {
            using var db = _factory.Create();

            string sql = @"SELECT c.Id, c.Title,
                                  f.Id, f.Name
                           FROM Cars c
                           LEFT JOIN CarFeatures cf ON c.Id = cf.CarId
                           LEFT JOIN Features f ON f.Id = cf.FeatureId";

            var carDict = new Dictionary<int, Car>();

            var cars = db.Query<Car, Feature, Car>(
                sql,
                (car, feature) =>
                {
                    if (!carDict.TryGetValue(car.Id, out var carEntry))
                    {
                        carEntry = car;
                        carEntry.Features = new List<Feature>();
                        carDict.Add(car.Id, carEntry);
                    }

                    if (feature != null)
                        carEntry.Features.Add(feature);

                    return carEntry;
                },
                splitOn: "Id"
            ).Distinct().ToList();

            return cars;
        }
    }
}