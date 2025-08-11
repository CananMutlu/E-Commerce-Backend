using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public float Price { get; set; }
        public int Rate { get; set; }
        public int CommentCount { get; set; }
        public int Stock { get; set; }
        

        public List<CategoryLiteDto> Categories { get; set; } = [];
    }

}
