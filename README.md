# Laboratorio de concurrencia - Resultados

## Configuración
- .NET: 10
- I/O total operaciones: 20
- I/O demora por operación: 1000 ms
- I/O límite de concurrencia: 4
- CPU tareas: 20
- CPU repeticiones por tarea: 50_000_000

## Métricas
- Tiempo I/O sin límite: 1021 ms
- Tiempo I/O con límite (4): 5037 ms
- Tiempo CPU-bound: 438 ms

## Conclusiones
1. En I/O-bound, la concurrencia sin límite reduce drásticamente el tiempo total cuando las tareas son esperas (`Task.Delay`).
2. Al limitar concurrencia con `SemaphoreSlim(4)`, el trabajo se procesa por tandas y aparece cuello de botella controlado.
3. En CPU-bound, `async/await` no aporta por sí solo; el límite real es CPU/núcleos y el scheduler.

## Aprendizajes clave
- `Task.WhenAll` coordina múltiples tareas concurrentes.
- `SemaphoreSlim` controla presión sobre recursos limitados.
- `Stopwatch` permite comparar escenarios con datos objetivos.