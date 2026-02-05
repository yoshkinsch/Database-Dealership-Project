using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public interface IDealership
    {
        string Name { get; set; }

        List<ICarInfo> Cars { get; set; }
    }
}
