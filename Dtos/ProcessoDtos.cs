namespace ProcessosApi.Dtos;

/// <summary>Dados de entrada para criar/atualizar um processo (vindos do front).</summary>
public class ProcessoInputDto
{
    public string NumeroProcesso { get; set; } = string.Empty;
    public string TipoProcesso { get; set; } = string.Empty;
    public int EmpresaId { get; set; }
    public int ResponsavelId { get; set; }
    public DateOnly DataInicio { get; set; }
    public DateOnly? DataPrevista { get; set; }
    public string Status { get; set; } = "Em Análise";
    public string? Observacoes { get; set; }
}

/// <summary>
/// Resposta de processo com os campos "achatados" das tabelas relacionadas,
/// mantendo o mesmo contrato JSON que a API PHP retornava (empresa_nome, etc.).
/// </summary>
public class ProcessoResponseDto
{
    public int Id { get; set; }
    public string NumeroProcesso { get; set; } = string.Empty;
    public string TipoProcesso { get; set; } = string.Empty;
    public int EmpresaId { get; set; }
    public int ResponsavelId { get; set; }
    public DateOnly DataInicio { get; set; }
    public DateOnly? DataPrevista { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacoes { get; set; }
    public DateTime? DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }

    public string? EmpresaNome { get; set; }
    public string? EmpresaCnpj { get; set; }
    public string? ResponsavelNome { get; set; }
    public string? ResponsavelCargo { get; set; }
}
