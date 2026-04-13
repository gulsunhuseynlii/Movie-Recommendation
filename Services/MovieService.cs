using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_recommendation.Services
{
    class MovieService : IMovieService
    {
        private List<Movie> movies = new List<Movie>();
        private Dictionary<int, Movie> movieDictionary = new Dictionary<int, Movie>();

        public void AddMovie(Movie movie)
        {
            movies.Add(movie);
            movieDictionary[movie.Id] = movie;
        }

        public void AddMovie(int id, string title, string genre)
        {
            AddMovie(new Movie(id, title, genre));
        }

        public void DeleteMovie(int id)
        {
            if (movieDictionary.ContainsKey(id))
            {
                movies.Remove(movieDictionary[id]);
                movieDictionary.Remove(id);
            }
        }

        public List<Movie> GetAllMovies()
        {
            return movies;
        }

        public List<Movie> SearchByGenre(string genre)
        {
            return movies.Where(m => m.Genre == genre).ToList();
        }

        public void RateMovie(int id, double rating)
        {
            if (movieDictionary.ContainsKey(id))
                movieDictionary[id].Rating = rating;
        }
    }
}
