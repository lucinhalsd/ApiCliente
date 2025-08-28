
using ApiClientes.Data;
using ApiClientes.Models;
using ApiClientes.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static ApiClientes.Services.ValidacaoCpfResponse;


namespace ApiClientes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ClienteService _clienteService;

        public ClientesController(AppDbContext context, ClienteService clienteService)
        {
            _context = context;
            _clienteService = clienteService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClienteById(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        [HttpGet]
        public async Task<ActionResult> GetAllClientes()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return Ok(clientes) ;
        }

        [HttpPost]
       public async Task<IActionResult> CreateCliente([FromBody] Cliente cliente)
        {
            if (!await _clienteService.ValidarCpfAsync(cliente.Cpf))
                return BadRequest("CPF inválido.");
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetClienteById), new { id = cliente.Id }, cliente);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCliente(int id, [FromBody] Cliente cliente)
        {
            if (id != cliente.Id)
                return BadRequest("ID do cliente não corresponde.");
            if (!await _clienteService.ValidarCpfAsync(cliente.Cpf))
                return BadRequest("CPF inválido.");
            _context.Entry(cliente).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Clientes.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
                return NotFound();
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
