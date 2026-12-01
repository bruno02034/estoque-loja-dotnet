using System.ComponentModel.DataAnnotations;

namespace EstoqueLoja.Application.DTOs;

// Dados de entrada (POST/PUT) de uma Categoria
public class CategoriaRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "A descrição deve ter no máximo 250 caracteres.")]
    public string? Descricao { get; set; }
}

// Dados de saída de uma Categoria
public class CategoriaResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataCadastro { get; set; }
    public int QuantidadeProdutos { get; set; }
}
