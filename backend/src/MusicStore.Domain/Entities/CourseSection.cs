using MusicStore.Domain.Common;

namespace MusicStore.Domain.Entities;

public class CourseSection : BaseEntity
{
    // سطح آموزشی مربوط به این فصل
    public string CourseStageId { get; set; } = string.Empty;

    // عنوان فصل
    public string Title { get; set; } = string.Empty;

    // توضیحات فصل
    public string? Description { get; set; }

    // ترتیب نمایش فصل
    public int Order { get; set; }
}