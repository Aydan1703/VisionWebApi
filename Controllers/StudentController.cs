using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisionAPİ.DAL.EfCore;
using VisionAPİ.Entities;
using VisionAPİ.Entities.DTOs;

namespace VisionAPİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly BackendDbContext _backendDbContext;
        public StudentController(BackendDbContext context)
        {
            _backendDbContext = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _backendDbContext.Students.ToListAsync();
            return Ok();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _backendDbContext.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null)
            { 
                return NotFound();
            }
            return Ok(student);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentDto student)
        {
            Student student1 = new Student
            {
                Name = student.Name,
                FirstName = student.Surname,
                Age = student.Age,
            };
            await _backendDbContext.Students.AddAsync(student1);
            await _backendDbContext.SaveChangesAsync();
            return NoContent(); 
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,UpdateStudentDto student)
        {
            Student student1 = await _backendDbContext.Students.FirstOrDefaultAsync(s=>s.Id==id);
            if (student1 == null) { return NotFound(); }
            student1.Name= student.Name==null?student.Name=student1.Name:student.Name;
            student1.Age= student.Age == null ? student.Age = student1.Age: student.Age;
            student1.FirstName = student.Surname == null ? student.Surname = student1.FirstName : student.Surname; ;
            _backendDbContext.Update(student);
            await _backendDbContext.SaveChangesAsync();
            return NoContent(); //burda moterizede niye student yazsaq ne olacaq-----------------
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) 
        {
            var student= await _backendDbContext.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) 
            {
                return NotFound();
            }
            _backendDbContext.Remove(student);
            await _backendDbContext.SaveChangesAsync();//await hemise savechangesde yazilir ya nece?
            return Ok();
        }


    }
}
