using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.Courses.Stages;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Mappers.Courses.Stages
{
    public static class CourseStageMapper
    {
        public static CourseStageDto ToDto(CourseStage stage)
        {
            return new CourseStageDto
            {
                Id = stage.Id,
                CourseId = stage.CourseId,
                Title = stage.Title,
                Description = stage.Description,
                Order = stage.Order
            };
        }
    }
}
