using Microsoft.VisualBasic;

namespace homework07._07._2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Phone> phones = new List<Phone>();
            phones.Add(new Phone("iPhone 14", "Apple", 999.99f, new DateTime(2022, 9, 16)));
            phones.Add(new Phone("iPhone 14", "Apple", 999.99f, new DateTime(2022, 9, 16)));
            phones.Add(new Phone("iPhone 12", "Apple", 599.99f, new DateTime(2020, 9, 16)));
            phones.Add(new Phone("Galaxy S22", "Samsung", 799.99f, new DateTime(2023, 2, 25)));
            phones.Add(new Phone("Galaxy S22", "Samsung", 799.99f, new DateTime(2023, 2, 25)));
            phones.Add(new Phone("Galaxy A7", "Samsung", 399.99f, new DateTime(2022, 2, 25)));
            phones.Add(new Phone("Pixel 6", "Google", 599.99f, new DateTime(2021, 10, 28)));
            phones.Add(new Phone("Pixel 6", "Google", 599.99f, new DateTime(2021, 10, 28)));
            phones.Add(new Phone("Pixel 6", "Google", 599.99f, new DateTime(2021, 10, 28)));
            phones.Add(new Phone("OnePlus 9", "OnePlus", 729.99f, new DateTime(2021, 3, 23)));
            phones.Add(new Phone("Nokia 3310", "Nokia", 19.99f, new DateTime(2000, 5, 1)));
            phones.Add(new Phone("Motorola Razr", "Motorola", 1499.99f, new DateTime(2020, 2, 6)));
            phones.Add(new Phone("Motorola Razr", "Motorola", 1499.99f, new DateTime(2020, 2, 6)));
            phones.Add(new Phone("Xperia 1 III", "Sony", 1299.99f, new DateTime(2021, 8, 19)));
            phones.Add(new Phone("LG Wing", "LG", 999.99f, new DateTime(2020, 9, 14)));


            #region Task 3
            var phoneCount = phones.Count;
            Console.WriteLine($"Task 3: Total number of phones: {phoneCount}\n");
                        
            var phoneCountPriceGreaterThan100 = phones.Count(p => p.Price > 100);
            Console.WriteLine($"Task 3: Number of phones with price greater than 100: {phoneCountPriceGreaterThan100} \n");

            var phoneCountPriceGreaterThan400AndLessThan700 = phones.Count(p => p.Price > 400 && p.Price < 700);
            Console.WriteLine($"Task 3: Number of phones with price greater than 400 and less than 700: {phoneCountPriceGreaterThan400AndLessThan700} \n");

            var phoneCountbySamsung = phones.Count(p => p.Manufacturer == "Samsung");
            Console.WriteLine($"Task 3: Number of phones by Samsung: {phoneCountbySamsung} \n");

            var mostleessPricePhone = phones.OrderBy(p => p.Price).FirstOrDefault();
            Console.WriteLine($"Task 3: Most affordable phone: {mostleessPricePhone}\n");

            var mostExpensivePhone = phones.OrderByDescending(p => p.Price).FirstOrDefault();
            Console.WriteLine($"Task 3: Most expensive phone: {mostExpensivePhone}\n");

            var mostOldPhone = phones.OrderBy(p => p.ReleaseDate).FirstOrDefault();
            Console.WriteLine($"Task 3: Oldest phone: {mostOldPhone}\n");

            var mostNewPhone = phones.OrderByDescending(p => p.ReleaseDate).FirstOrDefault();
            Console.WriteLine($"Task 3: Newest phone: {mostNewPhone}\n");

            var middlePricePhone = phones.OrderBy(p => p.Price).Skip(phones.Count / 2).FirstOrDefault();
            Console.WriteLine($"Task 3: Middle price phone: {middlePricePhone}\n");
            #endregion

            #region Task 4
            var fiveMostExpensivePhones = phones.OrderByDescending(p => p.Price).Take(5).ToList();
            Console.WriteLine($"Task 4: Five most expensive phones:");
            foreach (var phone in fiveMostExpensivePhones)
            {
                Console.WriteLine($"  {phone}");
            }
            Console.WriteLine("\n");

            var fiveMostAffordablePhones = phones.OrderBy(p => p.Price).Take(5).ToList();
            Console.WriteLine($"\nTask 4: Five most affordable phones:");
            foreach (var phone in fiveMostAffordablePhones)
            {
                Console.WriteLine($"  {phone}");
            }
            Console.WriteLine("\n");

            var threeMostOldestPhones = phones.OrderBy(p => p.ReleaseDate).Take(3).ToList();
            Console.WriteLine($"\nTask 4: Three most oldest phones:");
            foreach (var phone in threeMostOldestPhones)
            {
                Console.WriteLine($"  {phone}");
            }
            Console.WriteLine("\n");

            var threeMostNewestPhones = phones.OrderByDescending(p => p.ReleaseDate).Take(3).ToList();
            Console.WriteLine($"\nTask 4: Three most newest phones:");
            foreach (var phone in threeMostNewestPhones)
            {
                Console.WriteLine($"  {phone}");
            } 
            Console.WriteLine("\n");
            #endregion
            #region Task 5
            var statistics = phones.GroupBy(p => p.Manufacturer)
                .Select(g => new
                {
                    Manufacturer = g.Key,
                    Count = g.Count(),
                    AveragePrice = g.Average(p => p.Price),
                    MinPrice = g.Min(p => p.Price),
                    MaxPrice = g.Max(p => p.Price)
                }).ToList();
            foreach (var stat in statistics)
            {
                Console.WriteLine($"Task 5: Manufacturer: {stat.Manufacturer}, Count: {stat.Count}");
            }
            Console.WriteLine("\n");

            var statisticsbyModel = phones.GroupBy(p => p.Name)
                .Select(g => new
                {
                    Model = g.Key,
                    Count = g.Count(),
                    AveragePrice = g.Average(p => p.Price),
                    MinPrice = g.Min(p => p.Price),
                    MaxPrice = g.Max(p => p.Price)
                }).ToList();
            foreach (var stat in statisticsbyModel)
            {
                Console.WriteLine($"Task 5: Model: {stat.Model}, Count: {stat.Count}");
            }
            Console.WriteLine("\n");

            var staticticByYear = phones.GroupBy(p => p.ReleaseDate.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    Count = g.Count(),
                    AveragePrice = g.Average(p => p.Price),
                    MinPrice = g.Min(p => p.Price),
                    MaxPrice = g.Max(p => p.Price)
                }).ToList();

            foreach (var stat in staticticByYear)
            {
                Console.WriteLine($"Task 5: Year: {stat.Year}, Count: {stat.Count}");
            } Console.WriteLine("\n");
            #endregion
        }
    }
    public class Phone
    { 
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public float Price { get; set; }
        public DateTime ReleaseDate { get; set; }

        public Phone(string name, string manufacturer, float price, DateTime releaseDate)
        {
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            ReleaseDate = releaseDate;
        }
        public bool Equals(Phone other)
        {
            if (other == null) return false;
            return Name == other.Name && Manufacturer == other.Manufacturer && Price == other.Price && ReleaseDate == other.ReleaseDate;
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public override string ToString() 
        {
            return $"Phone: {Name}, Manufacturer: {Manufacturer}, Price: {Price}, Release Date: {ReleaseDate}";
        }
    }
}
