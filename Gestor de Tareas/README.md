# Gestor de Tareas — C# / .NET 8

Proyecto básico de consola para aprender **POO** y principios **SOLID** en C#.

## 📁 Estructura del proyecto

```
TaskManager/
├── Models/
│   └── TareaItem.cs          ← Clase de datos (la "tarea")
├── Interfaces/
│   ├── IRepositorioTareas.cs ← Contrato del repositorio
│   └── IServicioTareas.cs    ← Contrato del servicio
├── Repositories/
│   └── RepositorioTareasEnMemoria.cs  ← Guarda datos en una lista
├── Services/
│   └── ServicioTareas.cs     ← Lógica de negocio
├── UI/
│   └── MenuConsola.cs        ← Menú en consola
├── Program.cs                ← Punto de entrada
└── TaskManager.csproj
```

## 🧱 Principios SOLID aplicados

| Principio | Dónde se aplica |
|-----------|----------------|
| **S** — Responsabilidad Única | Cada clase tiene una sola tarea |
| **O** — Abierto/Cerrado | Podés agregar un nuevo repositorio sin modificar el servicio |
| **D** — Inversión de Dependencias | El servicio depende de `IRepositorioTareas`, no de la clase concreta |

## 🚀 Cómo ejecutar

**Requisitos:** .NET 8 SDK → https://dotnet.microsoft.com/download

```bash
# Desde la carpeta TaskManager/
dotnet run
```

## 💡 Ideas para extender el proyecto

- [ ] Guardar tareas en un archivo `.json` (nuevo repositorio, misma interfaz)
- [ ] Agregar fecha límite a las tareas
- [ ] Ordenar tareas por prioridad
- [ ] Escribir tests unitarios con xUnit
