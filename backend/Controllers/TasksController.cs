using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CloudBackend.Data;
using CloudBackend.Models;
using CloudBackend.DTOs; 

namespace CloudBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskReadDto>>> GetAll()
        {
            // Pobieramy encje z bazy danych
            var tasks = await _context.Tasks.ToListAsync();
            // Mapujemy każdą encję na obiekt DTO
            var tasksDto = tasks.Select(t => new TaskReadDto
            {
                Id = t.Id,
                Name = t.Name,
                IsCompleted = t.IsCompleted
            });
            return Ok(tasksDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskReadDto>> GetById(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();  // Zwracamy DTO zamiast czystej encji
            return Ok(new TaskReadDto 
            { 
                Id = task.Id, 
                Name = task.Name, 
                IsCompleted = task.IsCompleted 
            });
        }

        [HttpPost]
        public async Task<ActionResult<TaskReadDto>> Create(TaskCreateDto taskDto)
        {
            // 1. Mapowanie DTO -> Entity
            // Przekształcamy to, co przyszło z sieci, na model bazy danych
            var newTask = new CloudTask
            {
                Name = taskDto.Name,
                IsCompleted = false // Domyślnie nowe zadanie nie jest gotowe
            };
            // 2. Zapis do bazy danych
            _context.Tasks.Add(newTask);
            await _context.SaveChangesAsync();
            // 3. Mapowanie Entity -> DTO (Zwrotka)
            // Zwracamy TaskReadDto, który zawiera już nadane przez bazę Id
            var readDto = new TaskReadDto
            {
                Id = newTask.Id,
                Name = newTask.Name,
                IsCompleted = newTask.IsCompleted
            };
            return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
        }

        // 4. Edytuj (UPDATE) - DODANA WALIDACJA
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] TaskUpdateDto taskUpdateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound(new { message = "Nie znaleziono zadania do zaktualizowania." });
            }

            // Mapowanie: DTO -> Entity
            task.Name = taskUpdateDto.Name;
            task.IsCompleted = taskUpdateDto.IsCompleted;

            _context.Entry(task).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaskExists(id))
                {
                    return NotFound(new { message = "Nie można zaktualizować. Zadanie już nie istnieje." });
                }
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Błąd podczas aktualizacji.", details = ex.Message });
            }

            return NoContent(); 
        }

        // 5. Usuń (DELETE)
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound(new { message = "Nie znaleziono zadania do usunięcia." });
            }

            try
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Błąd podczas usuwania.", details = ex.Message });
            }
        }

        private bool TaskExists(int id)
        {
            return _context.Tasks.Any(e => e.Id == id);
        }
    } // End of Class
} // End of Namespace