using SQLite;

// Ojo: aunque este archivo vive en Data, el namespace quedó como Views (así venía desde antes).
namespace App_Citas_Medicas.Views;

// Representa una especialidad médica; usamos el nombre como llave primaria porque no se repiten.
[Table("Especialidades")]
public class Especialidad
{
    [PrimaryKey]
    public string Nombre { get; set; }
    public string RutaImagen { get; set; }

    // [Ignore] = no se guarda en la BD, se calcula al vuelo desde RutaImagen.
    [Ignore]
    public ImageSource? Imagen => string.IsNullOrWhiteSpace(RutaImagen)
        ? null: ImageSource.FromFile(RutaImagen);
    public string ColorFondo { get; set; } = string.Empty;
}