using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStore.Application.DTOS.Categories
{
    public class CategoryCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? ParentId { get; set; }
    }
}
