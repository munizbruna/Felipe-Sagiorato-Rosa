using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EstoqueMaterialC.Api.Data;
using EstoqueMaterialC.Api.Models;

namespace EstoqueMaterialC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimentacaoEstoquesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MovimentacaoEstoquesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/MovimentacaoEstoques
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovimentacaoEstoque>>> GetMovimentacaoEstoques()
        {
            return await _context.MovimentacaoEstoques.ToListAsync();
        }

        // GET: api/MovimentacaoEstoques/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MovimentacaoEstoque>> GetMovimentacaoEstoque(int id)
        {
            var movimentacaoEstoque = await _context.MovimentacaoEstoques.FindAsync(id);

            if (movimentacaoEstoque == null)
            {
                return NotFound();
            }

            return movimentacaoEstoque;
        }

        // PUT: api/MovimentacaoEstoques/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovimentacaoEstoque(int id, MovimentacaoEstoque movimentacaoEstoque)
        {
            if (id != movimentacaoEstoque.Id)
            {
                return BadRequest();
            }

            _context.Entry(movimentacaoEstoque).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovimentacaoEstoqueExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/MovimentacaoEstoques
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MovimentacaoEstoque>> PostMovimentacaoEstoque(MovimentacaoEstoque movimentacaoEstoque)
        {
            _context.MovimentacaoEstoques.Add(movimentacaoEstoque);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMovimentacaoEstoque", new { id = movimentacaoEstoque.Id }, movimentacaoEstoque);
        }

        // DELETE: api/MovimentacaoEstoques/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovimentacaoEstoque(int id)
        {
            var movimentacaoEstoque = await _context.MovimentacaoEstoques.FindAsync(id);
            if (movimentacaoEstoque == null)
            {
                return NotFound();
            }

            _context.MovimentacaoEstoques.Remove(movimentacaoEstoque);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MovimentacaoEstoqueExists(int id)
        {
            return _context.MovimentacaoEstoques.Any(e => e.Id == id);
        }
    }
}
