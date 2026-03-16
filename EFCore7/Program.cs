using EFCore7.Entities;
using EFCore7.Entities;
using System;
using System.Linq;

namespace MoviesPlatform
{
    class Program
    {
        static void Main()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 - Create User");
                Console.WriteLine("2 - Show Users");
                Console.WriteLine("3 - Add Movie");
                Console.WriteLine("4 - Show Movies");
                Console.WriteLine("0 - Exit");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateUser(db);
                        break;

                    case "2":
                        ShowUsers(db);
                        break;

                    case "3":
                        AddMovie(db);
                        break;

                    case "4":
                        ShowMovies(db);
                        break;

                    case "0":
                        return;
                }
            }
        }

        static void CreateUser(AppDbContext db)
        {
            Console.Write("Username: ");
            var username = Console.ReadLine();

            Console.Write("Email: ");
            var email = Console.ReadLine();

            Console.Write("Password: ");
            var password = Console.ReadLine();

            var user = new User
            {
                Username = username,
                Email = email,
                Password = password
            };

            db.Users.Add(user);
            db.SaveChanges();
        }

        static void ShowUsers(AppDbContext db)
        {
            var users = db.Users.ToList();

            foreach (var u in users)
                Console.WriteLine($"{u.Id} | {u.Username} | {u.Email}");

            Console.ReadLine();
        }

        static void AddMovie(AppDbContext db)
        {
            Console.Write("Title: ");
            var title = Console.ReadLine();

            Console.Write("Year: ");
            var year = int.Parse(Console.ReadLine());

            Console.Write("Description: ");
            var description = Console.ReadLine();

            Console.Write("UserId: ");
            var userId = int.Parse(Console.ReadLine());

            var movie = new Movie
            {
                Title = title,
                Year = year,
                Description = description,
                UserId = userId
            };

            db.Movies.Add(movie);
            db.SaveChanges();
        }

        static void ShowMovies(AppDbContext db)
        {
            var movies = db.Movies.ToList();

            foreach (var m in movies)
                Console.WriteLine($"{m.Id} | {m.Title} | {m.Year}");

            Console.ReadLine();
        }
    }
}