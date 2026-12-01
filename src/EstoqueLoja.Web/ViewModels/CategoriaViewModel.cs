using System.ComponentModel.DataAnnotations;

namespace EstoqueLoja.Web.ViewModels;

// Usada nos formulários de Cadastrar/Editar/Excluir Categoria
public class CategoriaViewModel
{
    public int Id { get; set; }

    [Display(Name = "Nome")]
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Descrição")]
    [StringLength(250, ErrorMessage = "A descrição deve ter no máximo 250 caracteres.")]
    public string? Descricao { get; set; }

    [Display(Name = "Data de cadastro")]
    public DateTime DataCadastro { get; set; }

    [Display(Name = "Produtos")]
    public int QuantidadeProdutos { get; set; }
}
