using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_array_dictionary
{
    public class Exhibit
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public List<Dinosaur> Dinosaurs { get; set; }

        public Exhibit(string name, int capacity)
        {
            Name = name;
            Capacity = capacity;
            Dinosaurs = new List<Dinosaur>();
        }
    }
}
