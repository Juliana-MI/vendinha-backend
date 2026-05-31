using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace VendinhaBackend.Models;

[Table("clientes")]
public class Cliente
{
	[Key]
	public int Id { get; set; }

	[Required]
	[StringLength(150)]
	[Column("nome_completo")] // <--- Adicione este mapeamento
	public string NomeCompleto { get; set; } = string.Empty;

	[Required]
	[StringLength(11)]
	[Column("cpf")]
	public string Cpf { get; set; } = string.Empty;

	[Required]
	[Column("data_nascimento")] // <--- Adicione este mapeamento
	public DateTime DataNascimento { get; set; }

	[StringLength(100)]
	[Column("email")]
	public string? Email { get; set; }

	[StringLength(20)]
	[Column("celular")]
	public string? Celular { get; set; }

	[StringLength(20)]
	[Column("genero")]
	public string? Genero { get; set; }

	[Column("observacao")]
	public string? Observacao { get; set; }

	[NotMapped]
	public int Idade
	{
		get
		{
			var hoje = DateTime.Today;
			var idade = hoje.Year - DataNascimento.Year;
			if (DataNascimento.Date > hoje.AddYears(-idade)) idade--; // <--- Correção: mudei "idades--" para "idade--" para evitar erro de compilação
			return idade;
		}
	}

	public ICollection<Divida> Dividas { get; set; } = new List<Divida>();
}