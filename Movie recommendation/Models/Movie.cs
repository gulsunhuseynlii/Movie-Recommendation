using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_recommendation.Models
{

    class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public double? Rating { get; set; }

        public Movie() { }

        public Movie(int id, string title, string genre)
        {
            Id = id;
            Title = title;
            Genre = genre;
        }
    }
}
