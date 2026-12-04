using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StudentManagementEF.Controllers;
using StudentManagementEF.Data;
using StudentManagementEF.Models;

namespace StudentManagementEF.Tests
{
    public class StudentsControllerTests
    {
        private readonly Mock<IStudentRepository> _mockRepository;
        private readonly StudentsController _controller;

        public StudentsControllerTests()
        {
            _mockRepository = new Mock<IStudentRepository>();
            _controller = new StudentsController(
                _mockRepository.Object,
                NullLogger<StudentsController>.Instance);
        }

        private static Student Sample(int id = 1) => new()
        {
            StudentId = id,
            Name = "Arun",
            Age = 21,
            Email = "arun@test.com",
            Course = "Computer Science"
        };

        // =====================================================
        //  CRUD – valid inputs and expected outputs
        // =====================================================

        [Fact]
        public void GetAllStudents_ReturnsOk_WithAllStudents()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetAll())
                           .Returns(new List<Student> { Sample(1), Sample(2) });

            // Act
            var result = _controller.GetAllStudents();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var students = Assert.IsType<List<Student>>(ok.Value);
            Assert.Equal(2, students.Count);
        }

        [Fact]
        public void GetStudentById_ValidId_ReturnsOk_WithStudent()
        {
            _mockRepository.Setup(r => r.GetById(1)).Returns(Sample(1));

            var result = _controller.GetStudentById(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            var student = Assert.IsType<Student>(ok.Value);
            Assert.Equal("Arun", student.Name);
        }

        [Fact]
        public void AddStudent_ValidStudent_ReturnsCreated()
        {
            _mockRepository.Setup(r => r.Add(It.IsAny<Student>()))
                           .Returns((Student s) => { s.StudentId = 10; return s; });

            var result = _controller.AddStudent(Sample(0));

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var student = Assert.IsType<Student>(created.Value);
            Assert.Equal(10, student.StudentId);
            _mockRepository.Verify(r => r.Add(It.IsAny<Student>()), Times.Once);
        }

        [Fact]
        public void UpdateStudent_ExistingStudent_ReturnsOk()
        {
            _mockRepository.Setup(r => r.Update(It.IsAny<Student>())).Returns(true);

            var result = _controller.UpdateStudent(1, Sample(1));

            Assert.IsType<OkObjectResult>(result);
            _mockRepository.Verify(r => r.Update(It.IsAny<Student>()), Times.Once);
        }

        [Fact]
        public void DeleteStudent_ExistingStudent_ReturnsOk()
        {
            _mockRepository.Setup(r => r.Delete(1)).Returns(true);

            var result = _controller.DeleteStudent(1);

            Assert.IsType<OkObjectResult>(result);
            _mockRepository.Verify(r => r.Delete(1), Times.Once);
        }

        // =====================================================
        //  Edge cases – null / invalid values / not found
        // =====================================================

        [Fact]
        public void GetStudentById_UnknownId_ReturnsNotFound()
        {
            _mockRepository.Setup(r => r.GetById(99)).Returns((Student?)null);

            var result = _controller.GetStudentById(99);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetStudentById_InvalidId_ReturnsBadRequest(int id)
        {
            var result = _controller.GetStudentById(id);

            Assert.IsType<BadRequestObjectResult>(result);
            _mockRepository.Verify(r => r.GetById(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void AddStudent_NullStudent_ReturnsBadRequest()
        {
            var result = _controller.AddStudent(null!);

            Assert.IsType<BadRequestObjectResult>(result);
            _mockRepository.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public void AddStudent_InvalidModelState_ReturnsBadRequest()
        {
            _controller.ModelState.AddModelError("Name", "The Name field is required.");

            var result = _controller.AddStudent(new Student());

            Assert.IsType<BadRequestObjectResult>(result);
            _mockRepository.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public void UpdateStudent_IdMismatch_ReturnsBadRequest()
        {
            var result = _controller.UpdateStudent(2, Sample(1));

            Assert.IsType<BadRequestObjectResult>(result);
            _mockRepository.Verify(r => r.Update(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public void UpdateStudent_NullStudent_ReturnsBadRequest()
        {
            Assert.IsType<BadRequestObjectResult>(_controller.UpdateStudent(1, null!));
        }

        [Fact]
        public void UpdateStudent_UnknownStudent_ReturnsNotFound()
        {
            _mockRepository.Setup(r => r.Update(It.IsAny<Student>())).Returns(false);

            var result = _controller.UpdateStudent(5, Sample(5));

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void DeleteStudent_UnknownStudent_ReturnsNotFound()
        {
            _mockRepository.Setup(r => r.Delete(99)).Returns(false);

            Assert.IsType<NotFoundObjectResult>(_controller.DeleteStudent(99));
        }

        [Fact]
        public void DeleteStudent_InvalidId_ReturnsBadRequest()
        {
            Assert.IsType<BadRequestObjectResult>(_controller.DeleteStudent(0));
        }

        // =====================================================
        //  Exception handling
        // =====================================================

        [Fact]
        public void GetAllStudents_WhenRepositoryThrows_Returns500()
        {
            _mockRepository.Setup(r => r.GetAll())
                           .Throws(new InvalidOperationException("DB down"));

            var result = _controller.GetAllStudents();

            var error = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, error.StatusCode);
        }

        [Fact]
        public void AddStudent_WhenDbUpdateException_ReturnsConflict()
        {
            _mockRepository.Setup(r => r.Add(It.IsAny<Student>()))
                           .Throws(new DbUpdateException("Duplicate email", new Exception()));

            var result = _controller.AddStudent(Sample(0));

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public void AddStudent_WhenUnexpectedException_Returns500()
        {
            _mockRepository.Setup(r => r.Add(It.IsAny<Student>()))
                           .Throws(new Exception("boom"));

            var result = _controller.AddStudent(Sample(0));

            Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
        }

        [Fact]
        public void UpdateStudent_WhenDbUpdateException_ReturnsConflict()
        {
            _mockRepository.Setup(r => r.Update(It.IsAny<Student>()))
                           .Throws(new DbUpdateException("Duplicate email", new Exception()));

            Assert.IsType<ConflictObjectResult>(_controller.UpdateStudent(1, Sample(1)));
        }

        [Fact]
        public void DeleteStudent_WhenRepositoryThrows_Returns500()
        {
            _mockRepository.Setup(r => r.Delete(It.IsAny<int>()))
                           .Throws(new Exception("boom"));

            Assert.Equal(500, Assert.IsType<ObjectResult>(_controller.DeleteStudent(1)).StatusCode);
        }

        // =====================================================
        //  Role-based access (Students cannot CRUD, Teachers can)
        // =====================================================

        [Theory]
        [InlineData(nameof(StudentsController.AddStudent))]
        [InlineData(nameof(StudentsController.UpdateStudent))]
        [InlineData(nameof(StudentsController.DeleteStudent))]
        public async Task WriteActions_AreForbiddenForStudents(string action)
        {
            var allowed = await AuthTestHelper.IsAllowedAsync(
                typeof(StudentsController), action, AuthTestHelper.UserWithRole("Student"));

            Assert.False(allowed);
        }

        [Theory]
        [InlineData(nameof(StudentsController.AddStudent))]
        [InlineData(nameof(StudentsController.UpdateStudent))]
        [InlineData(nameof(StudentsController.DeleteStudent))]
        public async Task WriteActions_AreAllowedForTeachers(string action)
        {
            var allowed = await AuthTestHelper.IsAllowedAsync(
                typeof(StudentsController), action, AuthTestHelper.UserWithRole("Teacher"));

            Assert.True(allowed);
        }

        [Theory]
        [InlineData(nameof(StudentsController.GetAllStudents), "Student")]
        [InlineData(nameof(StudentsController.GetAllStudents), "Teacher")]
        [InlineData(nameof(StudentsController.GetStudentById), "Student")]
        [InlineData(nameof(StudentsController.GetStudentById), "Teacher")]
        public async Task ReadActions_AreAllowedForBothRoles(string action, string role)
        {
            var allowed = await AuthTestHelper.IsAllowedAsync(
                typeof(StudentsController), action, AuthTestHelper.UserWithRole(role));

            Assert.True(allowed);
        }

        [Theory]
        [InlineData(nameof(StudentsController.GetAllStudents))]
        [InlineData(nameof(StudentsController.AddStudent))]
        public async Task AllActions_AreDeniedForAnonymousUsers(string action)
        {
            var allowed = await AuthTestHelper.IsAllowedAsync(
                typeof(StudentsController), action, AuthTestHelper.Anonymous());

            Assert.False(allowed);
        }
    }
}
