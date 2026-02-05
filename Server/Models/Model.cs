using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class Model
    {
        public int ModelId { get; set; }
        public int MakeId { get; set; }
        public string Name { get; set; }

        public Model(int modelId, int makeId, string name)
        {
            ModelId = modelId;
            MakeId = makeId;
            Name = name;
        }
    }
}
