

using Microsoft.AspNetCore.Mvc;

namespace project_Apl.Controllers
{

    [Route(template: "api/[Controller]")]
    [ApiController]
    public class ProductsController :ControllerBase
    {

        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(value: new List<int>());

        }
        [HttpGet(template:"{id}")]
        public IActionResult GetProductsById(int id)
        {
            return Ok(value: new List<int>());

        }
        [HttpGet]
        public IActionResult CreatetProduct()
        {
            return Ok();

        }
    }
}
