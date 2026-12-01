using System.ComponentModel.DataAnnotations;

namespace EstoqueLoja.Application.DTOs;

// Dados de entrada (POST/PUT) de um Produto
public class ProdutoRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    public decimal Preco { get; set; }

    public int Quantidade { get; set; }

    public int CategoriaId { get; set; }
}

// Dados de saída de um Produto (inclui o nome da Categoria)
public class ProdutoResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNome { get; set; } = string.Empty;
}
