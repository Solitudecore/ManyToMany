using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyToMany.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public List<Feature> Features { get; set; }
    }
}
