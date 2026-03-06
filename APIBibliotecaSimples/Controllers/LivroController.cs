using APIBibliotecaSimples.Data;
using APIBibliotecaSimples.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIBibliotecaSimples.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivroController : Controller
    {
        private readonly AppDbContext context;

        public LivroController(AppDbContext _context)
        {
            this.context = _context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var livros = await context.Livros.ToListAsync();

            return Ok(livros);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LivroModel livro)
        {
            if (livro.Nome.Equals("") || livro.Nome == null)
            {
                return BadRequest("Livro precisa de nome para ser adicionado");
            }

            if(livro.Nome.Equals("") || livro.Descricao == null)
            {
                return BadRequest("Livro precisa de descrição para ser adicionado");
            }

            var buscar = await context.Livros.FirstOrDefaultAsync(i => i.Nome == livro.Nome);

            if (buscar != null)
            {
                return BadRequest("Livro ja inscrito");
            }

            await context.Livros.AddAsync(livro);
            await context.SaveChangesAsync();

            return Ok(livro);
        }

        [HttpGet("buscarPorNome")]
        public async Task<IActionResult> GetFromName(string nome)
        {
            var livro = await context.Livros.FirstOrDefaultAsync(i => i.Nome == nome);

            if (livro != null)
            {
                return BadRequest("Livro ja inscrito");
            }

            return Ok(livro);
        }

        [HttpDelete("deletarComNome")]
        public async Task<IActionResult> DeleteFromName(string nome)
        {
            var livro = await context.Livros.FirstOrDefaultAsync(l => l.Nome == nome);

            if(livro == null)
            {
                return BadRequest("Não existe livro com esse nome");
            }

            context.Livros.Remove(livro);
            await context.SaveChangesAsync();

            return Ok(livro);
        }

        [HttpPut("atualizarLivro")]
        public async Task<IActionResult> PutFromName(int id, [FromBody] LivroModel livro)
        {
            var l = await context.Livros.FindAsync(id);

            if (l == null)
            {
                return BadRequest("Livro não existe");
            }

            l.Nome = livro.Nome;
            l.Descricao = livro.Descricao;
            l.Ano = livro.Ano;
            l.Autor = livro.Autor;

            await context.SaveChangesAsync();
            return Ok(l);
        }
    }
}
