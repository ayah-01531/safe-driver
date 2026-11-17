using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.Courses;
namespace SafeDrive.Core.Service
{
        public interface ICourseService
    {
        Task<List<CourseResponseDto>> GetAllAsync();

        Task<CourseResponseDto?> GetByIdAsync(int id);

        Task<CourseResponseDto> CreateAsync(CreateCourseDto CreateCourseDto);

        Task<CourseResponseDto> UpdateAsync(UpdateCourseDto UpdateCourseDto);

        Task<bool> DeleteAsync(int id);
    }
}


