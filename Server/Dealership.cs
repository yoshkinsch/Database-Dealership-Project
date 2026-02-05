using Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class Dealership : IDealership
    {
        public string Name { get; set; }

        public List<ICarInfo> Cars { get; set; }

        public Dealership(string name, List<ICarInfo> cars)
        {
            Name = name;
            Cars = cars;
        }
    }
}
