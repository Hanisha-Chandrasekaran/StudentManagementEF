using Microsoft.EntityFrameworkCore;
using StudentManagementEF.Data;
using StudentManagementEF.Models;

namespace StudentManagementEF.Tests
{
    /// <summary>Tests the EF Core repository logic against the in-memory provider.</summary>
    public class StudentRepositoryTests
    {
        private static StudentRepository CreateRepository()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new StudentRepository(new AppDbContext(options));
        }

        private static Student NewStudent(string name, string email) => new()
        {
            Name = name,
            Age = 20,
            Email = email,
            Course = "Testing"
        };

        [Fact]
        public void Add_AssignsId_AndStudentCanBeRetrieved()
        {
            var repo = CreateRepository();

            var added = repo.Add(NewStudent("Meena", "meena@test.com"));
            var fetched = repo.GetById(added.StudentId);

            Assert.True(added.StudentId > 0);
            Assert.NotNull(fetched);
            Assert.Equal("Meena", fetched!.Name);
        }

        [Fact]
        public void GetAll_ReturnsStudents_OrderedById()
        {
            var repo = CreateRepository();
            repo.Add(NewStudent("A", "a@test.com"));
            repo.Add(NewStudent("B", "b@test.com"));

            var all = repo.GetAll();

            Assert.True(all.Count >= 2);
            Assert.Equal(all.Select(s => s.StudentId).OrderBy(i => i), all.Select(s => s.StudentId));
        }

        [Fact]
        public void GetById_UnknownId_ReturnsNull()
        {
            Assert.Null(CreateRepository().GetById(9999));
        }

        [Fact]
        public void Update_ExistingStudent_ChangesValues()
        {
            var repo = CreateRepository();
            var added = repo.Add(NewStudent("Old Name", "old@test.com"));

            var updated = repo.Update(new Student
            {
                StudentId = added.StudentId,
                Name = "New Name",
                Age = 25,
                Email = "new@test.com",
                Course = "Updated"
            });

            var fetched = repo.GetById(added.StudentId)!;
            Assert.True(updated);
            Assert.Equal("New Name", fetched.Name);
            Assert.Equal("Updated", fetched.Course);
        }

        [Fact]
        public void Update_UnknownStudent_ReturnsFalse()
        {
            var repo = CreateRepository();

            Assert.False(repo.Update(new Student { StudentId = 9999, Name = "X", Email = "x@test.com", Course = "C", Age = 20 }));
        }

        [Fact]
        public void Delete_ExistingStudent_RemovesIt()
        {
            var repo = CreateRepository();
            var added = repo.Add(NewStudent("Temp", "temp@test.com"));

            Assert.True(repo.Delete(added.StudentId));
            Assert.Null(repo.GetById(added.StudentId));
        }

        [Fact]
        public void Delete_UnknownStudent_ReturnsFalse()
        {
            Assert.False(CreateRepository().Delete(9999));
        }
    }
}
