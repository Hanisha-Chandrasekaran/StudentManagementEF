using Microsoft.EntityFrameworkCore;
using StudentManagementEF.Models;

namespace StudentManagementEF.Data
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAll()
        {
            return _context.Students
                .AsNoTracking()
                .OrderBy(s => s.StudentId)
                .ToList();
        }

        public Student? GetById(int id)
        {
            return _context.Students.Find(id);
        }

        public Student Add(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            return student;
        }

        public bool Update(Student student)
        {
            var existing = _context.Students.Find(student.StudentId);

            if (existing == null)
                return false;

            existing.Name = student.Name;
            existing.Age = student.Age;
            existing.Email = student.Email;
            existing.Course = student.Course;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _context.Students.Find(id);

            if (existing == null)
                return false;

            _context.Students.Remove(existing);
            _context.SaveChanges();
            return true;
        }
    }
}
