using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConsultorioDental.Data;
using ConsultorioDental.Models;
using System.Text;

namespace ConsultorioDental.Controllers
{
    public class PacientesController : Controller
    {
        private readonly ConsultorioDentalContext _context;

        public PacientesController(ConsultorioDentalContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pacientes = await _context.Pacientes.ToListAsync();
            return View(pacientes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string Nombre, string Apellido, string Telefono, string Email)
        {
            try
            {
                
                var pacienteConEmail = await _context.Pacientes
                    .FirstOrDefaultAsync(p => p.Email.ToLower() == Email.ToLower());

                if (pacienteConEmail != null)
                {
                    TempData["Error"] = $"Ya existe un paciente con el email '{Email}'. Por favor use otro email.";
                    return View();
                }

              
                var pacienteDuplicado = await _context.Pacientes
                    .FirstOrDefaultAsync(p =>
                        p.Nombre.ToLower() == Nombre.ToLower() &&
                        p.Apellido.ToLower() == Apellido.ToLower() &&
                        p.Telefono == Telefono);

                if (pacienteDuplicado != null)
                {
                    TempData["Error"] = $"Ya existe un paciente con el nombre '{Nombre} {Apellido}' y teléfono '{Telefono}'. ¿Es la misma persona?";
                    return View();
                }

                var paciente = new Paciente
                {
                    Nombre = Nombre,
                    Apellido = Apellido,
                    Telefono = Telefono,
                    Email = Email
                };

                _context.Pacientes.Add(paciente);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Paciente creado exitosamente";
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

                var paciente = await _context.Pacientes.FindAsync(id);

                if (paciente == null)
                {
                    TempData["Error"] = "El paciente no existe o ya fue eliminado";
                    return RedirectToAction("Index");
                }

                return View(paciente);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar paciente: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int PacienteID, string Nombre, string Apellido, string Telefono, string Email)
        {
            try
            {
                var paciente = await _context.Pacientes.FindAsync(PacienteID);
                if (paciente == null) return NotFound();

                paciente.Nombre = Nombre;
                paciente.Apellido = Apellido;
                paciente.Telefono = Telefono;
                paciente.Email = Email;

                _context.Update(paciente);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Paciente actualizado exitosamente";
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
                var paciente = await _context.Pacientes
                    .Include(p => p.Citas)
                    .FirstOrDefaultAsync(p => p.PacienteID == id);

                if (paciente == null)
                {
                    TempData["Error"] = "El paciente no existe o ya fue eliminado";
                    return RedirectToAction("Index");
                }

                return View(paciente);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar paciente: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var paciente = await _context.Pacientes
                    .Include(p => p.Citas)
                    .FirstOrDefaultAsync(p => p.PacienteID == id);

                if (paciente == null)
                {
                    TempData["Error"] = "El paciente no existe o ya fue eliminado";
                    return RedirectToAction("Index");
                }

                if (paciente.Citas?.Any() == true)
                {
                    TempData["Error"] = "No se puede eliminar porque tiene citas asociadas";
                    return RedirectToAction("Index");
                }

                _context.Pacientes.Remove(paciente);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Paciente eliminado exitosamente";

                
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
            var pacientes = await _context.Pacientes.ToListAsync();
            var csv = new StringBuilder();

          
            csv.AppendLine("PacienteID;Nombre;Apellido;Telefono;Email");

            foreach (var p in pacientes)
            {
                csv.AppendLine($"{p.PacienteID};{p.Nombre};{p.Apellido};{p.Telefono};{p.Email}");
            }

          
            var bomBytes = Encoding.UTF8.GetPreamble();
            var csvBytes = Encoding.UTF8.GetBytes(csv.ToString());
            var finalBytes = bomBytes.Concat(csvBytes).ToArray();

            return File(finalBytes, "text/csv", "Pacientes.csv");
        }
    }
}