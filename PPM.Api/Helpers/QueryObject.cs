using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PPM.Api.Helpers
{
    public class QueryObject
    {
        private const int MaxPageSize = 200;
        private int _pageNumber = 1;
        private int _pageSize = 100;

        public string? Name { get; set; } = null;
        public bool isDescending { get; set; } = false;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
        }
    }
}