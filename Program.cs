var tareas = new List<(string Nombre, int Prioridad)>
{
    ("Resumir la guía de Git", 1),
    ("Entregar el taller", 2)
};

foreach (var t in tareas.OrderBy(t => t.Prioridad))
{
    Console.WriteLine($"[{t.Prioridad}] {t.Nombre}");
}