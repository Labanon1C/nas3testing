using Microsoft.AspNetCore.Mvc;
using StudentInformation.Data;

namespace StudentInformation.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        //GET: Student
        public async Task<IActionResult> Index()
        {
            var _Student = await _context.Student.OrderByDescending(x => x.Id).ToListAsync();
            if (_Student.Count < 1) await CreateTestData();
            return _context.students != null ? View(_Student) : Problem ("Entity set 'AppDbContext"); 
        }

        private
    }
}
