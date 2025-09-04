using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BRest.Model;
using Newtonsoft.Json;

namespace BRest.Database
{
    internal class AccessJson
    {
        private const string FilePath = @"C:\Users\josua\source\repos\BRest\BRest\Database\data.json";
        public static List<Person> GetPeople(string filePath = FilePath)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            List<Person> people = new List<Person>();
            try
            {
                string jsonData = System.IO.File.ReadAllText(filePath);
                people = JsonConvert.DeserializeObject<List<Person>>(jsonData);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error reading JSON file: {ex.Message}");
            }
            stopwatch.Stop();
            Debug.WriteLine($"Data retrieved in {stopwatch.ElapsedMilliseconds} ms");
            return people;
        }
        public static void WriteListInFile(List<Person> people)
        {
            string jsonData = JsonConvert.SerializeObject(people, Formatting.Indented);
            try
            {
                System.IO.File.WriteAllText(FilePath, jsonData);
                Debug.WriteLine("Data successfully written to JSON file.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to JSON file: {ex.Message}");
            }
            Debug.WriteLine("Hey");
        }
    }
}
