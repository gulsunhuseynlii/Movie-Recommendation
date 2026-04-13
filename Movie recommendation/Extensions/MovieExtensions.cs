using Movie_recommendation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_recommendation.Extensions
{
    static class MovieExtensions
    {
        public static void Print(this Movie movie)
        {
            Console.WriteLine($"{movie.Id} - {movie.Title} ({movie.Genre}) Rating: {movie.Rating}");
        }
    }
}
