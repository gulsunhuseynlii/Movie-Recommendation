using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Movie_recommendation.Services
{
    class FileService
    {
        public void Save(List<Movie> movies)
        {
            string json = JsonSerializer.Serialize(movies);
            File.WriteAllText("movies.json", json);
        }

        public List<Movie> Load()
        {
            if (!File.Exists("movies.json"))
                return new List<Movie>();

            string json = File.ReadAllText("movies.json");
            return JsonSerializer.Deserialize<List<Movie>>(json);
        }
    }
}
