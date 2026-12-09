using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.BLL.Admins.DTOs
{
    public class PagedAccountsResponseDto
    {
        public List<AdminAccountResponseDto> CustomerAccountList { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }
}
