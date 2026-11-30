using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_array_dictionary
{
    public class Dinosaur
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public bool IsCarnivore { get; set; }

        public Dinosaur(string name, int age, double weight, bool isCarnivore)
        {
            Name = name;
            Age = age;
            Weight = weight;
            IsCarnivore = isCarnivore;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"{Name}, {Age} years, {Weight} kg, {IsCarnivore}");
        }
    }
}
