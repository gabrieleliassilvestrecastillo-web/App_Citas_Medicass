using SQLite;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.Data
{
    // Ojo: cada fila de "Citas" es un HORARIO recurrente (ej. "Lunes 09:00 AM"), no una fecha fija.
    [Table("Citas")]
    public class CitasLista
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Dia { get; set; }
        public string Hora { get; set; }

        // "Activa" = libre, nadie la ha agendado. "Agendada" = ya tiene dueño (UsuarioId).
        public string Estado { get; set; }

        // Dueño de la cita (UsuariosLista.Id); 0 = horario todavía libre.
        public int UsuarioId { get; set; }

        // Doctor (DoctoresLista.Id) con el que es la cita.
        public int DoctorId { get; set; }

        // Solo para mostrar en pantalla, no se guarda en la BD.
        [Ignore]
        public string? UsuarioNombre { get; set; }
        [Ignore]
        public string? DoctorNombre { get; set; }

        // Fecha real calculada a partir de Dia, ej. "Lunes 08/12/2026".
        [Ignore]
        public string FechaProxima => FechaUtil.TextoConFecha(Dia);
    }
}