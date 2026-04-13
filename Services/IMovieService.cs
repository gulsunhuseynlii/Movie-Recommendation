using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_recommendation.Services
{
    interface IMovieService
    {
        void AddMovie(Movie movie);
        void DeleteMovie(int id);
        List<Movie> GetAllMovies();
        List<Movie> SearchByGenre(string genre);
        void RateMovie(int id, double rating);
    }
}
