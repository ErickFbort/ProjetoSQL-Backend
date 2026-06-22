using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProcessosApi.Models;

[Table("processos_aereos")]
public class ProcessoAereo
{
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("numero_processo")]
    public string NumeroProcesso { get; set; } = string.Empty;

    [Required]
    [Column("tipo_processo")]
    public string TipoProcesso { get; set; } = string.Empty;

    [Column("empresa_id")]
    public int EmpresaId { get; set; }

    [Column("responsavel_id")]
    public int ResponsavelId { get; set; }

    [Column("data_inicio")]
    public DateOnly DataInicio { get; set; }

    [Column("data_prevista")]
    public DateOnly? DataPrevista { get; set; }

    [Required]
    [Column("status")]
    public string Status { get; set; } = "Em Análise";

    [Column("observacoes")]
    public string? Observacoes { get; set; }

    [Column("data_criacao")]
    public DateTime? DataCriacao { get; set; }

    [Column("data_atualizacao")]
    public DateTime? DataAtualizacao { get; set; }

    // Navegação
    public Empresa? Empresa { get; set; }
    public Responsavel? Responsavel { get; set; }
}
