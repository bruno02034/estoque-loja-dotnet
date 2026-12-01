using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EstoqueLoja.Web.ViewModels;

// Usada nos formulários de Cadastrar/Editar/Excluir Produto
public class ProdutoViewModel
{
    public int Id { get; set; }

    [Display(Name = "Nome")]
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Preço (R$)")]
    [Required(ErrorMessage = "O preço é obrigatório.")]
    [Range(0.01, 1000000, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal? Preco { get; set; }

    [Display(Name = "Quantidade em estoque")]
    [Required(ErrorMessage = "A quantidade é obrigatória.")]
    [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
    public int? Quantidade { get; set; }

    [Display(Name = "Categoria")]
    [Required(ErrorMessage = "Selecione uma categoria.")]
    public int? CategoriaId { get; set; }

    [Display(Name = "Categoria")]
    public string CategoriaNome { get; set; } = string.Empty;

    // Opções do <select> de categorias (não é enviada pelo formulário)
    [ValidateNever]
    public SelectList? Categorias { get; set; }
}
