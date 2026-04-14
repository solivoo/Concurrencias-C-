using System.Diagnostics;

Console.WriteLine("Laboratorio de concurrencia (.NET 10)");
await MainAsync();

static async Task MainAsync()
{
    // Parametros I/O-bound
    int totalOperaciones = 20;
    int demoraMs = 1000;
    int maxConcurrencia = 4;

    Console.WriteLine("==== Escenario I/O-bound ====");

    var swSinLimite = Stopwatch.StartNew();
    await EjecutarIoSinLimiteAsync(totalOperaciones, demoraMs);
    swSinLimite.Stop();

    var swConLimite = Stopwatch.StartNew();
    await EjecutarIoConLimiteAsync(totalOperaciones, demoraMs, maxConcurrencia);
    swConLimite.Stop();

    Console.WriteLine($"Tiempo I/O sin limite ({maxConcurrencia}): {swSinLimite.ElapsedMilliseconds} ms");
    Console.WriteLine($"Tiempo I/O con limite ({maxConcurrencia}): {swConLimite.ElapsedMilliseconds} ms");

    // Parametros CPU-bound
    int totalCpu = 20;
    int repeticiones = 50_000_000;

    Console.WriteLine();
    Console.WriteLine("==== Escenario CPU-bound ====");

    var swCpu = Stopwatch.StartNew();
    int sumaResultados = await EjecutarCpuAsync(totalCpu, repeticiones);
    swCpu.Stop();

    Console.WriteLine($"Tiempo CPU-bound: {swCpu.ElapsedMilliseconds} ms");
    Console.WriteLine($"Checksum CPU (ignorar valor exacto): {sumaResultados}");

    Console.WriteLine();
    Console.WriteLine("Laboratorio finalizado.");
}

static async Task EjecutarIoSinLimiteAsync(int totalOperaciones, int demoraMs)
{
    var tareas = new List<Task>();

    for (int i = 1; i <= totalOperaciones; i++)
    {
        tareas.Add(SimularIoAsync(i, demoraMs));
    }

    await Task.WhenAll(tareas);
}

static async Task EjecutarIoConLimiteAsync(int totalOperaciones, int demoraMs, int maxConcurrente)
{
    using var semaforo = new SemaphoreSlim(maxConcurrente);
    var tareas = new List<Task>();

    for (int i = 1; i <= totalOperaciones; i++)
    {
        int id = i;

        tareas.Add(Task.Run(async () =>
        {
            await semaforo.WaitAsync();
            try
            {
                await SimularIoAsync(id, demoraMs);
            }
            finally
            {
                semaforo.Release();
            }
        }));
    }

    await Task.WhenAll(tareas);
}

static async Task SimularIoAsync(int id, int demoraMs)
{
    // Simula espera de red/DB/disco sin bloquear hilo.
    await Task.Delay(demoraMs);
}

static async Task<int> EjecutarCpuAsync(int totalTareas, int repeticiones)
{
    var tareas = new List<Task<int>>();

    for (int i = 0; i < totalTareas; i++)
    {
        tareas.Add(Task.Run(() => TrabajoCpu(repeticiones)));
    }

    int[] resultados = await Task.WhenAll(tareas);
    return resultados.Sum();
}

static int TrabajoCpu(int repeticiones)
{
    int acumulado = 0;
    for (int i = 0; i < repeticiones; i++)
    {
        acumulado += i % 3;
    }

    return acumulado;
}