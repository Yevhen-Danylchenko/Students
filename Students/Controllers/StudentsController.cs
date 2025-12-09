using Microsoft.AspNetCore.Mvc;
using Students.Models;
using System.Text.Json;

namespace StudentApp.Controllers
{
    [Route("students")]
    public class StudentsController : Controller
    {
        private readonly string _filePath = Path.Combine("Data", "students.json");

        [HttpPost("add")]
        public IActionResult Add(Student student)
        {
            List<Student> students = new();

            if (System.IO.File.Exists(_filePath))
            {
                var json = System.IO.File.ReadAllText(_filePath);
                students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
            }

            students.Add(student);
            System.IO.File.WriteAllText(_filePath, JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true }));

            // Повертаємо користувача назад на головну сторінку
            return Redirect("/index.html");
        }

        [HttpGet("download")]
        public IActionResult Download()
        {
            if (!System.IO.File.Exists(_filePath))
                return NotFound("Файл ще не створено");

            var bytes = System.IO.File.ReadAllBytes(_filePath);
            return File(bytes, "application/json", "students.json");
        }
    }
}
