using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.BLL.QueryParams
{
    public class OrderQueryParams
    {
        #region Pagination

        private int _pageIndex = 1;

        public int PageIndex
        {
            get => _pageIndex;

            set
            {
                _pageIndex = value <= 0
                    ? _pageIndex
                    : value;
            }
        }

        private const int MaxPageSize = 5;
        private const int DefaultPageSize = 5;

        private int _pageSize = DefaultPageSize;

        public int PageSize
        {
            get => _pageSize;

            set
            {
                if (value <= 0)
                    _pageSize = DefaultPageSize;

                else if (value > MaxPageSize)
                    _pageSize = MaxPageSize;

                else
                    _pageSize = value;
            }
        }

        #endregion
    }
}
