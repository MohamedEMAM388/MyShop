using myshop.Entities.Models;
using myShop.BLL.QueryParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.BLL.Specifications
{
    public class OrderSpecification
        : BaseSpecification<Order, Guid>
    {
        public OrderSpecification(
            OrderQueryParams queryParameter)
            : base()
        {
            AddOrderByDescinding(x => x.OrderDate);

            ApplyPagination(
                queryParameter.PageSize,
                queryParameter.PageIndex);
        }
    }
}
