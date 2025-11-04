using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DotNetCoreSqlDb.Models;
using System.Threading.Tasks;

namespace DotNetCoreSqlDb.Controllers
{
    public class ProductsController : Controller
    {
        private readonly MyDatabaseContext _context;

        public ProductsController(MyDatabaseContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }
    }
}

