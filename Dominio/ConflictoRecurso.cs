namespace Dominio;

public class ConflictoRecurso
{
    public Recurso Recurso { get; set; }
    public List<AsignacionRecurso> AsignacionesEnConflicto { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int CantidadRequerida { get; set; }
    public int CantidadDisponible { get; set; }
    public string Descripcion { get; set; }
    
    public ConflictoRecurso()
    {
        AsignacionesEnConflicto = new List<AsignacionRecurso>();
    }
}