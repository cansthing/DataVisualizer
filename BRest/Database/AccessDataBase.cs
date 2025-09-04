using BRest.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BRest.Database
{
    internal class AccessDataBase
    {
        private const string ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\josua\BLoginSecure.mdf;Integrated Security=True;Connect Timeout=30";

        private const string TableName = "sampleData";

        public static List<Person> GetPeople()
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            List<Person> people = new List<Person>();
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                var command = new System.Data.SqlClient.SqlCommand($"SELECT * FROM {TableName}", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Person person = new Person
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Phone = reader.GetString(2),
                            Email = reader.GetString(3),
                            Country = reader.GetString(4)
                        };
                        people.Add(person);
                    }
                }
            }
            stopwatch.Stop();
            Debug.WriteLine($"Data retrieved in {stopwatch.ElapsedMilliseconds} ms");
            return people;
        }
    }
}
