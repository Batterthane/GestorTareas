using System.Text.Json;
using System.Text.Json.Serialization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

const string Archivo = "tareas.json";

// Opciones de JSON: con sangría legible y enums escritos como texto ("Alta" en vez de 2)
var opciones = new JsonSerializerOptions
{
    WriteIndented = true,
    Converters = { new JsonStringEnumConverter() }
};

// ═══════ TEMA 3: List<T> = lista de tareas que crece sola ═══════
List<Tarea> tareas = Cargar();   // al iniciar, se cargan las tareas guardadas
Console.WriteLine($"Tareas cargadas: {tareas.Count}");

bool salir = false;
while (!salir)
{
    Console.WriteLine("\n1) Agregar  2) Ver  3) Avanzar estado  4) Resumen  5) Salir");
    Console.Write("Opción: ");
    switch (Console.ReadLine())
    {
        case "1": Agregar(); break;
        case "2": Ver(); break;
        case "3": Avanzar(); break;
        case "4": Resumen(); break;
        case "5": salir = true; Console.WriteLine("¡Hasta luego!"); break;
        default: Console.WriteLine("  ✗ Opción inválida."); break;
    }
}

// ═══════ TEMA 4: Métodos ═══════

Prioridad LeerPrioridad()
{
    while (true)
    {
        Console.Write($"Prioridad ({string.Join("/", Enum.GetNames<Prioridad>())}): ");
        if (Enum.TryParse(Console.ReadLine(), true, out Prioridad p) && Enum.IsDefined(p))
            return p;
        Console.WriteLine("  ✗ Prioridad inválida.");
    }
}

static void ContarEstados(List<Tarea> lista, out int sinCompletar, out int completadas)
{
    sinCompletar = 0;
    completadas = 0;
    foreach (Tarea t in lista)
    {
        if (t.Estado == Estado.Completada) completadas++;
        else sinCompletar++;
    }
}

void Agregar()
{
    Console.Write("Título: ");
    string titulo = (Console.ReadLine() ?? "").Trim();
    if (titulo == "")
    {
        Console.WriteLine("  ✗ El título no puede estar vacío.");
        return;
    }
    tareas.Add(new Tarea { Titulo = titulo, Prioridad = LeerPrioridad() });
    Guardar();   // TEMA 2: cada cambio se guarda en el JSON
    Console.WriteLine("  ✓ Tarea agregada y guardada.");
}

void Ver()
{
    if (tareas.Count == 0)
    {
        Console.WriteLine("  (No hay tareas)");
        return;
    }
    int n = 1;
    foreach (Tarea t in tareas)
    {
        Console.WriteLine($"  {n}. [{t.Estado}] {t.Titulo} - Prioridad {t.Prioridad}");
        n++;
    }
}

void Avanzar()
{
    Ver();
    if (tareas.Count == 0) return;

    Console.Write("Número de tarea: ");
    if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > tareas.Count)
    {
        Console.WriteLine("  ✗ Número inválido.");
        return;
    }

    Tarea t = tareas[num - 1];
    // TEMA 1: switch sobre un enum, cada case es un valor posible
    switch (t.Estado)
    {
        case Estado.Pendiente: t.Estado = Estado.EnProgreso; break;
        case Estado.EnProgreso: t.Estado = Estado.Completada; break;
        default: Console.WriteLine("  Esa tarea ya estaba completada."); return;
    }
    Guardar();
    Console.WriteLine($"  ✓ '{t.Titulo}' ahora está: {t.Estado}");
}

void Resumen()
{
    ContarEstados(tareas, out int sinCompletar, out int completadas);
    Console.WriteLine($"  Total: {tareas.Count} | Sin completar: {sinCompletar} | Completadas: {completadas}");
}

// ═══════ TEMA 2: JSON (guardar y cargar) ═══════

void Guardar()
{
    string json = JsonSerializer.Serialize(tareas, opciones);
    File.WriteAllText(Archivo, json);
}

List<Tarea> Cargar()
{
    if (!File.Exists(Archivo)) return new List<Tarea>();
    try
    {
        string json = File.ReadAllText(Archivo);
        return JsonSerializer.Deserialize<List<Tarea>>(json, opciones) ?? new List<Tarea>();
    }
    catch (JsonException)
    {
        Console.WriteLine("  ⚠ El archivo JSON está dañado. Se inicia con lista vacía.");
        return new List<Tarea>();
    }
}