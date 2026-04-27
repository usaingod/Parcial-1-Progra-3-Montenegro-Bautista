using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Parcial1Montenegro.Data;
using Parcial1Montenegro.Models;

namespace Parcial1Montenegro.Controllers
{
    public class ProductosController : Controller
    {
        private readonly AppDbContext _context;
        public ProductosController(AppDbContext context)
        {
            _context = context;
        }
        // GET: ProductosController
        public ActionResult Index()
        {
            var productos = _context.Productos
            .OrderBy(p => p.Nombre)
            .ToList();

            ViewBag.Total = productos.Count;
            ViewBag.Favoritos = productos.Count(p => p.Favorito);

            return View(productos);
        }

        // GET: ProductosController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProductosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Producto producto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Productos.Add(producto);
                    _context.SaveChanges();

                    return RedirectToAction(nameof(Index));
                }

                return View(producto);
            }
            catch
            {
                return View(producto);
            }
        }

        // GET: ProductosController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ProductosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductosController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ProductosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
