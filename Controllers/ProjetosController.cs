using Exo.WebApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Exo.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        private readonly ProjetoRepository _repo = new ProjetoRepository();

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_repo.Listar());
        }
    }
}

