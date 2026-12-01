namespace EstoqueLoja.Web.ViewModels;

// Resumo exibido na página inicial
public class PainelViewModel
{
    public int TotalCategorias { get; set; }
    public int TotalProdutos { get; set; }
    public int TotalItensEmEstoque { get; set; }
    public decimal ValorTotalEstoque { get; set; }
}
