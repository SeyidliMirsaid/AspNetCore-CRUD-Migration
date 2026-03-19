using AspNetCore_CRUD_Migration.DbConnect;
using AspNetCore_CRUD_Migration.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace AspNetCore_CRUD_Migration.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly EducationDbContext _db;
        public StudentController(EducationDbContext database)
        {
            _db = database;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudent()
        {
            Stopwatch stopwatch = new Stopwatch();
            var list = await _db.Students.ToListAsync();

            stopwatch.Stop();
            Console.WriteLine($"Timer: {stopwatch.Elapsed.TotalMilliseconds} : ms");
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent([FromForm] Student student)
        {
            if (student == null)
            {
                return BadRequest("Student is null");
            }
            await _db.Students.AddAsync(student);
            await _db.SaveChangesAsync();
            return StatusCode(StatusCodes.Status201Created, student);
        }

        [HttpPut("id")]
        public async Task<IActionResult> UpdateStudent([FromForm] Student student)
        {
            var selectedStudent = await _db.Students.FindAsync(student.Id);
            if (selectedStudent == null)
            {
                return BadRequest("There is no such a student");
            }
            selectedStudent.Name = student.Name;
            selectedStudent.Surname = student.Surname;
            selectedStudent.Email = student.Email;
            selectedStudent.CourseName = student.CourseName;
            selectedStudent.IsActive = student.IsActive;
            _db.Students.Update(selectedStudent);
            await _db.SaveChangesAsync();
            return Content("Student updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int? id)
        {
            var selectedStudent = await _db.Students.FindAsync(id);
            if (selectedStudent == null)
            {
                return BadRequest("There is no such a student");
            }
            _db.Students.Remove(selectedStudent);
            await _db.SaveChangesAsync();
            return Content("Student deleted successfully");
        }
    }
}
