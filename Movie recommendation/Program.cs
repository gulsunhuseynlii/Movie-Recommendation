namespace Movie_recommendation
{
    class Program
    {
        static void Main()
        {
        
            MovieService service = new MovieService();
            FileService fileService = new FileService();

          
            RecommendationService recService = new RecommendationService();

            service.AddMovie(1, "Inception", "SciFi");
            service.AddMovie(2, "Titanic", "Drama");
            service.AddMovie(3, "Joker", "Drama");

            service.RateMovie(1, 9.5);
            service.RateMovie(2, 8.7);
            service.RateMovie(3, 9.0);

            Console.WriteLine("ALL MOVIES:");
            var movies = service.GetAllMovies();

            foreach (var movie in movies)
            {
                movie.Print(); 
            }

            Console.WriteLine("RECOMMENDED MOVIES:");
            recService.ShowRecommended(movies, m => m.Rating > 8.8);


            fileService.Save(movies);

       
            Console.WriteLine("LOADED FROM FILE:");
            var loaded = fileService.Load();

            foreach (var movie in loaded)
            {
                movie.Print();
            }

            Helpers.Helper.ShowMessage(" Program finished successfully!");
        }
    }
}
