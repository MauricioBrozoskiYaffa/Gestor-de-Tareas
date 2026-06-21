using TaskManager.Models;

namespace TaskManager.Interfaces;

// ─── PRINCIPIO DE INVERSIÓN DE DEPENDENCIAS (DIP) ──────────────────
// En lugar de que el servicio dependa de una clase concreta,
// depende de esta INTERFAZ. Así podés cambiar la implementación
// (por ejemplo, guardar en base de datos) sin tocar el servicio.

public interface IRepositorioTareas
{
    void Agregar(TareaItem tarea);
    TareaItem? ObtenerPorId(int id);
    IEnumerable<TareaItem> ObtenerTodas();
    void Actualizar(TareaItem tarea);
    void Eliminar(int id);
}
