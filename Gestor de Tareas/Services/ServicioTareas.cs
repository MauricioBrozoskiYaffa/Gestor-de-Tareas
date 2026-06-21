using TaskManager.Interfaces;
using TaskManager.Models;
using TaskManager.Repositories;

namespace TaskManager.Services;

// ─── SERVICIO / LÓGICA DE NEGOCIO ──────────────────────────────────
// Esta clase tiene la lógica de la aplicación (SRP).
// No sabe nada de cómo se muestran los datos → eso es la UI.
// No sabe nada de cómo se guardan → eso es el Repositorio.

public class ServicioTareas : IServicioTareas
{
    // Dependencia inyectada: el servicio necesita un repositorio,
    // pero no le importa cuál. Podría ser en memoria, SQL, etc.
    private readonly IRepositorioTareas _repositorio;
    private readonly RepositorioTareasEnMemoria _repo; // para el ID

    public ServicioTareas(IRepositorioTareas repositorio)
    {
        _repositorio = repositorio;
        // Cast necesario para acceder a GenerarNuevoId (simplificación para juniors)
        _repo = (RepositorioTareasEnMemoria)repositorio;
    }

    public TareaItem CrearTarea(string titulo, string descripcion)
    {
        // Validación básica
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título no puede estar vacío.");

        var nuevaTarea = new TareaItem(_repo.GenerarNuevoId(), titulo, descripcion);
        _repositorio.Agregar(nuevaTarea);
        return nuevaTarea;
    }

    public bool CambiarEstado(int id, EstadoTarea nuevoEstado)
    {
        var tarea = _repositorio.ObtenerPorId(id);
        if (tarea == null) return false;

        tarea.Estado = nuevoEstado;
        _repositorio.Actualizar(tarea);
        return true;
    }

    public bool EliminarTarea(int id)
    {
        var tarea = _repositorio.ObtenerPorId(id);
        if (tarea == null) return false;

        _repositorio.Eliminar(id);
        return true;
    }

    public IEnumerable<TareaItem> ListarTareas()
    {
        return _repositorio.ObtenerTodas();
    }

    public IEnumerable<TareaItem> ListarPorEstado(EstadoTarea estado)
    {
        return _repositorio.ObtenerTodas().Where(t => t.Estado == estado);
    }

    public TareaItem? BuscarPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }
}
