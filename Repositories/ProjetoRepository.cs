using Exo.WebApi.Contexts;
using Exo.WebApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace Exo.WebApi.Repositories
{
    public class ProjetoRepository
    {
        private readonly ExoContext _context = new ExoContext();
        
        public List<Projeto> Listar()
        {
            return _context.Projetos.ToList();
        }
    }
}

