using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConsultorioDental.Data;
using ConsultorioDental.Models;
using System.Text;

namespace ConsultorioDental.Controllers
{
    public class MotivosController : Controller
    {
        private readonly ConsultorioDentalContext _context;

        public MotivosController(ConsultorioDentalContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
            var motivos = await _context.Motivos.ToListAsync();
            return View(motivos);
        }

       
        public IActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        public async Task<IActionResult> Create(string Descripcion, string CostoEstimado)
        {
            try
            {
              
                decimal costoDecimal;
                string costoLimpio = CostoEstimado.Replace(",", ".").Replace(" ", "");

                if (!decimal.TryParse(costoLimpio, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out costoDecimal))
                {
                    TempData["Error"] = "Formato de costo inválido. Use formato: 100.00";
                    return View();
                }

               
                var motivoExistente = await _context.Motivos
                    .FirstOrDefaultAsync(m => m.Descripcion.ToLower() == Descripcion.ToLower());

                if (motivoExistente != null)
                {
                    TempData["Error"] = $"Ya existe un motivo con la descripción '{Descripcion}'. Por favor use otra descripción.";
                    return View();
                }

               
                var motivo = new Motivo
                {
                    Descripcion = Descripcion,
                    CostoEstimado = costoDecimal
                };

                _context.Motivos.Add(motivo);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Motivo creado exitosamente";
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

                var motivo = await _context.Motivos.FindAsync(id);

                if (motivo == null)
                {
                    TempData["Error"] = "El motivo no existe o ya fue eliminado";
                    return RedirectToAction("Index");
                }

                return View(motivo);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar motivo: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

       
        [HttpPost]
        public async Task<IActionResult> Edit(int MotivoID, string Descripcion, string CostoEstimado)
        {
            try
            {
                var motivo = await _context.Motivos.FindAsync(MotivoID);
                if (motivo == null) return NotFound();

               
                decimal costoDecimal;
                string costoLimpio = CostoEstimado.Replace(",", ".").Replace(" ", "");

                if (!decimal.TryParse(costoLimpio, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out costoDecimal))
                {
                    TempData["Error"] = "Formato de costo inválido. Use formato: 100.00";
                    return View(motivo);
                }

           
                var motivoExistente = await _context.Motivos
                    .FirstOrDefaultAsync(m => m.Descripcion.ToLower() == Descripcion.ToLower() && m.MotivoID != MotivoID);

                if (motivoExistente != null)
                {
                    TempData["Error"] = $"Ya existe otro motivo con la descripción '{Descripcion}'. Por favor use otra descripción.";
                    return View(motivo);
                }

                motivo.Descripcion = Descripcion;
                motivo.CostoEstimado = costoDecimal;

                _context.Update(motivo);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Motivo actualizado exitosamente";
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
                Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                Response.Headers["Pragma"] = "no-cache";
                Response.Headers["Expires"] = "0";

                var motivo = await _context.Motivos
                    .Include(m => m.Citas)
                    .FirstOrDefaultAsync(m => m.MotivoID == id);

                if (motivo == null)
                {
                    TempData["Error"] = "El motivo no existe o ya fue eliminado";
                    return RedirectToAction("Index");
                }

                return View(motivo);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar motivo: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var motivo = await _context.Motivos
                    .Include(m => m.Citas)
                    .FirstOrDefaultAsync(m => m.MotivoID == id);

                if (motivo == null)
                {
                    TempData["Error"] = "El motivo no existe o ya fue eliminado";
                    return RedirectToAction("Index");
                }

                if (motivo.Citas?.Any() == true)
                {
                    TempData["Error"] = "No se puede eliminar porque tiene citas asociadas";
                    return RedirectToAction("Index");
                }

                _context.Motivos.Remove(motivo);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Motivo eliminado exitosamente";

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
            var motivos = await _context.Motivos.ToListAsync();
            var csv = new StringBuilder();

            csv.AppendLine("MotivoID;Descripcion;CostoEstimado");

            foreach (var m in motivos)
            {
                csv.AppendLine($"{m.MotivoID};{m.Descripcion};{m.CostoEstimado:F2}");
            }

            var bomBytes = Encoding.UTF8.GetPreamble();
            var csvBytes = Encoding.UTF8.GetBytes(csv.ToString());
            var finalBytes = bomBytes.Concat(csvBytes).ToArray();

            return File(finalBytes, "text/csv", "Motivos.csv");
        }
    }
}