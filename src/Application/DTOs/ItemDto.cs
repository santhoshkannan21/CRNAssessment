using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class ItemDto
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateItemDto
    {
        public int Quantity { get; set; }
    }
}
