using TaskManager.Repositories;
using TaskManager.Services;
using TaskManager.UI;

// ─── PUNTO DE ENTRADA ───────────────────────────────────────────────
// Aquí "ensamblamos" la aplicación conectando las piezas.
// Esto se llama Composición de dependencias (parte del principio DIP).
//
// Flujo:
//   Repositorio  →  Servicio  →  UI
//   (datos)         (lógica)     (presentación)

var repositorio = new RepositorioTareasEnMemoria();
var servicio    = new ServicioTareas(repositorio);
var menu        = new MenuConsola(servicio);

menu.Ejecutar();
