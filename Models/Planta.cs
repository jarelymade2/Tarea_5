namespace Tarea_5.Models;

public class Planta
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Origen { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public double Altura_Maxima { get; set; }
    public string Notas { get; set; } = string.Empty;
    public string Imagen { get; set; } = string.Empty;
}