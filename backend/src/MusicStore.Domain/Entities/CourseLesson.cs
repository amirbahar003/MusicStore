using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Common;

namespace MusicStore.Domain.Entities
{
    public class CourseLesson:BaseEntity
    {

        // فصلی که این جلسه متعلق به آن است
        public string CourseSectionId { get; set; } = string.Empty;

        // عنوان جلسه
        public string Title { get; set; } = string.Empty;

        // توضیحات جلسه
        public string? Description { get; set; }

        // ترتیب نمایش جلسه
        public int Order { get; set; }

        // آیا جلسه رایگان است؟
        public bool IsFree { get; set; }

        // شناسه ویدیوی رایگان در GridFS
        public string? GridFsVideoId { get; set; }
    }
}
