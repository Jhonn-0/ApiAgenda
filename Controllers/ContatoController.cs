using Microsoft.AspNetCore.Mvc;
using ESTUDOS.Entitys;
using ESTUDOS.Context;

namespace ESTUDOS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly AgendaContext _context;
        public ContatoController(AgendaContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(ContatoEntity contato)
        {
            _context.Add(contato);
            _context.SaveChanges();
            return Ok(contato);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var contato = _context.Contatos.Find(id);
            if (contato == null)
                return NotFound();
            return Ok(contato);
        }

        [HttpGet("nome/{nome}")]
public IActionResult GetByName(string nome)
{
    var contatos = _context.Contatos
        .Where(x => x.Nome.Contains(nome))
        .ToList();

    return Ok(contatos);
}

        [HttpPut("{id}")]
        public IActionResult Update(int id, ContatoEntity contato)
        {
            var contatoBanco = _context.Contatos.Find(id);

            if (contatoBanco == null)
                return NotFound();

            contatoBanco.Nome = contato.Nome;
            contatoBanco.Telefone = contato.Telefone;
            contatoBanco.Ativo = contato.Ativo;

            _context.Contatos.Update(contatoBanco);
            _context.SaveChanges();
            return Ok(contatoBanco);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var contatoBanco = _context.Contatos.Find(id);

            if (contatoBanco == null)
                return NotFound();

            _context.Contatos.Remove(contatoBanco);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
