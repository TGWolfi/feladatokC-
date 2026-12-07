namespace MovieTheatre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Movie action1 = new Movie("Action 1", 110, 2026);
            Movie action2 = new Movie("Action 2", 139, 2026);
            Movie comedy1 = new Movie("Comedy 1", 123, 2025);
            Movie comedy2 = new Movie("Comedy 2", 98, 1994);
            Movie historical1 = new Movie("Historical 1", 76, 2000);

            Cinema puskas = new Cinema("Puskas", 4);

            bool success;

            success = puskas.AddMovie(action1);
            Console.WriteLine($"{action1.Title}: {success}");

            success = puskas.AddMovie(action2);
            Console.WriteLine($"{action2.Title}: {success}");

            success = puskas.AddMovie(comedy1);
            Console.WriteLine($"{comedy1.Title}: {success}");

            success = puskas.AddMovie(comedy2);
            Console.WriteLine($"{comedy2.Title}: {success}");

            success = puskas.AddMovie(historical1);
            Console.WriteLine($"{historical1.Title}: {success}");

            success = puskas.AddMovie(action1);
            Console.WriteLine($"{action1.Title}: {success}");

            // 2.
            Console.WriteLine("\n2. feladat");

            Console.WriteLine($"2-es index: {puskas.Movies[2].Title}");

            Movie oldMovie = puskas.Movies[2];

            Movie newMovie = new Movie("Fantasy 1", 150, 2024);

            puskas.Movies.Insert(2, newMovie);

            Console.WriteLine($"Új 2-es index: {puskas.Movies[2].Title}");

            Console.WriteLine($"Korábbi film indexe: {puskas.Movies.IndexOf(oldMovie)}");

            puskas.Movies[puskas.Movies.Count - 1].Length = 100;

            // 3. 
            Console.WriteLine("\n3. feladat");

            Movie shortest = puskas.Movies
                .OrderBy(m => m.Length)
                .First();

            Console.WriteLine($"Legrövidebb film: {shortest.Title}");

            double average2026 = puskas.Movies
                .Where(m => m.PubYear == 2026)
                .Average(m => m.Length);

            Console.WriteLine($"2026-os átlag: {average2026} perc");

            Console.WriteLine($"2026-os átlag metódussal: {puskas.AverageInYear(2026)} perc");

            // 4. 
            Console.WriteLine("\n4. feladat");

            puskas.InitEmptyCinema();

            puskas.Screenings[1].Add(action1);
            puskas.Screenings[1].Add(action2);

            puskas.Screenings[2].Add(comedy1);
            puskas.Screenings[2].Add(comedy2);

            puskas.Screenings[3].Add(historical1);

            // 5.
            Console.WriteLine("\n5. feladat");

            Console.WriteLine($"Dictionary elemeinek száma: {puskas.Screenings.Count}");

            Console.WriteLine("Kulcsok:");

            foreach (int key in puskas.Screenings.Keys)
            {
                Console.WriteLine(key);
            }

            Console.WriteLine("Értékek:");

            foreach (List<Movie> movies in puskas.Screenings.Values)
            {
                foreach (Movie movie in movies)
                {
                    Console.WriteLine(movie.Title);
                }
            }

            Console.WriteLine($"Létezik 2-es terem: {puskas.Screenings.ContainsKey(2)}");

            if (puskas.Screenings.ContainsKey(2))
            {
                foreach (Movie movie in puskas.Screenings[2])
                {
                    Console.WriteLine(movie.Title);
                }
            }

            Console.WriteLine("2-es terem filmjei metódussal:");

            puskas.PrintMoviesInRoom(2);

            // 6.
            Console.WriteLine("\n6. feladat");

            // 6-os terem
            Console.WriteLine();
            Console.WriteLine($"Létezik 6-os terem: {puskas.Screenings.ContainsKey(6)}");

            // leghosszabb/termek
            Console.WriteLine();
            foreach (var room in puskas.Screenings)
            {
                if (room.Value.Count > 0)
                {
                    Movie longest = room.Value
                        .OrderByDescending(m => m.Length)
                        .First();

                    Console.WriteLine($"{room.Key}. terem: {longest.Title}");
                }
                else
                {
                    Console.WriteLine($"{room.Key}. terem: Nincs film");
                }
            }

            // összes legnagyobb

            Console.WriteLine();
            int longestRoom = puskas.Screenings
                .OrderByDescending(r => r.Value.Sum(m => m.Length))
                .First().Key;

            Console.WriteLine($"Legnagyobb összesített filmhossz: {longestRoom}. terem");

            // 90 perc

            Console.WriteLine();
            Console.WriteLine("90 perc alatti átlaggal rendelkező termek:");

            bool foundRoom = false;

            foreach (var room in puskas.Screenings)
            {
                if (room.Value.Count > 0 && room.Value.Average(m => m.Length) < 90)
                {
                    Console.WriteLine(room.Key);
                    foundRoom = true;
                }
            }

            if (!foundRoom)
            {
                Console.WriteLine("Nincs ilyen terem");
            }

            // 3-as teremhez adás

            puskas.Screenings[3].Add(action1);

            // vetített

            Console.WriteLine();
            Console.WriteLine("Vetített filmek:");

            var screenedMovies = puskas.Screenings.Values
                .SelectMany(m => m)
                .Distinct();

            foreach (Movie movie in screenedMovies)
            {
                Console.WriteLine(movie.Title);
            }

            //több terem

            Console.WriteLine();
            Console.WriteLine("Több teremben vetített filmek:");

            var multipleRooms = puskas.Screenings.Values
                .SelectMany(m => m)
                .GroupBy(m => m)
                .Where(g => g.Count() > 1)
                .ToList();


            if(multipleRooms.Count > 0)
            {
                foreach (var xy in multipleRooms)
                {
                    Console.WriteLine(xy.Key.Title);
                }
            }
            else
            {
                Console.WriteLine("Nincs ilyen film");
            }
        }
    }
}
