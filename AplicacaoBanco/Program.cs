using AplicacaoBanco.Repository;
using AplicacaoBanco.Repository.Contract;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
// cria o builder da aplicação (configuração inicial)


// Add services to the container.
builder.Services.AddControllersWithViews();
// adiciona suporte a MVC (Controllers + Views)

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
// injeta dependência:
// sempre que pedir IUsuarioRepository ? entrega UsuarioRepository
// Scoped = uma instância por requisição


var app = builder.Build();
// constrói a aplicação com tudo configurado


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // trata erros em produção (não mostra detalhes sensíveis)
}

app.UseStaticFiles();
// permite usar arquivos estáticos (css, js, imagens)

app.UseRouting();
// habilita o sistema de rotas

app.UseAuthorization();
// ativa autorização (login/permissões)

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// define rota padrão:
// ex: /Usuario/Index/1

app.Run();
// inicia a aplicação