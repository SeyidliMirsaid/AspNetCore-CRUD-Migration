using AspNetCore_CRUD_Migration.DbConnect;
using AspNetCore_CRUD_Migration.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetCore_CRUD_Migration.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly EducationDbContext _db;
        public CourseController(EducationDbContext database)
        {
            _db = database;
        }

        [HttpGet]
        public IActionResult GetCourse()
        {
            var list = _db.Courses.ToList();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromForm] Course course)
        {
            if (course == null)
            {
                return BadRequest("This course haven't yet been created");
            }
            Stopwatch stopwatch = new Stopwatch();
            var new_course = new Course
            {
                Name = course.Name,
                Description = course.Description,
                WorkTime = $"{stopwatch.Elapsed.Ticks}",
                Student = course.Student,
                IsActive = course.IsActive
            };
            await _db.Courses.AddAsync(course);
            await _db.SaveChangesAsync();
            stopwatch.Stop();
            return StatusCode(StatusCodes.Status201Created, course);
        }

        [HttpPut("id")]
        public async Task<IActionResult> Update([FromForm] Course course)
        {
            var selectedCourse = await _db.Courses.FindAsync(course.Id);
            if (selectedCourse == null)
            {
                return BadRequest("There is no such a student");
            }
            Stopwatch stopwatch = new Stopwatch();
            selectedCourse.Name = course.Name;
            selectedCourse.Description = course.Description;
            selectedCourse.WorkTime = $"{stopwatch.Elapsed.Ticks}";
            selectedCourse.Student = course.Student;
            selectedCourse.IsActive = course.IsActive;
            _db.Courses.Update(selectedCourse);
            await _db.SaveChangesAsync();
            stopwatch.Stop();
            return Content("Course updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            var selectedCourse = await _db.Courses.FindAsync(id);
            if (selectedCourse == null)
            {
                return BadRequest("There is no such a course");
            }
            _db.Courses.Remove(selectedCourse);
            await _db.SaveChangesAsync();
            return Content("Student deleted successfully");
        }
    }
}
