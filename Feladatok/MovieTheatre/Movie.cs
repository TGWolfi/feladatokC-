using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheatre
{
    internal class Movie
    {
        public string Title { get; set; }
        public int Length { get; set; }
        public int PubYear { get; set; }

        public Movie(string title, int length, int pubYear) 
        { 
            Title = title;
            Length = length;
            PubYear = pubYear;
        }
    }
}
