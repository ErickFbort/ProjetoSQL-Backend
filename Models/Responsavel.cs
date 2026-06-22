using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProcessosApi.Models;

[Table("responsaveis")]
public class Responsavel
{
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Column("cargo")]
    public string? Cargo { get; set; }

    [Column("data_criacao")]
    public DateTime? DataCriacao { get; set; }

    public ICollection<ProcessoAereo> Processos { get; set; } = new List<ProcessoAereo>();
}
