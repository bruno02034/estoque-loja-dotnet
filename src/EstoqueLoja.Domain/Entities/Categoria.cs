namespace EstoqueLoja.Domain.Entities;

// Entidade Pai (1): uma Categoria possui vários Produtos.
public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataCadastro { get; set; }

    // Propriedade de navegação (lado "N" do relacionamento)
    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
