using EstoqueLoja.Application.Interfaces;
using EstoqueLoja.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EstoqueLoja.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProdutoService, ProdutoService>();
        return services;
    }
}
