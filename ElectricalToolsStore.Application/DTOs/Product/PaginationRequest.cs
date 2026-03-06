using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Product
{
    public class PaginationRequest
    {
        private int _page = 1;
        private int _pageSize = 20;

        public int Page
        {
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            // ✅ منخليش حد يطلب 1000 منتج دفعة واحدة
            set => _pageSize = value > 50 ? 50 : value < 1 ? 1 : value;
        }
    }
}
