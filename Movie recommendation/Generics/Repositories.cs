using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_recommendation.Generics
{
    class Repositories<T> where T : class
    {
        public List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }
    }
}
