using Exo.WebApi.Contexts;
using Exo.WebApi.Models;

namespace Exo.WebApi
{
    public static class InicializarBanco
    {
        public static void CriarBancoComDados()
        {
            using (var context = new ExoContext())
            {
                // Cria o banco se não existir
                context.Database.EnsureCreated();

                // Verifica se já tem dados
                if (!context.Projetos.Any())
                {
                    // Insere os projetos
                    context.Projetos.AddRange(
                        new Projeto
                        {
                            NomeDoProjeto = "Projeto A - Obras BR",
                            Area = "Construção Civil",
                            Status = true
                        },
                        new Projeto
                        {
                            NomeDoProjeto = "Projeto B - SENAI Fest",
                            Area = "Eventos",
                            Status = false
                        },
                        new Projeto
                        {
                            NomeDoProjeto = "Projeto C - Hackathon Fest",
                            Area = "Eventos",
                            Status = true
                        }
                    );

                    context.SaveChanges();
                }
            }
        }
    }
}

