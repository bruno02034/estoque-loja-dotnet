using EstoqueLoja.Domain.Interfaces;
using EstoqueLoja.Infrastructure.Data;
using EstoqueLoja.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EstoqueLoja.Infrastructure;

public static class InfrastructureModule
{
    // Registra DbContext (PostgreSQL), repositórios e Unit of Work como Scoped.
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
