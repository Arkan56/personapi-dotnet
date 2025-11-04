using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Models.Entities;
using personapi_dotnet.Models.ViewModels;

namespace personapi_dotnet.Controllers
{
    public class EstudiosController : Controller
    {
        private readonly ArqPerDbContext _context;

        public EstudiosController(ArqPerDbContext context)
        {
            _context = context;
        }

        // GET: Estudios
        public async Task<IActionResult> Index()
        {
            var estudios = _context.Estudios
                .Include(e => e.CcPerNavigation)
                .Include(e => e.IdProfNavigation);

            return View(await estudios.ToListAsync());
        }

        // GET: Estudios/Details
        public async Task<IActionResult> Details(int idProf, int ccPer)
        {
            var estudio = await _context.Estudios
                .Include(e => e.CcPerNavigation)
                .Include(e => e.IdProfNavigation)
                .FirstOrDefaultAsync(e => e.IdProf == idProf && e.CcPer == ccPer);

            if (estudio == null)
                return NotFound();

            return View(estudio);
        }

        // GET: Estudios/Create
        public IActionResult Create()
        {
            ViewData["IdProf"] = new SelectList(_context.Profesions, "Id", "Nom");
            ViewData["CcPer"] = new SelectList(_context.Personas, "Cc", "Nombre");
            return View();
        }

        // POST: Estudios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EstudioViewModel model)
        {
            if (ModelState.IsValid)
            {
                var estudio = new Estudio
                {
                    IdProf = model.IdProf,
                    CcPer = model.CcPer,
                    Fecha = model.Fecha,
                    Univer = model.Univer
                };

                _context.Estudios.Add(estudio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdProf"] = new SelectList(_context.Profesions, "Id", "Nom", model.IdProf);
            ViewData["CcPer"] = new SelectList(_context.Personas, "Cc", "Nombre", model.CcPer);
            return View(model);
        }

        // GET: Estudios/Edit
        public async Task<IActionResult> Edit(int idProf, int ccPer)
        {
            var estudio = await _context.Estudios.FindAsync(idProf, ccPer);
            if (estudio == null)
                return NotFound();

            var model = new EstudioViewModel
            {
                IdProf = estudio.IdProf,
                CcPer = estudio.CcPer,
                Fecha = estudio.Fecha,
                Univer = estudio.Univer
            };

            ViewData["IdProf"] = new SelectList(_context.Profesions, "Id", "Nom", model.IdProf);
            ViewData["CcPer"] = new SelectList(_context.Personas, "Cc", "Nombre", model.CcPer);

            return View(model);
        }

        // POST: Estudios/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int idProf, int ccPer, EstudioViewModel model)
        {
            if (idProf != model.IdProf || ccPer != model.CcPer)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var estudio = await _context.Estudios.FindAsync(idProf, ccPer);
                if (estudio == null)
                    return NotFound();

                estudio.Fecha = model.Fecha;
                estudio.Univer = model.Univer;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdProf"] = new SelectList(_context.Profesions, "Id", "Nom", model.IdProf);
            ViewData["CcPer"] = new SelectList(_context.Personas, "Cc", "Nombre", model.CcPer);
            return View(model);
        }

        // GET: Estudios/Delete
        public async Task<IActionResult> Delete(int idProf, int ccPer)
        {
            var estudio = await _context.Estudios
                .Include(e => e.CcPerNavigation)
                .Include(e => e.IdProfNavigation)
                .FirstOrDefaultAsync(e => e.IdProf == idProf && e.CcPer == ccPer);

            if (estudio == null)
                return NotFound();

            return View(estudio);
        }

        // POST: Estudios/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int idProf, int ccPer)
        {
            var estudio = await _context.Estudios.FindAsync(idProf, ccPer);
            if (estudio != null)
            {
                _context.Estudios.Remove(estudio);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
