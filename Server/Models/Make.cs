using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class Make
    {
        public int MakeId { get; set; }
        public string Name { get; set; }

        public Make(int makeId, string name)
        {
            MakeId = makeId;
            Name = name;
        }
    }
}
