using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Models.Entities;
using personapi_dotnet.Models.ViewModels;

namespace personapi_dotnet.Controllers
{
    public class PersonasController : Controller
    {
        private readonly ArqPerDbContext _context;
        public PersonasController(ArqPerDbContext context)
        {
            _context = context;
        }

        // GET: Personas
        public IActionResult Index()
        {
            var personas = _context.Personas.ToList();
            return View(personas);
        }

        // GET: Personas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Personas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PersonaViewModel model)
        {
            if (ModelState.IsValid)
            {
                var persona = new Persona
                {
                    Cc = model.Cc,
                    Nombre = model.Nombre,
                    Apellido = model.Apellido,
                    Genero = model.Genero,
                    Edad = model.Edad
                };

                _context.Personas.Add(persona);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Personas/Edit/5
        public IActionResult Edit(int id)
        {
            var persona = _context.Personas.FirstOrDefault(p => p.Cc == id);

            if (persona == null)
                return NotFound();

            var viewModel = new PersonaViewModel
            {
                Cc = persona.Cc,
                Nombre = persona.Nombre,
                Apellido = persona.Apellido,
                Genero = persona.Genero,
                Edad = persona.Edad
            };

            return View(viewModel);
        }

        // POST: Personas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, PersonaViewModel model)
        {
            if (id != model.Cc)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var persona = _context.Personas.FirstOrDefault(p => p.Cc == id);
                if (persona == null)
                    return NotFound();

                persona.Nombre = model.Nombre;
                persona.Apellido = model.Apellido;
                persona.Genero = model.Genero;
                persona.Edad = model.Edad;

                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Personas/Details/5
        public IActionResult Details(int id)
        {
            var persona = _context.Personas.FirstOrDefault(p => p.Cc == id);

            if (persona == null)
                return NotFound();

            return View(persona);
        }

        // GET: Personas/Delete/5
        public IActionResult Delete(int id)
        {
            var persona = _context.Personas.FirstOrDefault(p => p.Cc == id);

            if (persona == null)
                return NotFound();

            return View(persona);
        }

        // POST: Personas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var persona = _context.Personas.FirstOrDefault(p => p.Cc == id);

            if (persona != null)
            {
                _context.Personas.Remove(persona);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
