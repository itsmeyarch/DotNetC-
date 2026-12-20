using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Movie : IDisposable
    {
        private bool disposed = false;

        public string Title { get; set; }
        public string Studio { get; set; }
        public string Genre { get; set; }
        public int Duration { get; set; }
        public int Year { get; set; }

        public Movie(string title, string studio, string genre, int duration, int year)
        {
            Title = title;
            Studio = studio;
            Genre = genre;
            Duration = duration;
            Year = year;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{Title} ({Year}) | {Studio} | {Genre} | {Duration} хв");
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    Console.WriteLine($"Звільнено керовані ресурси фільму: {Title}");
                }
                Console.WriteLine($"Звільнено некеровані ресурси фільму: {Title}");
                disposed = true;
            }
        }

        ~Movie()
        {
            Console.WriteLine($"Деструктор Movie спрацював для: {Title}");
            Dispose(false);
        }
    }

    public class Play : IDisposable
    {
        private bool disposed = false;

        public string Title { get; set; }
        public string Theater { get; set; }
        public string Genre { get; set; }
        public int Duration { get; set; }
        public List<string> Actors { get; set; }

        public Play(string title, string theater, string genre, int duration, List<string> actors)
        {
            Title = title;
            Theater = theater;
            Genre = genre;
            Duration = duration;
            Actors = actors ?? new List<string>();
        }

        public void AddActor(string actor)
        {
            Actors.Add(actor);
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{Title} | {Theater} | {Genre} | {Duration} хв | Актори: {string.Join(", ", Actors)}");
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    Actors.Clear();
                    Console.WriteLine($"Звільнено керовані ресурси вистави: {Title}");
                }
                Console.WriteLine($"Звільнено некеровані ресурси вистави: {Title}");
                disposed = true;
            }
        }

        ~Play()
        {
            Console.WriteLine($"Деструктор Play спрацював для: {Title}");
            Dispose(false);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Movie m1 = new Movie("Інтерстеллар", "Warner Bros.", "Sci-Fi", 169, 2014);
            m1.ShowInfo();
            m1 = null;

            CreateTempMovies();
            GC.Collect();
            GC.WaitForPendingFinalizers();

            Play p1 = new Play("Гамлет", "Театр Франка", "Трагедія", 180, new List<string> { "Актор 1", "Актор 2" });
            p1.AddActor("Актор 3");
            p1.ShowInfo();
            p1.Dispose();

            using (Movie m2 = new Movie("Дюна", "Legendary", "Sci-Fi", 155, 2021))
            {
                m2.ShowInfo();
            }

            CreateTempPlays();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        static void CreateTempMovies()
        {
            Movie temp1 = new Movie("Матриця", "Warner Bros.", "Action", 136, 1999);
            Movie temp2 = new Movie("Початок", "Syncopy", "Thriller", 148, 2010);
            temp1.ShowInfo();
            temp2.ShowInfo();
        }

        static void CreateTempPlays()
        {
            Play tempPlay = new Play("Кайдашева сім'я", "Національний театр", "Комедія", 130, new List<string> { "Актор А", "Актор Б" });
            tempPlay.ShowInfo();
        }
    }
}