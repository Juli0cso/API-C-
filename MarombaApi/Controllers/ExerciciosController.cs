using MarombaApi.Data;
using MarombaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MarombaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")] 
    public class ExerciciosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExerciciosController(AppDbContext context)
        {
            _context = context; 
        }

        /// <summary>
        /// Adiciona um novo exercício à ficha.
        /// </summary>
        /// <remarks>
        /// Exemplo de requisição:
        ///
        ///     POST /api/exercicios
        ///     {
        ///        "nome": "Supino Inclinado",
        ///        "grupoMuscular": "Peito",
        ///        "series": 4,
        ///        "repeticoes": "10-12",
        ///        "descansoSegundos": 60
        ///     }
        ///
        /// </remarks>
        /// <param name="exercicio">O objeto do exercício a ser criado.</param>
        /// <response code="201">Retorna o exercício recém-criado com seu ID.</response>
        /// <response code="400">Se os dados de entrada forem inválidos.</response>
        /// <response code="409">Se já existir um exercício com este nome.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Exercicio), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateExercicio([FromBody] Exercicio exercicio)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }
            
            try
            {
                await _context.Exercicios.AddAsync(exercicio);
                await _context.SaveChangesAsync();
                
                return CreatedAtAction(nameof(GetExercicioById), new { id = exercicio.Id }, exercicio);
            }
            catch (DbUpdateException) 
            {
                return Conflict(new { message = "Erro: Já existe um exercício com esse nome." });
            }
        }

        /// <summary>
        /// Lista todos os exercícios cadastrados.
        /// </summary>
        /// <response code="200">Retorna a lista completa de exercícios.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Exercicio>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetExercicios()
        {
            var exercicios = await _context.Exercicios.ToListAsync();
            return Ok(exercicios); 
        }

        /// <summary>
        /// Busca um exercício específico pelo seu ID.
        /// </summary>
        /// <param name="id">O ID do exercício a ser buscado.</param>
        /// <response code="200">Retorna o exercício encontrado.</response>
        /// <response code="404">Exercício não encontrado.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Exercicio), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetExercicioById(int id)
        {
            var exercicio = await _context.Exercicios.FindAsync(id);

            if (exercicio == null)
            {
                return NotFound(new { message = "Exercício não encontrado." }); 
            }

            return Ok(exercicio); 
        }

        /// <summary>
        /// Atualiza um exercício existente (requer o objeto completo).
        /// </summary>
        /// <param name="id">O ID do exercício a ser atualizado.</param>
        /// <param name="exercicioAtualizado">O objeto do exercício com os dados atualizados.</param>
        /// <response code="204">Atualização bem-sucedida.</response>
        /// <response code="400">IDs não conferem ou dados inválidos.</response>
        /// <response code="404">Exercício não encontrado.</response>
        /// <response code="409">Conflito ao tentar atualizar (ex: nome duplicado).</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateExercicio(int id, [FromBody] Exercicio exercicioAtualizado)
        {
            if (id != exercicioAtualizado.Id)
            {
                return BadRequest(new { message = "IDs não conferem." }); 
            }

            if (!ModelState.IsValid)
            {
                return UnprocessableEntity(ModelState);
            }

            _context.Entry(exercicioAtualizado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Exercicios.Any(e => e.Id == id))
                {
                    return NotFound(new { message = "Exercício não encontrado para atualizar." }); 
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException) 
            {
                return Conflict(new { message = "Erro: Já existe um exercício com esse nome." }); 
            }

            return NoContent(); 
        }

        /// <summary>
        /// Deleta um exercício da ficha.
        /// </summary>
        /// <param name="id">O ID do exercício a ser deletado.</param>
        /// <response code="204">Deleção bem-sucedida.</response>
        /// <response code="404">Exercício não encontrado.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteExercicio(int id)
        {
            var exercicio = await _context.Exercicios.FindAsync(id);
            if (exercicio == null)
            {
                return NotFound(new { message = "Exercício não encontrado para deletar." }); 
            }

            _context.Exercicios.Remove(exercicio);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }
    }
}