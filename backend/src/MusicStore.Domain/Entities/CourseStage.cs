using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Common;

namespace MusicStore.Domain.Entities
{
    public class CourseStage :BaseEntity
    {
        // دوره‌ای که این سطح آموزشی متعلق به آن است
        public string CourseId { get; set; } = string.Empty;

        // عنوان سطح آموزشی
        public string Title { get; set; } = string.Empty;

        // توضیحات سطح
        public string? Description { get; set; }

        // ترتیب نمایش سطح‌ها
        public int Order { get; set; }
    }
}
