using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using UniversityApi.Data;
using UniversityApi.Models;

namespace UniversityApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UniversityController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UniversityController(AppDbContext context)
        {
            _context = context;

            if (!_context.Groups.Any())
            {
                var group1 = new Group { Name = "ИП-21" };
                var group2 = new Group { Name = "ИП-22" };
                _context.Groups.AddRange(group1, group2);

                var course1 = new Course { Title = "Высшая математика" };
                var course2 = new Course { Title = "Программирование на C#" };
                _context.Courses.AddRange(course1, course2);

                var student1 = new Student { FirstName = "Иван", LastName = "Иванов", Group = group1 };
                student1.Courses.Add(course1);
                student1.Courses.Add(course2);

                var student2 = new Student { FirstName = "Петр", LastName = "Петров", Group = group2 };
                student2.Courses.Add(course2);

                _context.Students.AddRange(student1, student2);
                _context.SaveChanges();
            }
        }

        [HttpGet("students")]
        public ActionResult<IEnumerable<Student>> GetStudents()
        {
            return _context.Students.Include(s => s.Group).Include(s => s.Courses).ToList();
        }

        [HttpGet("students/{id}")]
        public ActionResult<Student> GetStudent(int id)
        {
            var student = _context.Students.Include(s => s.Group).Include(s => s.Courses).FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return student;
        }

        [HttpPost("students")]
        public ActionResult<Student> CreateStudent(string firstName, string lastName, int groupId)
        {
            var group = _context.Groups.Find(groupId);
            if (group == null)
            {
                return BadRequest("Группа не найдена");
            }

            var student = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                GroupId = groupId
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(student);
        }

        [HttpPut("students/{id}")]
        public IActionResult UpdateStudent(int id, string firstName, string lastName, int groupId)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }

            var group = _context.Groups.Find(groupId);
            if (group == null)
            {
                return BadRequest("Группа не найдена");
            }

            student.FirstName = firstName;
            student.LastName = lastName;
            student.GroupId = groupId;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("students/{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPost("students/{studentId}/add-course/{courseId}")]
        public IActionResult AddCourseToStudent(int studentId, int courseId)
        {
            var student = _context.Students.Include(s => s.Courses).FirstOrDefault(s => s.Id == studentId);
            var course = _context.Courses.Find(courseId);

            if (student == null || course == null)
            {
                return NotFound("Студент или курс не найден");
            }

            if (!student.Courses.Any(c => c.Id == courseId))
            {
                student.Courses.Add(course);
                _context.SaveChanges();
            }

            return Ok();
        }

        [HttpGet("groups")]
        public ActionResult<IEnumerable<Group>> GetGroups()
        {
            return _context.Groups.ToList();
        }

        [HttpPost("groups")]
        public ActionResult<Group> CreateGroup(string name)
        {
            var group = new Group { Name = name };
            _context.Groups.Add(group);
            _context.SaveChanges();
            return Ok(group);
        }

        [HttpGet("courses")]
        public ActionResult<IEnumerable<Course>> GetCourses()
        {
            return _context.Courses.ToList();
        }

        [HttpPost("courses")]
        public ActionResult<Course> CreateCourse(string title)
        {
            var course = new Course { Title = title };
            _context.Courses.Add(course);
            _context.SaveChanges();
            return Ok(course);
        }
    }
}