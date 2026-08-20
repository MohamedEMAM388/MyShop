using myshop.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.BLL.Specifications
{
    internal class AllOrdersSpecification : BaseSpecification<Order , Guid>
    {

        public AllOrdersSpecification()
        {
            AddOrderByDescinding(o => o.OrderDate);
        }
    }
}
