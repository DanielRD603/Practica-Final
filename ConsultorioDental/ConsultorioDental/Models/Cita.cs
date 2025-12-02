using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsultorioDental.Models
{
    public class Cita
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CitaID { get; set; }

        [Required(ErrorMessage = "El PacienteID es obligatorio")]
        public int PacienteID { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La hora es obligatoria")]
        [DataType(DataType.Time)]
        public TimeSpan Hora { get; set; }

        [Required(ErrorMessage = "La duración es obligatoria")]
        [Range(15, 480, ErrorMessage = "La duración debe estar entre 15 y 480 minutos")]
        public int Duracion { get; set; }

        [Required(ErrorMessage = "El DentistaID es obligatorio")]
        public int DentistaID { get; set; }

        [Required(ErrorMessage = "El MotivoID es obligatorio")]
        public int MotivoID { get; set; }

        [ForeignKey("PacienteID")]
        public virtual Paciente Paciente { get; set; }

        [ForeignKey("DentistaID")]
        public virtual Dentista Dentista { get; set; }

        [ForeignKey("MotivoID")]
        public virtual Motivo Motivo { get; set; }

        [NotMapped]
        public string DiasHorasRestantes
        {
            get
            {
                var fechaHoraCita = Fecha.Add(Hora);
                var diferencia = fechaHoraCita - DateTime.Now;

                if (diferencia.TotalMinutes < 0)
                    return "Cita pasada";

                int dias = diferencia.Days;
                int horas = diferencia.Hours;
                int minutos = diferencia.Minutes;

                if (dias > 0)
                    return $"{dias} día(s), {horas} hora(s), {minutos} minuto(s)";
                else if (horas > 0)
                    return $"{horas} hora(s), {minutos} minuto(s)";
                else
                    return $"{minutos} minuto(s)";
            }
        }

        [NotMapped]
        public string Estado
        {
            get
            {
                var fechaHoraCita = Fecha.Add(Hora);
                var ahora = DateTime.Now;
                var fechaHoraFin = fechaHoraCita.AddMinutes(Duracion);

                if (ahora < fechaHoraCita)
                    return "Vigente";
                else if (ahora >= fechaHoraCita && ahora < fechaHoraFin)
                    return "En Proceso";
                else
                    return "Finalizado";
            }
        }
    }
}