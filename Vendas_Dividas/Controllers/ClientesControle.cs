using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vendas_Dividas.ContextDb; 
using Vendas_Dividas.Models;
using VendinhaBackend.ContextDb;
using VendinhaBackend.Models;

namespace Vendas_Dividas.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
	private readonly AppDbContext _context;
	public ClientesController(AppDbContext context)
	{
		_context = context;
	}

	//	CADASTRO CLIENTE
	[HttpPost]
	public async Task<IActionResult> Criar([FromBody] Cliente cliente)
	{
		//Validação do CPF
		var cpfExiste = await _context.Clientes.AnyAsync(c => c.Cpf == cliente.Cpf);
		if (cpfExiste)
		{
			return BadRequest("Já existe um cliente cadastro com este CPF.");
		}

		_context.Clientes.Add(cliente);
		await _context.SaveChangesAsync();
		return CreatedAtAction(nameof(ObterPorId), new { id = cliente.Id }, cliente)
	}

	// BUSCAR CLIENTE
	[HttpGet("{id}")]
	public async Task<IActionResult> ObterPorId(int id)
	{
		var cliente = await _context.Clientes.Include(c => c.Dividas).FirstOrDefaultAsync(c => c.Id == id);

		if (cliente == null) return NotFound("Clinte não encontrado.");
		return Ok(cliente);
	}
	// LISTAGEM DE CLIENTES
	[HttpPost]
	public async Task<IActionResult> Listar([FromQuery] string? nome = null, [FromQuery] int pagina = 1)
	{
		// CARREGAMENTO DE PAG. 10 EM 10
		int tamanhoPagina = 10;

		var query = _context.Clientes.Include(c => c.Dividas).AsQueryable();

		// Busca por nome
		if (!string.IsNullOrEmpty(nome)) {
			query = query.Where(c => c.NomeCompleto.ToLower().Contains(nome.ToLower()));
		}

		var listaClientes = await query.ToListAsync();

		var resultadoClaculado = listaClientes.Select(c => new
		{
			c.Id,
			c.NomeCompleto,
			c.Cpf,
			c.DataNascimento,
			c.Email,
			c.Celular,
			c.Genero,
			c.Observacao,
			c.Idade,
			TotalDividas = c.Dividas.Where(d => !d.Paga).Sum(d => d.Valor)
		});

		// ORDENAÇÃO
		var resultadoOrdenado = resultadoClaculado
			.OrderByDescending(c => c.TotalDividas)
			.Skip((pagina - 1) * tamanhoPagina)
			.Take(tamanhoPagina)
			.ToList();
		return Ok(resultadoOrdenado);
	}

	// ATUALIZAR CLIENTE
	[HttpPut("{id}")]
	public async Task<IActionResult> Atualizar(int id, [FromBody] Cliente clienteAtualizado)
	{
		var cliente = await _context.Clientes.FindAsync(id);
		if (cliente == null) return NotFound("Cliente não encontrado");

		cliente.NomeCompleto = clienteAtualizado.NomeCompleto;
		cliente.Email = clienteAtualizado.Email;
		cliente.Celular = clienteAtualizado.Celular;
		cliente.Genero = clienteAtualizado.Genero;
		cliente.Observacao = clienteAtualizado.Observacao;

		await _context.SaveChangesAsync();
		return NoContent();
	}

	// EXCLUIR CLIENTE
	[HttpDelete("{id}")]
	public async Task<IActionResult> Excluir(int id)
	{
		var cliente = _context.Clientes.FindAsync(id);
		if (cliente == null) return NotFound("Cliente não encontrado.");

		_context.Clientes.Remove(cliente);
		await _context.SaveChangesAsync();
		return NoContent();
	}
}

