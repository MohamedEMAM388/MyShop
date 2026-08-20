using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.BLL.DTOS
{
    public class OrderDTO
    {
        public Guid Id { get; set; }

        public string CustomerName { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal Total { get; set; }

        public string Status { get; set; }
    }
}
