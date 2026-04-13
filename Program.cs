using Movie_recommendation.Services;

namespace Movie_recommendation
{
    internal class Program
    {
        static void Main()
        {
          
            MovieService service = new MovieService();
            FileService fileService = new FileService();

          
            service.AddMovie(1, "Inception", "SciFi");
            service.AddMovie(2, "Titanic", "Drama");
            service.AddMovie(3, "Interstellar", "SciFi");
            service.AddMovie(4, "Joker", "Drama");

            
            service.RateMovie(1, 9.5);
            service.RateMovie(2, 8.7);
            service.RateMovie(3, 9.3);
            service.RateMovie(4, 9.0);

         
            Console.WriteLine("ALL MOVIES:");
            var movies = service.GetAllMovies();

            foreach (var m in movies)
            {
                Console.WriteLine($"{m.Id} - {m.Title} ({m.Genre}) Rating: {m.Rating}");
            }

            
            Console.WriteLine("DRAMA MOVIES:");
            var dramas = service.SearchByGenre("Drama");

            foreach (var m in dramas)
            {
                Console.WriteLine($"{m.Title}");
            }

            
            fileService.Save(movies);

           
            Console.WriteLine("LOADED:");
            var loaded = fileService.Load();

            foreach (var m in loaded)
            {
                Console.WriteLine($"{m.Title} - {m.Rating}");
            }
        }
    }
    }

