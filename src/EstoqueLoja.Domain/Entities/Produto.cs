namespace EstoqueLoja.Domain.Entities;

// Entidade Filha (N): cada Produto pertence a uma única Categoria.
public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }

    // Chave estrangeira + navegação para a Categoria
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}
