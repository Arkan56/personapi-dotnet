using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Models.Entities;
using personapi_dotnet.Models.ViewModels;

namespace personapi_dotnet.Controllers
{
    public class TelefonosController : Controller
    {
        private readonly ArqPerDbContext _context;

        public TelefonosController(ArqPerDbContext context)
        {
            _context = context;
        }

        // GET: Telefonos
        public async Task<IActionResult> Index()
        {
            var telefonos = _context.Telefonos.Include(t => t.DuenioNavigation);
            return View(await telefonos.ToListAsync());
        }

        // GET: Telefonos/Details/12345
        public async Task<IActionResult> Details(string id)
        {
            var telefono = await _context.Telefonos
                .Include(t => t.DuenioNavigation)
                .FirstOrDefaultAsync(t => t.Num == id);

            if (telefono == null)
                return NotFound();

            return View(telefono);
        }

        // GET: Telefonos/Create
        public IActionResult Create()
        {
            ViewData["Duenio"] = new SelectList(_context.Personas, "Cc", "Nombre");
            return View();
        }

        // POST: Telefonos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TelefonoViewModel model)
        {
            if (ModelState.IsValid)
            {
                var telefono = new Telefono
                {
                    Num = model.Num,
                    Oper = model.Oper,
                    Duenio = model.Duenio
                };

                _context.Telefonos.Add(telefono);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Duenio"] = new SelectList(_context.Personas, "Cc", "Nombre", model.Duenio);
            return View(model);
        }

        // GET: Telefonos/Edit/12345
        public async Task<IActionResult> Edit(string id)
        {
            var telefono = await _context.Telefonos.FindAsync(id);
            if (telefono == null)
                return NotFound();

            var viewModel = new TelefonoViewModel
            {
                Num = telefono.Num,
                Oper = telefono.Oper,
                Duenio = telefono.Duenio
            };

            ViewData["Duenio"] = new SelectList(_context.Personas, "Cc", "Nombre", telefono.Duenio);
            return View(viewModel);
        }

        // POST: Telefonos/Edit/12345
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, TelefonoViewModel model)
        {
            if (id != model.Num)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var telefono = await _context.Telefonos.FindAsync(id);
                if (telefono == null)
                    return NotFound();

                telefono.Oper = model.Oper;
                telefono.Duenio = model.Duenio;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Duenio"] = new SelectList(_context.Personas, "Cc", "Nombre", model.Duenio);
            return View(model);
        }

        // GET: Telefonos/Delete/12345
        public async Task<IActionResult> Delete(string id)
        {
            var telefono = await _context.Telefonos
                .Include(t => t.DuenioNavigation)
                .FirstOrDefaultAsync(t => t.Num == id);

            if (telefono == null)
                return NotFound();

            return View(telefono);
        }

        // POST: Telefonos/Delete/12345
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var telefono = await _context.Telefonos.FindAsync(id);
            if (telefono != null)
            {
                _context.Telefonos.Remove(telefono);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
