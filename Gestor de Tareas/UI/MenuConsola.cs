using TaskManager.Interfaces;
using TaskManager.Models;

namespace TaskManager.UI;

// ─── INTERFAZ DE USUARIO (Consola) ─────────────────────────────────
// Esta clase solo se encarga de mostrar información y pedir datos.
// No tiene lógica de negocio. Si quisieras hacer una UI web,
// solo reemplazarías esta clase. (SRP + OCP)

public class MenuConsola
{
    private readonly IServicioTareas _servicio;

    public MenuConsola(IServicioTareas servicio)
    {
        _servicio = servicio;
    }

    public void Ejecutar()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        MostrarBienvenida();

        bool salir = false;
        while (!salir)
        {
            MostrarMenu();
            string opcion = Console.ReadLine() ?? "";

            salir = opcion switch
            {
                "1" => EjecutarYContinuar(AgregarTarea),
                "2" => EjecutarYContinuar(ListarTodas),
                "3" => EjecutarYContinuar(CambiarEstado),
                "4" => EjecutarYContinuar(EliminarTarea),
                "5" => EjecutarYContinuar(FiltrarPorEstado),
                "6" => Salir(),
                _   => MostrarOpcionInvalida()
            };
        }
    }

    // ── Métodos del menú ────────────────────────────────────────────

    private void AgregarTarea()
    {
        Console.Write("\n📝 Título: ");
        string titulo = Console.ReadLine() ?? "";

        Console.Write("📄 Descripción: ");
        string descripcion = Console.ReadLine() ?? "";

        try
        {
            var tarea = _servicio.CrearTarea(titulo, descripcion);
            MostrarExito($"Tarea #{tarea.Id} creada correctamente.");
        }
        catch (ArgumentException ex)
        {
            MostrarError(ex.Message);
        }
    }

    private void ListarTodas()
    {
        var tareas = _servicio.ListarTareas().ToList();

        if (!tareas.Any())
        {
            Console.WriteLine("\n  (No hay tareas aún)");
            return;
        }

        Console.WriteLine("\n──── Todas las tareas ────────────────────");
        foreach (var t in tareas)
            Console.WriteLine("  " + t);
        Console.WriteLine("──────────────────────────────────────────");
    }

    private void CambiarEstado()
    {
        Console.Write("\n🔢 ID de la tarea: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            MostrarError("ID inválido.");
            return;
        }

        Console.WriteLine("Nuevo estado:");
        Console.WriteLine("  1. Pendiente");
        Console.WriteLine("  2. En progreso");
        Console.WriteLine("  3. Completada");
        Console.Write("Opción: ");

        EstadoTarea? nuevoEstado = Console.ReadLine() switch
        {
            "1" => EstadoTarea.Pendiente,
            "2" => EstadoTarea.EnProgreso,
            "3" => EstadoTarea.Completada,
            _   => null
        };

        if (nuevoEstado == null)
        {
            MostrarError("Opción de estado inválida.");
            return;
        }

        bool ok = _servicio.CambiarEstado(id, nuevoEstado.Value);
        if (ok) MostrarExito("Estado actualizado.");
        else    MostrarError($"No se encontró la tarea #{id}.");
    }

    private void EliminarTarea()
    {
        Console.Write("\n🗑️  ID de la tarea a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            MostrarError("ID inválido.");
            return;
        }

        bool ok = _servicio.EliminarTarea(id);
        if (ok) MostrarExito($"Tarea #{id} eliminada.");
        else    MostrarError($"No se encontró la tarea #{id}.");
    }

    private void FiltrarPorEstado()
    {
        Console.WriteLine("\nFiltrar por estado:");
        Console.WriteLine("  1. Pendiente");
        Console.WriteLine("  2. En progreso");
        Console.WriteLine("  3. Completada");
        Console.Write("Opción: ");

        EstadoTarea? estado = Console.ReadLine() switch
        {
            "1" => EstadoTarea.Pendiente,
            "2" => EstadoTarea.EnProgreso,
            "3" => EstadoTarea.Completada,
            _   => null
        };

        if (estado == null) { MostrarError("Opción inválida."); return; }

        var tareas = _servicio.ListarPorEstado(estado.Value).ToList();
        Console.WriteLine($"\n──── {estado} ({tareas.Count}) ────────────────────");
        if (!tareas.Any()) Console.WriteLine("  (Ninguna)");
        else foreach (var t in tareas) Console.WriteLine("  " + t);
        Console.WriteLine("──────────────────────────────────────────");
    }

    // ── Helpers de UI ───────────────────────────────────────────────

    private void MostrarBienvenida()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════╗");
        Console.WriteLine("║      GESTOR DE TAREAS  v1.0      ║");
        Console.WriteLine("╚══════════════════════════════════╝");
        Console.ResetColor();
    }

    private void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("  1. ➕ Agregar tarea");
        Console.WriteLine("  2. 📋 Listar todas");
        Console.WriteLine("  3. 🔄 Cambiar estado");
        Console.WriteLine("  4. 🗑️  Eliminar tarea");
        Console.WriteLine("  5. 🔍 Filtrar por estado");
        Console.WriteLine("  6. 🚪 Salir");
        Console.Write("\n  → Opción: ");
    }

    private void MostrarExito(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  ✔ " + mensaje);
        Console.ResetColor();
    }

    private void MostrarError(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  ✘ " + mensaje);
        Console.ResetColor();
    }

    // Helpers para el switch expression del menú
    private bool EjecutarYContinuar(Action accion) { accion(); return false; }
    private bool Salir() { Console.WriteLine("\n  ¡Hasta luego! 👋\n"); return true; }
    private bool MostrarOpcionInvalida() { MostrarError("Opción inválida."); return false; }
}
