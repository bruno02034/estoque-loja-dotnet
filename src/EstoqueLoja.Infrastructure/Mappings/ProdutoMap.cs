using EstoqueLoja.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstoqueLoja.Infrastructure.Mappings;

public class ProdutoMap : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(p => p.Preco)
               .HasPrecision(10, 2);

        builder.Property(p => p.Quantidade)
               .IsRequired();

        // Relacionamento 1:N — Categoria (1) -> Produtos (N)
        // Restrict: o banco também impede excluir uma categoria com produtos.
        builder.HasOne(p => p.Categoria)
               .WithMany(c => c.Produtos)
               .HasForeignKey(p => p.CategoriaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
