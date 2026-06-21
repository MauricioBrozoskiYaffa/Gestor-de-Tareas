using TaskManager.Interfaces;
using TaskManager.Models;

namespace TaskManager.Repositories;

// ─── IMPLEMENTACIÓN DEL REPOSITORIO ────────────────────────────────
// Esta clase implementa IRepositorioTareas guardando datos en memoria
// (una lista). Si mañana querés guardar en SQL, creás otra clase que
// implemente la misma interfaz, sin tocar nada más. ← eso es DIP + OCP

public class RepositorioTareasEnMemoria : IRepositorioTareas
{
    // Lista privada: nadie de afuera puede modificarla directamente
    private readonly List<TareaItem> _tareas = new();
    private int _contadorId = 1;

    public void Agregar(TareaItem tarea)
    {
        _tareas.Add(tarea);
    }

    public TareaItem? ObtenerPorId(int id)
    {
        // FirstOrDefault devuelve null si no encuentra nada (por eso TareaItem?)
        return _tareas.FirstOrDefault(t => t.Id == id);
    }

    public IEnumerable<TareaItem> ObtenerTodas()
    {
        // AsReadOnly evita que quien recibe la lista la modifique
        return _tareas.AsReadOnly();
    }

    public void Actualizar(TareaItem tarea)
    {
        // Como guardamos la referencia al objeto, ya está actualizado.
        // Este método existe para cumplir el contrato de la interfaz
        // y para cuando implementes una base de datos real.
    }

    public void Eliminar(int id)
    {
        var tarea = ObtenerPorId(id);
        if (tarea != null)
            _tareas.Remove(tarea);
    }

    // Método auxiliar para generar IDs únicos (solo lo usa el Servicio)
    public int GenerarNuevoId() => _contadorId++;
}
