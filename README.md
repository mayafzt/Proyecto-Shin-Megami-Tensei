# Proyecto Shin Megami Tensei

Implementación en C# (.NET 8) del sistema de combate por turnos de *Shin Megami Tensei*, desarrollada como proyecto del curso IIC2113 (2025-1). Dos jugadores se enfrentan con un equipo formado por un Samurai y hasta 7 monstruos. El juego se puede jugar por consola o con una interfaz gráfica hecha en Avalonia.

Los enunciados del proyecto y de cada entrega (E1, E2 y E3) están en los PDF de la raíz del repositorio.

## Funcionalidades

- **Carga y validación de equipos** desde archivos de texto. Un equipo es inválido si no tiene exactamente un Samurai, si tiene más de 7 monstruos o monstruos repetidos, o si el Samurai tiene más de 8 habilidades o habilidades repetidas.
- **Sistema de turnos** con turnos completos y turnos parpadeantes (*Press Turn*). Al inicio de cada ronda el equipo recibe un turno completo por cada unidad viva en el tablero.
- **Acciones por unidad**: Atacar, Disparar, Usar Habilidad, Invocar, Pasar Turno y Rendirse.
- **Afinidades**: neutral (`-`), debilidad (`Wk`), resistencia (`Rs`), nulo (`Nu`), repeler (`Rp`) y absorber (`Dr`).
- **Habilidades**:
  - Ofensivas físicas, de fuego, hielo, eléctricas, de fuerza, de disparo y todopoderosas (*Almighty*).
  - Muerte instantánea (luz y oscuridad).
  - Curación y resurrección (familias *Dia* y *Recarm*, Recarmdra).
  - Invocación (Sabbatma, Invitation, Bad Company).
  - Potenciadores (Charge, Concentrate, Dark Energy, Gather Spirit Energy).
  - Drenaje de estadísticas.
  - Habilidades especiales: Blood Ritual, Defender's Gaze y Trafuri.
- **Objetivos** individuales, múltiples y a todo el equipo.

## Estructura

La solución sigue el patrón Modelo-Vista-Controlador:

```
Proyecto-Megaten-IIC2113-NET8/
├── Shin-Megami-Tensei.sln
├── Shin-Megami-Tensei-Model/        # Entidades: Unit, Samurai, Monster, Team, Skill, Stats, Affinities
├── Shin-Megami-Tensei-View/         # IView con dos implementaciones: ConsoleGameView y GuiGameView
│   └── GuiLib/                      # DLL de la interfaz gráfica entregada por el curso
├── Shin-Megami-Tensei-Controller/   # Lógica del juego y punto de entrada (Program.cs, Game.cs)
│   ├── Actions/                     # Acciones del menú de cada unidad (IUnitAction)
│   ├── Affinities/                  # Efecto de cada afinidad (IAffinityEffect)
│   ├── SkillEffects/                # Efecto de cada habilidad (ISkillEffect)
│   ├── Targets/                     # Selección de objetivos (ITargetSelector)
│   ├── Factories/                   # Crean acciones, afinidades, efectos y objetivos
│   ├── Controllers/                 # Actualización del tablero y de la cola de turnos
│   ├── Data/                        # Lectura de los JSON y de los archivos de equipos
│   ├── Exceptions/                  # Fin del juego, cancelación de opción, equipo inválido
│   └── Utils/                       # Turnos, invocaciones, cálculo de golpes y mensajes de daño
└── Shin-Megami-Tensei.Tests/        # Tests xUnit que comparan la salida con los casos esperados
```

Cada opción del menú, afinidad y habilidad es una clase que implementa una interfaz común. Las fábricas de `Factories/` eligen la clase concreta según el texto de la opción, el código de afinidad o el tipo y nombre de la habilidad.

## Requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- La carpeta `data` del curso, con `monsters.json`, `samurai.json`, `skills.json` y las carpetas de equipos y tests (`E1-BasicCombat`, `E1-BasicCombat-Tests`, etc.). El programa la busca en el directorio de trabajo, así que debe estar junto al ejecutable (`bin/Debug/net8.0/data`) tanto en el proyecto Controller como en el de Tests.

## Formato de un archivo de equipos

```
Player 1 Team
[Samurai] Flynn (Agi,Agilao,Agidyne)
Chupacabra
Ose
Halphas
Player 2 Team
[Samurai] Joker
```

La línea del Samurai lleva su nombre y, opcionalmente, sus habilidades entre paréntesis. Las líneas siguientes son los monstruos del equipo.

## Cómo ejecutar

Desde `Proyecto-Megaten-IIC2113-NET8/`:

```bash
dotnet build
dotnet run --project Shin-Megami-Tensei-Controller
```

Por defecto se abre la interfaz gráfica. Para usar la consola, cambia en `Shin-Megami-Tensei-Controller/Program.cs`:

```csharp
bool wantToRunTheGui = false;
```

En modo consola el programa pregunta qué grupo de tests y qué test quieres replicar, y lo ejecuta con el input del caso. La salida se muestra en azul si coincide con la esperada y en rojo si no. Para jugar manualmente sin replicar un test, reemplaza `View.BuildManualTestingView(test)` por `View.BuildConsoleView()`.

## Tests

```bash
dotnet test
```

Hay una teoría de xUnit por cada grupo de casos de las entregas E1 a E4 (por ejemplo `E1-BasicCombat`, `E2-HealAndSabbatma`, `E3-StatDrain`, `E4-Special`). Cada test ejecuta el juego con el input del caso y compara la salida línea por línea con el archivo `.txt` esperado.

Para correr un solo grupo:

```bash
dotnet test --filter "FullyQualifiedName~TestE3_StatDrain"
```

## Nota

El código abre `Monsters.json`, `Samurai.json` y `Skills.json` con mayúscula inicial, pero los archivos del curso están en minúscula. En Windows funciona porque el sistema de archivos no distingue mayúsculas; en Linux o macOS hay que renombrar los archivos o ajustar las rutas en `Data/DataHandlers/`.
