namespace Dominio;

public class AsignacionRecurso
{
    public int Id { get; set; }
    public int RecursoId { get; set; }
    public int TareaId { get; set; }
    public int ProyectoId { get; set; }
    public int CantidadAsignada { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    
    public virtual Recurso Recurso { get; set; }
    public virtual Tarea Tarea { get; set; }
    public virtual Proyecto Proyecto { get; set; }
    
    public AsignacionRecurso()
    {
        CantidadAsignada = 1;
    }
    
    public AsignacionRecurso(Recurso recurso, Tarea tarea, Proyecto proyecto, 
        int cantidadAsignada, DateTime fechaInicio, DateTime fechaFin)
    {
        if (recurso == null) throw new ArgumentNullException(nameof(recurso));
        if (tarea == null) throw new ArgumentNullException(nameof(tarea));
        if (proyecto == null) throw new ArgumentNullException(nameof(proyecto));
        if (cantidadAsignada <= 0) throw new ArgumentException("La cantidad asignada debe ser mayor a cero");
        if (fechaFin < fechaInicio) throw new ArgumentException("La fecha fin no puede ser anterior a la fecha inicio");
        
        Recurso = recurso;
        RecursoId = recurso.IdRecurso;
        Tarea = tarea;
        TareaId = tarea.Id;
        Proyecto = proyecto;
        ProyectoId = proyecto.IdProyecto;
        CantidadAsignada = cantidadAsignada;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
    }
    
    public bool SeSuperponeConPeriodo(DateTime inicio, DateTime fin)
    {
        return FechaInicio < fin && FechaFin > inicio;
    }
}