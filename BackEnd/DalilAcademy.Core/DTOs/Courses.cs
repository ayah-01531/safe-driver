using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.DTOs
{
    public class Courses
    {
        public record CreateCourseDto(string Title, decimal Price, int InstructorId);
        public record UpdateCourseDto(int Id, string Title, decimal Price);
        public record CourseResponseDto(
        int Id,
        string Title,
        decimal Price,
        string? InstructorName); // flattened — no nested Instructor object
    }
}
