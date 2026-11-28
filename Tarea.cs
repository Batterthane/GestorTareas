// ═══════ TEMA 1: enum = lista de valores fijos permitidos ═══════
public enum Prioridad { Baja, Media, Alta }
public enum Estado { Pendiente, EnProgreso, Completada }

// Clase sencilla: cada Tarea tiene 3 datos.
// { get; set; } es la forma corta de get y set; JSON la necesita para guardar y cargar.
public class Tarea
{
    public string Titulo { get; set; } = "";
    public Prioridad Prioridad { get; set; }
    public Estado Estado { get; set; } = Estado.Pendiente;
}