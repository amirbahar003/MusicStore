using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStore.Application.DTOS.Courses
{
    public class CoursePaginationRequestDto
    {
        public int Page { get; set; } 

        public int PageSize { get; set; } 

        public string? Search { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public string? SortBy { get; set; }

        public string? SortOrder { get; set; }
    }
}
