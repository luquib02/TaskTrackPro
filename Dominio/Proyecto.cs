namespace Dominio;

public class Proyecto
{
    public int idProyecto { get; set; }
    public string nombre { get; set; }
    public string descripcion { get; set; }
    public DateTime fechaInicio { get; set; }
    public DateTime fechaFin { get; set; }
    public int holgura { get; set; } //holgura total del proyecto
    
    public int administrador { get; set; }
    
    public int[] miemebros { get; set; }
}