using SQLite;

namespace App_Citas_Medicas.Data
{
    // Tabla de doctores; el Id es autoincremental, SQLite lo rellena solo al insertar.
    [Table("Doctores")]
    public class DoctoresLista
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string RutaImagen { get; set; }

        // No se guarda en la BD, se arma al vuelo desde RutaImagen.
        [Ignore]
        public ImageSource? Imagen => string.IsNullOrWhiteSpace(RutaImagen)
            ? null: ImageSource.FromFile(RutaImagen);
        public string Especialidad { get; set; }
        public string DiasConsultas { get; set; }
        public string Horario { get; set; }

    }
}
