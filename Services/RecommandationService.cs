using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_recommendation.Services
{
    class RecommendationService
    {
        public delegate bool MovieFilter(Movie movie);

        public void ShowRecommended(List<Movie> movies, MovieFilter filter)
        {
            foreach (var movie in movies)
            {
                if (filter(movie))
                    Console.WriteLine($"{movie.Title} - {movie.Rating}");
            }
        }
    }
}
