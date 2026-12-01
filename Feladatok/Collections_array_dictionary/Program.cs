namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1.1
            int[] dailyVisitors = new int[] { 120, 180, 150, 240, 300 };

            Dinosaur Rex = new Dinosaur("Rex", 12, 8000, true);
            Dinosaur Blue = new Dinosaur("Blue", 5, 150, true);
            Dinosaur Leafy = new Dinosaur("Leafy", 20, 6000, false);
            Dinosaur Spike = new Dinosaur("Spike", 15, 4000, false);
            Dinosaur Tiny = new Dinosaur("Tiny", 1, 3, true);
            Dinosaur Thunder = new Dinosaur("Thunder", 20, 25000, false);

            Dinosaur[] dinosaurs = new Dinosaur[] { Rex, Blue, Leafy, Spike, Tiny, Thunder };

            //1.2
            Console.WriteLine("--- 1.2 ---");
            int sum = 0;
            for (int i = 0; i < dailyVisitors.Length; i++)
            {
                sum += dailyVisitors[i];
            }
            double avgVis = sum / dailyVisitors.Length;
            Console.WriteLine("Átlag: " + avgVis);

            for (int i = 0; i < dailyVisitors.Length; i++)
            {
                if (dailyVisitors[i] > avgVis)
                {
                    Console.WriteLine(dailyVisitors[i]);
                }
            }

            //1.3
            Console.WriteLine();
            Console.WriteLine("--- 1.3 ---");

            double sumCarnivore = 0;
            double sumHerbivore = 0;

            int countCarnivore = 0;
            int countHerbivore = 0;

            foreach (var dino in dinosaurs)
            {
                if (dino.IsCarnivore)
                {
                    sumCarnivore += dino.Weight;
                    countCarnivore++;
                }
                else
                {
                    sumHerbivore += dino.Weight;
                    countHerbivore++;
                }
            }

            double avgCarnivore = sumCarnivore / countCarnivore;
            double avgHerbivore = sumHerbivore / countHerbivore;

            Console.WriteLine("Átlag húsevő: " + Math.Round(avgCarnivore, 2));
            Console.WriteLine("Átlag növényevő: " + Math.Round(avgHerbivore, 2));

            //1.4
            Console.WriteLine();
            Console.WriteLine("--- 1.4 ---");

            Dinosaur youngestHerbivore = null;

            foreach (var dino in dinosaurs)
            {
                if (!dino.IsCarnivore)
                {
                    if (youngestHerbivore == null || dino.Age < youngestHerbivore.Age)
                    {
                        youngestHerbivore = dino;
                    }
                }
            }

            if (youngestHerbivore != null)
            {
                Console.WriteLine("Legfiatalabb növényevő dínó: " + youngestHerbivore.Name + ", Kor: " + youngestHerbivore.Age);
            }
            else
            {
                Console.WriteLine("Nincs ilyen növényebő.");
            }

            //1.5
            Console.WriteLine();
            Console.WriteLine("--- 1.5 ---");

            double[] dinoWeightsInTons = new double[dinosaurs.Length];
            for (int i = 0; i < dinosaurs.Length; i++)
            {
                dinoWeightsInTons[i] = dinosaurs[i].Weight / 1000;
            }

            for (int i = 0; i < dinosaurs.Length; i++)
            {
                Console.WriteLine($"{dinosaurs[i].Name}: {dinoWeightsInTons[i]} tons");
            }

            //1.6
            Console.WriteLine();
            Console.WriteLine("--- 1.6 ---");

            Dinosaur[] filteredDinosaurs = new Dinosaur[dinosaurs.Length];
            int filteredCount = 0;

            foreach (var dino in dinosaurs)
            {
                if (dino.Age >= 10 && dino.Weight > 5000)
                {
                    filteredDinosaurs[filteredCount] = dino;
                    filteredCount++;
                }
            }

            for (int i = filteredCount - 1; i >= 0; i--)
            {
                Console.WriteLine($"Név: {filteredDinosaurs[i].Name}, kor: {filteredDinosaurs[i].Age}, súly: {filteredDinosaurs[i].Weight}");
            }

            //2.1
            Dinosaur Rocky = new Dinosaur("Rocky", 18, 5000, false);
            Dinosaur Claw = new Dinosaur("Claw", 10, 2000, true);
            Dinosaur Pip = new Dinosaur("Pip", 1, 2, true);

            List<Dinosaur> dinosaurList = new List<Dinosaur>() { Rocky, Claw, Pip };

            Dinosaur Flash = new Dinosaur("Flash", 4, 200, false);
            Dinosaur Amber = new Dinosaur("Amber", 7, 900, false);

            dinosaurList.Add(Flash);
            dinosaurList.Add(Amber);

            //2.2
            Console.WriteLine();
            Console.WriteLine("--- 2.2 ---");

            List<Dinosaur> dinosToRemove = new List<Dinosaur>();

            foreach (var dino in dinosaurList)
            {
                if (dino.Age < 5)
                {
                    dinosToRemove.Add(dino);
                }
            }

            foreach (var dino in dinosToRemove)
            {
                dinosaurList.Remove(dino);
            }

            foreach (var dino in dinosaurList)
            {
                Console.WriteLine($"Név: {dino.Name}, kor: {dino.Age}, súly: {dino.Weight}");
            }

            //2.3  
            Console.WriteLine();
            Console.WriteLine("--- 2.3 ---");

            List<Dinosaur> carnivores = new List<Dinosaur>();
            double totalCarnivoreWeight = 0;

            foreach (var dino in dinosaurList)
            {
                if (dino.IsCarnivore)
                {
                    carnivores.Add(dino);
                    totalCarnivoreWeight += dino.Weight;
                }
            }

            foreach (var carnivore in carnivores)
            {
                Console.WriteLine($"Név: {carnivore.Name}, Kor: {carnivore.Age}, Súly: {carnivore.Weight}");
            }

            Console.WriteLine($"Húsevők össztömege: {totalCarnivoreWeight} kg");

            //3.1

            Dictionary<int, int> visitorCounts = new Dictionary<int, int>()
            {
                [101] = 350,
                [102] = 420,
                [103] = 280,
                [104] = 510,
                [105] = 650,
            };

            Dictionary<int, double> ticketPrices = new Dictionary<int, double>()
            {
                [1] = 25.0,
                [2] = 15.0,
                [3] = 18.5,
                [4] = 65.0,
            };

            //3.2
            Console.WriteLine();
            Console.WriteLine("--- 3.2 ---");

            int visitorSum = 0;
            foreach (KeyValuePair<int, int> latogatovp in visitorCounts)
            {
                int kulcs = latogatovp.Key;
                int ertek = latogatovp.Value;

                visitorSum += ertek;
            }
            Console.WriteLine("Sum: " + visitorSum);
            int avgVisitors = visitorSum / visitorCounts.Count;
            Console.WriteLine("Atlag: " + avgVisitors);

            foreach (KeyValuePair<int, int> latogatovp in visitorCounts)
            {
                int ertek = latogatovp.Value;

                if (ertek > avgVisitors)
                {
                    Console.WriteLine("Több mint atlag: " + ertek);
                }
            }

            //3.3
            Console.WriteLine();
            Console.WriteLine("--- 3.3 ---");

            Dictionary<int, int> min500 = new Dictionary<int, int>();

            foreach (KeyValuePair<int, int> entry in visitorCounts)
            {
                if (entry.Value >= 500)
                {
                    min500.Add(entry.Key, entry.Value);
                }
            }

            foreach (KeyValuePair<int, int> entry in min500)
            {
                Console.WriteLine($"Hely ID: {entry.Key}, Látogatók: {entry.Value}");
            }

            //3.4  
            Console.WriteLine();
            Console.WriteLine("--- 3.4 ---");

            if (visitorCounts.ContainsKey(101))
            {
                Console.WriteLine($"Hely ID: 101, Látogatók: {visitorCounts[101]}");
            }
            else
            {
                Console.WriteLine($"Hely ID: 101 nem található.");
            }

            if (visitorCounts.ContainsKey(200))
            {
                Console.WriteLine($"Hely ID: 200, Látogatók: {visitorCounts[200]}");
            }
            else
            {
                Console.WriteLine($"Hely ID: 200 nem található.");
            }

            //3.5  
            Console.WriteLine();
            Console.WriteLine("--- 3.5 ---");

            double ticketPrice = ticketPrices[1];
            double totalRevenue = 0;

            foreach (var entry in visitorCounts)
            {
                double revenue = entry.Value * ticketPrice;
                totalRevenue += revenue;
                Console.WriteLine($"Hely ID: {entry.Key}, Bevétel: {revenue}");
            }

            Console.WriteLine($"Teljes bevétel: {totalRevenue}");

            //3.6  
            Console.WriteLine();
            Console.WriteLine("--- 3.6 ---");

            double minPrice = double.MaxValue;
            double maxPrice = double.MinValue;

            foreach (var price in ticketPrices.Values)
            {
                if (price < minPrice)
                {
                    minPrice = price;
                }
                if (price > maxPrice)
                {
                    maxPrice = price;
                }
            }

            double priceDifference = maxPrice - minPrice;

            Console.WriteLine($"Legolcsóbb jegy: {minPrice}");
            Console.WriteLine($"Legdrágább jegy: {maxPrice}");
            Console.WriteLine($"Árkülönbség: {priceDifference}");

            //4.1  
            Console.WriteLine();
            Console.WriteLine("--- 4.1 ---");

            Dictionary<int, Exhibit> exhibits = new Dictionary<int, Exhibit>();

            exhibits.Add(101, new Exhibit 
             {
                Name = "Predator Valley",
                Capacity = 100,
                Dinosaurs = new List<Dinosaur>()
            });

        }
    }
}
