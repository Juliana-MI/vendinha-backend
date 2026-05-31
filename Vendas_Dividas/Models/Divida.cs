using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VendinhaBackend.Models;

[Table("dividas")]
public class Divida
{
	[Key]
	public int Id { get; set; }

	[Required]
	[Column("cliente_id")] 
	public int ClienteId { get; set; }

	[ForeignKey("ClienteId")]
	public Cliente? Cliente { get; set; }

	[Required]
	[Column("valor", TypeName = "decimal(10,2)")]
	public decimal Valor { get; set; }

	[Required]
	[Column("paga")]
	public bool Paga { get; set; } = false;

	[Required]
	[Column("data_criacao")] 
	public DateTime DataCriacao { get; set; } = DateTime.Now;

	[Column("data_pagamento")] 
	public DateTime? DataPagamento { get; set; }
}