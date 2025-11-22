using Exo.WebApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

// Inicializa o banco de dados com os dados iniciais
InicializarBanco.CriarBancoComDados();

app.UseRouting();

app.MapControllers();

app.Run();
