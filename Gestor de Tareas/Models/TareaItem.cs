namespace TaskManager.Models;

// ─── MODELO DE DATOS ───────────────────────────────────────────────
// Esta clase representa una tarea. Solo tiene datos (sin lógica),
// lo que sigue el principio de Responsabilidad Única (SRP).

public enum EstadoTarea
{
    Pendiente,
    EnProgreso,
    Completada
}

public class TareaItem
{
    // Propiedad de solo lectura: el ID se asigna al crear y no cambia
    public int Id { get; }

    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public EstadoTarea Estado { get; set; }
    public DateTime FechaCreacion { get; }

    // Constructor: inicializa los valores obligatorios
    public TareaItem(int id, string titulo, string descripcion)
    {
        Id           = id;
        Titulo       = titulo;
        Descripcion  = descripcion;
        Estado       = EstadoTarea.Pendiente;   // toda tarea empieza pendiente
        FechaCreacion = DateTime.Now;
    }

    // Sobreescribimos ToString() para mostrar la tarea de forma legible
    public override string ToString()
    {
        string icono = Estado switch
        {
            EstadoTarea.Pendiente   => "⏳",
            EstadoTarea.EnProgreso  => "🔄",
            EstadoTarea.Completada  => "✅",
            _                       => "?"
        };

        return $"[{Id}] {icono} {Titulo} — {Descripcion} ({FechaCreacion:dd/MM/yyyy})";
    }
}
