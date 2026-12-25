using DemoApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Controllers
{
    [Route("Test")]
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetProducts()
        {

            var products = new List<Product>() {
                new Product{Id= 10 , Name= "Mac Book Pro M2"},
                new Product { Id= 11 , Name = "Iphone 18 Pro Max 256G"}
            };
            return Json(products);
        }


        [HttpGet]
        public IActionResult GetProductById(int Id)
        {
            if (Id < 0)
            {
                return BadRequest();
            }
            else if (Id == 0)
            {
                return RedirectToAction(nameof(Index));
            }
            else if (Id < 10)
            {
                return NotFound();
            }
            else
            {
                return Json(new Product { Id = Id, Name = "Mac Book Pro M2" });
            }
        }

        [HttpGet]
        public IActionResult RedirectAction()
        {
            return Redirect("https://docs.flutter.dev/install/archive");
        }

        [HttpGet]
        public IActionResult FileAction()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes("wwwroot/Files/sample.pdf");
            return File(fileBytes, "application/pdf", "sample.pdf");
        }



        [HttpGet("json")]
        public IActionResult JsonAction()
        {
            return Json("Hello From Json Action");
        }

        [HttpGet("ProductCode/{Code:int}")]
        public IActionResult GetProductByCode(int Code)
        {
            return Json(new Product({ Id = Code, Name = "Product01" });
        }
        [HttpGet]
        public IActionResult Search(ProductsFilter filter)
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetById([FromQuery] int id, [FromQuery(Name = "id2")] int otherId) 
        {
            return Json(new {source="Query",id , otherId});
        }

    }
}
