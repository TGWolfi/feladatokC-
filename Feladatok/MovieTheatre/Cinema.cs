using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheatre
{
    internal class Cinema
    {
        private string Name { get; set; }

        private int nrOfRooms;
        public int NrOfRooms 
        {
            get
            {
                return nrOfRooms;
            }
            set
            {
                if (value >= 0)
                {
                    nrOfRooms = value;
                }
            }
        }

        public List<Movie> Movies {  get; set; }

        public Dictionary<int, List<Movie>> Screenings { get; set; }

        public Cinema(string name, int nrOfRooms, List<Movie> movie) 
        {
            Name = Name;
            NrOfRooms = nrOfRooms;
            Movies = movie;
            Screenings = new Dictionary<int, List<Movie>>();
        }

        public Cinema(string name, int nrOfRooms) 
        {
            Name = name;
            NrOfRooms = nrOfRooms;
            Movies = new List<Movie>();
            Screenings = new Dictionary<int, List<Movie>>();
        }

        public bool AddMovie(Movie newMovie)
        {
            if(newMovie == null || Movies.Contains(newMovie))
            {
                return false;
            }

            Movies.Add(newMovie);
            return true;
        }

        public int AverageInYear(int year)
        {
            List<Movie> movies = Movies
            .Where(m => m.PubYear == year)
            .ToList();

            if (movies.Count == 0)
                return 0;

            return (int)movies.Average(m => m.Length);
        }

        public void InitEmptyCinema()
        {
            for (int i = 1; i <= NrOfRooms; i++)
            {
                if(!Screenings.ContainsKey(i))
                {
                    Screenings[i] = new List<Movie>();
                }
            }
        }

        public void PrintMoviesInRoom(int room)
        {
            if (Screenings.ContainsKey(room))
            {
                foreach (Movie movie in Screenings[room])
                {
                    Console.WriteLine(movie.Title);
                }
            }
            else
            {
                Console.WriteLine("Nincs ilyen terem");
            }
        }
    }
}
