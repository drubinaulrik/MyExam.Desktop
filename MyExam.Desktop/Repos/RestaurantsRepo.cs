using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using MyExam.Desktop.Models.DbSqliteModels;

namespace MyExam.Desktop.Repos
{
    public class RestaurantsRepo
    {
        private readonly RestaurantsContext _context = new RestaurantsContext();

        public int Count() => _context.Restaurants.Count();

        public int CountAbove() => _context.Restaurants.Where(r => r.Income > 25000).Count();

        public int CountBelow() => _context.Restaurants.Where(r => r.Income < 20000).Sum(r => r.Income);

        public int CountAnna() => _context.Restaurants.Where(r => r.Owner == "Nagy Anna").Max(r => r.Income);

        public int CountGabor() => _context.Restaurants.Where(r => r.Owner == "Kiss Gábor").Min(r => r.Income);

        public int CountKozotti() => _context.Restaurants.Where(r => r.Income > 20000 && r.Income < 40000).Count();

        public int CountLaszlo() => _context.Restaurants.Where(r => r.Owner == "Szabó László").Sum(r => r.Income);

    }
}
