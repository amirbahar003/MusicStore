using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Common;

namespace MusicStore.Domain.Entities
{
    public class Instructor :BaseEntity
    {
        // نام مدرس
        public string FullName { get; set; } = string.Empty;

        // توضیحات درباره مدرس
        public string? Bio { get; set; }

        // تصویر پروفایل مدرس
        public string? ProfileImageUrl { get; set; }

        // دوره‌هایی که این مدرس تدریس می‌کند
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
