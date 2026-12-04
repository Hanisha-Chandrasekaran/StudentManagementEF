using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementEF.Data;
using StudentManagementEF.Models;

namespace StudentManagementEF.Controllers
{
    [Authorize]   // Students and Teachers can read
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentRepository repository, ILogger<StudentsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        private IActionResult ServerError(Exception ex, string action)
        {
            _logger.LogError(ex, "Error while trying to {Action}.", action);
            return StatusCode(500, "An unexpected error occurred.");
        }

        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            try
            {
                return Ok(_repository.GetAll());
            }
            catch (Exception ex)
            {
                return ServerError(ex, "load students");
            }
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid student ID.");

            try
            {
                var student = _repository.GetById(id);

                if (student == null)
                    return NotFound("Student not found.");

                return Ok(student);
            }
            catch (Exception ex)
            {
                return ServerError(ex, "load a student");
            }
        }

        // POST: api/students   (Teacher only)
        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (student == null)
                return BadRequest("Student data is required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                student.StudentId = 0;   // let the database generate the identity value
                var created = _repository.Add(student);

                return CreatedAtAction(nameof(GetStudentById),
                    new { id = created.StudentId }, created);
            }
            catch (DbUpdateException)
            {
                return Conflict("Unable to save the student. The email may already be in use.");
            }
            catch (Exception ex)
            {
                return ServerError(ex, "add a student");
            }
        }

        // PUT: api/students/1   (Teacher only)
        [Authorize(Roles = "Teacher")]
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            if (student == null)
                return BadRequest("Student data is required.");

            if (id <= 0 || id != student.StudentId)
                return BadRequest("Student ID mismatch.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                return _repository.Update(student)
                    ? Ok("Student updated successfully.")
                    : NotFound("Student not found.");
            }
            catch (DbUpdateException)
            {
                return Conflict("Unable to update the student. The email may already be in use.");
            }
            catch (Exception ex)
            {
                return ServerError(ex, "update a student");
            }
        }

        // DELETE: api/students/1   (Teacher only)
        [Authorize(Roles = "Teacher")]
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid student ID.");

            try
            {
                return _repository.Delete(id)
                    ? Ok("Student deleted successfully.")
                    : NotFound("Student not found.");
            }
            catch (Exception ex)
            {
                return ServerError(ex, "delete a student");
            }
        }
    }
}
