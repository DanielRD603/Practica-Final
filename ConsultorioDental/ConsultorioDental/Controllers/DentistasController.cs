
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConsultorioDental.Data;
using ConsultorioDental.Models;
using System.Text;

namespace ConsultorioDental.Controllers
{
    public class DentistasController : Controller
    {
        private readonly ConsultorioDentalContext _context;

        public DentistasController(ConsultorioDentalContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dentistas = await _context.Dentistas.ToListAsync();
            return View(dentistas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string Nombre, string Apellido, string Especialidad, string Telefono)
        {
            try
            {
 
                var dentistaExistente = await _context.Dentistas
                    .FirstOrDefaultAsync(d =>
                        d.Nombre == Nombre &&
                        d.Apellido == Apellido &&
                        d.Telefono == Telefono);

                if (dentistaExistente != null)
                {
                    TempData["Error"] = "Ya existe un dentista con el mismo nombre, apellido y teléfono";
                    return View();
                }

                var dentista = new Dentista
                {
                    Nombre = Nombre,
                    Apellido = Apellido,
                    Especialidad = Especialidad,
                    Telefono = Telefono
                };

                _context.Dentistas.Add(dentista);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Dentista creado exitosamente";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "ID no proporcionado";
                return RedirectToAction("Index");
            }

            try
            {
                Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                Response.Headers["Pragma"] = "no-cache";
                Response.Headers["Expires"] = "0";

                var dentista = await _context.Dentistas.FindAsync(id);

                if (dentista == null)
                {
                    TempData["Error"] = "El dentista no existe o ya fue eliminado";
                    return RedirectToAction("Index");
                }

                return View(dentista);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar dentista: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int DentistaID, string Nombre, string Apellido, string Especialidad, string Telefono)
        {
            try
            {
                var dentista = await _context.Dentistas.FindAsync(DentistaID);
                if (dentista == null) return NotFound();


                var dentistaExistente = await _context.Dentistas
                    .FirstOrDefaultAsync(d =>
                        d.DentistaID != DentistaID &&
                        d.Nombre == Nombre &&
                        d.Apellido == Apellido &&
                        d.Telefono == Telefono);

                if (dentistaExistente != null)
                {
                    TempData["Error"] = "Ya existe otro dentista con el mismo nombre, apellido y teléfono";
                    return View(dentista);
                }

                dentista.Nombre = Nombre;
                dentista.Apellido = Apellido;
                dentista.Especialidad = Especialidad;
                dentista.Telefono = Telefono;

                _context.Update(dentista);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Dentista actualizado exitosamente";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "ID no proporcionado";
                return RedirectToAction("Index");
            }

            try
            {
                var dentista = await _context.Dentistas
                    .Include(d => d.Citas)
                    .FirstOrDefaultAsync(d => d.DentistaID == id);

                if (dentista == null)
                {
                    TempData["Error"] = "El dentista no existe o ya fue eliminado";
                    return RedirectToAction("Index");
                }

                return View(dentista);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar dentista: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var dentista = await _context.Dentistas
                    .Include(d => d.Citas)
                    .FirstOrDefaultAsync(d => d.DentistaID == id);

                if (dentista == null)
                {
                    TempData["Error"] = "El dentista no existe o ya fue eliminado";
                    return RedirectToAction("Index");
                }

                if (dentista.Citas?.Any() == true)
                {
                    TempData["Error"] = "No se puede eliminar porque tiene citas asociadas";
                    return RedirectToAction("Index");
                }

                _context.Dentistas.Remove(dentista);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Dentista eliminado exitosamente";

                Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                Response.Headers["Pragma"] = "no-cache";
                Response.Headers["Expires"] = "0";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> ExportarCSV()
        {
            var dentistas = await _context.Dentistas.ToListAsync();
            var csv = new StringBuilder();

            csv.AppendLine("DentistaID;Nombre;Apellido;Especialidad;Telefono");

            foreach (var d in dentistas)
            {
                csv.AppendLine($"{d.DentistaID};{d.Nombre};{d.Apellido};{d.Especialidad};{d.Telefono}");
            }

            var bomBytes = Encoding.UTF8.GetPreamble();
            var csvBytes = Encoding.UTF8.GetBytes(csv.ToString());
            var finalBytes = bomBytes.Concat(csvBytes).ToArray();

            return File(finalBytes, "text/csv", "Dentistas.csv");
        }
    }
}