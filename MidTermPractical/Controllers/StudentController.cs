using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MidTermPractical.CustomException;
using MidTermPractical.Data;
using MidTermPractical.Models;

namespace MidTermPractical.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudentDetail()
        {
            return Ok(await _context.StudentDetails.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _context.StudentDetails.FindAsync(id);
            if (student == null)
            {
                throw new StudentNotFoundException("No student is avaliable with this Id.");
            }
            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> Create(StudentDetail student)
        {
            _context.StudentDetails.Add(student);
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StudentDetail student)
        {
            if (id != student.Id) return BadRequest();
            _context.Entry(student).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.StudentDetails.FindAsync(id);
            if (student == null) return NotFound();
            _context.StudentDetails.Remove(student);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
