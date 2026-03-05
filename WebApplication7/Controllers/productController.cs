using Day3.Models;
using Microsoft.AspNetCore.Mvc;
namespace HelloWorldIDE.Controllers
{
    public class ProductController : Controller
    {
        // Giả lập "cơ sở dữ liệu trong bộ nhớ"
        private static List<Product> _products = new List<Product>
{
new Product { Id = 1, Name = "Laptop", Price = 1500, Description ="Powerful laptop" },
new Product { Id = 2, Name = "Mouse", Price = 25, Description ="Wireless mouse" },
new Product { Id = 3, Name = "Keyboard", Price = 50, Description ="Mechanical keyboard" }
};
        public IActionResult Index()
        {
            return View(_products);
        }
        public IActionResult Details(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                product.Id = _products.Max(p => p.Id) + 1;
                _products.Add(product);
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product updatedProduct)
        {
            var product = _products.FirstOrDefault(p => p.Id ==
            updatedProduct.Id);
            if (product == null)
                return NotFound();
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;
            return RedirectToAction(nameof(Index));
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();
            return View(product);
        }
    }
   
}