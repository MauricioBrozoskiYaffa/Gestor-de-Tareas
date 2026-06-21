using TaskManager.Models;

namespace TaskManager.Interfaces;

// ─── INTERFAZ DEL SERVICIO ──────────────────────────────────────────
// Separamos "qué hace" (interfaz) de "cómo lo hace" (implementación).
// La UI solo conoce esta interfaz, no la clase concreta.

public interface IServicioTareas
{
    TareaItem CrearTarea(string titulo, string descripcion);
    bool CambiarEstado(int id, EstadoTarea nuevoEstado);
    bool EliminarTarea(int id);
    IEnumerable<TareaItem> ListarTareas();
    IEnumerable<TareaItem> ListarPorEstado(EstadoTarea estado);
    TareaItem? BuscarPorId(int id);
}
