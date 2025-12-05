using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ConsultorioDental.Data;
using ConsultorioDental.Models;
using System.Text;

namespace ConsultorioDental.Controllers
{
    public class CitasController : Controller
    {
        private readonly ConsultorioDentalContext _context;

        public CitasController(ConsultorioDentalContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var citas = await _context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Dentista)
                .Include(c => c.Motivo)
                .OrderBy(c => c.Fecha)
                .ThenBy(c => c.Hora)
                .ToListAsync();
            return View(citas);
        }

        public async Task<IActionResult> Create()
        {
            await CargarDropDownLists();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(int PacienteID, int DentistaID, int MotivoID, DateTime Fecha, TimeSpan Hora, int Duracion)
        {
            try
            {
                var fechaHoraCita = Fecha.Add(Hora);

             
                if (fechaHoraCita < DateTime.Now)
                {
                    TempData["Error"] = "No se puede crear una cita en el pasado";
                    await CargarDropDownLists();
                    return View();
                }

                
                var citaHoraFin = fechaHoraCita.AddMinutes(Duracion);

                var citasDentistaEnHorario = await _context.Citas
                    .Where(c => c.DentistaID == DentistaID && c.Fecha == Fecha)
                    .ToListAsync();

                foreach (var citaExistente in citasDentistaEnHorario)
                {
                    var inicioExistente = Fecha.Add(citaExistente.Hora);
                    var finExistente = inicioExistente.AddMinutes(citaExistente.Duracion);

                    
                    if ((fechaHoraCita >= inicioExistente && fechaHoraCita < finExistente) ||
                        (citaHoraFin > inicioExistente && citaHoraFin <= finExistente) ||
                        (fechaHoraCita <= inicioExistente && citaHoraFin >= finExistente))
                    {
                        TempData["Error"] = $"El dentista ya tiene una cita de {inicioExistente:HH:mm} a {finExistente:HH:mm}. Por favor elija otro horario.";
                        await CargarDropDownLists();
                        return View();
                    }
                }

                
                var citasPacienteEnHorario = await _context.Citas
                    .Where(c => c.PacienteID == PacienteID && c.Fecha == Fecha)
                    .ToListAsync();

                foreach (var citaExistente in citasPacienteEnHorario)
                {
                    var inicioExistente = Fecha.Add(citaExistente.Hora);
                    var finExistente = inicioExistente.AddMinutes(citaExistente.Duracion);

                    
                    if ((fechaHoraCita >= inicioExistente && fechaHoraCita < finExistente) ||
                        (citaHoraFin > inicioExistente && citaHoraFin <= finExistente) ||
                        (fechaHoraCita <= inicioExistente && citaHoraFin >= finExistente))
                    {
                        TempData["Error"] = $"El paciente ya tiene una cita de {inicioExistente:HH:mm} a {finExistente:HH:mm}. Por favor elija otro horario.";
                        await CargarDropDownLists();
                        return View();
                    }
                }

                var cita = new Cita
                {
                    PacienteID = PacienteID,
                    DentistaID = DentistaID,
                    MotivoID = MotivoID,
                    Fecha = Fecha,
                    Hora = Hora,
                    Duracion = Duracion
                };

                _context.Citas.Add(cita);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Cita creada exitosamente";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                await CargarDropDownLists();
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

                var cita = await _context.Citas.FindAsync(id);

                if (cita == null)
                {
                    TempData["Error"] = "La cita no existe o ya fue eliminada";
                    return RedirectToAction("Index");
                }

                await CargarDropDownLists(cita);
                return View(cita);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar cita: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int CitaID, int PacienteID, int DentistaID, int MotivoID, DateTime Fecha, TimeSpan Hora, int Duracion)
        {
            try
            {
                var cita = await _context.Citas.FindAsync(CitaID);
                if (cita == null) return NotFound();

                var fechaHoraCita = Fecha.Add(Hora);

                
                if (fechaHoraCita < DateTime.Now)
                {
                    TempData["Error"] = "No se puede modificar a una fecha en el pasado";
                    await CargarDropDownLists(cita);
                    return View(cita);
                }

           
                var citaHoraFin = fechaHoraCita.AddMinutes(Duracion);

                var citasDentistaEnHorario = await _context.Citas
                    .Where(c => c.DentistaID == DentistaID && c.Fecha == Fecha && c.CitaID != CitaID)
                    .ToListAsync();

                foreach (var citaExistente in citasDentistaEnHorario)
                {
                    var inicioExistente = Fecha.Add(citaExistente.Hora);
                    var finExistente = inicioExistente.AddMinutes(citaExistente.Duracion);

                    if ((fechaHoraCita >= inicioExistente && fechaHoraCita < finExistente) ||
                        (citaHoraFin > inicioExistente && citaHoraFin <= finExistente) ||
                        (fechaHoraCita <= inicioExistente && citaHoraFin >= finExistente))
                    {
                        TempData["Error"] = $"El dentista ya tiene una cita de {inicioExistente:HH:mm} a {finExistente:HH:mm}. Por favor elija otro horario.";
                        await CargarDropDownLists(cita);
                        return View(cita);
                    }
                }

              
                var citasPacienteEnHorario = await _context.Citas
                    .Where(c => c.PacienteID == PacienteID && c.Fecha == Fecha && c.CitaID != CitaID)
                    .ToListAsync();

                foreach (var citaExistente in citasPacienteEnHorario)
                {
                    var inicioExistente = Fecha.Add(citaExistente.Hora);
                    var finExistente = inicioExistente.AddMinutes(citaExistente.Duracion);

                    if ((fechaHoraCita >= inicioExistente && fechaHoraCita < finExistente) ||
                        (citaHoraFin > inicioExistente && citaHoraFin <= finExistente) ||
                        (fechaHoraCita <= inicioExistente && citaHoraFin >= finExistente))
                    {
                        TempData["Error"] = $"El paciente ya tiene una cita de {inicioExistente:HH:mm} a {finExistente:HH:mm}. Por favor elija otro horario.";
                        await CargarDropDownLists(cita);
                        return View(cita);
                    }
                }

                cita.PacienteID = PacienteID;
                cita.DentistaID = DentistaID;
                cita.MotivoID = MotivoID;
                cita.Fecha = Fecha;
                cita.Hora = Hora;
                cita.Duracion = Duracion;

                _context.Update(cita);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Cita actualizada exitosamente";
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
                var cita = await _context.Citas
                    .Include(c => c.Paciente)
                    .Include(c => c.Dentista)
                    .Include(c => c.Motivo)
                    .FirstOrDefaultAsync(c => c.CitaID == id);

                if (cita == null)
                {
                    TempData["Error"] = "La cita no existe o ya fue eliminada";
                    return RedirectToAction("Index");
                }

                return View(cita);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar cita: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var cita = await _context.Citas.FindAsync(id);

                if (cita == null)
                {
                    TempData["Error"] = "La cita no existe o ya fue eliminada";
                    return RedirectToAction("Index");
                }

                _context.Citas.Remove(cita);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Cita eliminada exitosamente";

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
            var citas = await _context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Dentista)
                .Include(c => c.Motivo)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("CitaID;Fecha;Hora;Duracion;Paciente;Dentista;Motivo;Estado;TiempoRestante");

            foreach (var c in citas)
            {
                csv.AppendLine($"{c.CitaID};{c.Fecha:yyyy-MM-dd};{c.Hora};{c.Duracion};" +
                    $"{c.Paciente?.Nombre} {c.Paciente?.Apellido};" +
                    $"{c.Dentista?.Nombre} {c.Dentista?.Apellido};" +
                    $"{c.Motivo?.Descripcion};" +
                    $"{c.Estado};{c.DiasHorasRestantes}");
            }

            var bomBytes = Encoding.UTF8.GetPreamble();
            var csvBytes = Encoding.UTF8.GetBytes(csv.ToString());
            var finalBytes = bomBytes.Concat(csvBytes).ToArray();

            return File(finalBytes, "text/csv", "Citas.csv");
        }

        private async Task CargarDropDownLists(Cita cita = null)
        {
            ViewBag.Pacientes = new SelectList(
                await _context.Pacientes.ToListAsync(),
                "PacienteID",
                "Nombre",
                cita?.PacienteID);

            ViewBag.Dentistas = new SelectList(
                await _context.Dentistas.ToListAsync(),
                "DentistaID",
                "Nombre",
                cita?.DentistaID);

            ViewBag.Motivos = new SelectList(
                await _context.Motivos.ToListAsync(),
                "MotivoID",
                "Descripcion",
                cita?.MotivoID);
        }
    }
}