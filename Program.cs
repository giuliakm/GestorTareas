var tareas = new List<string> { "Leer la guía de Git", "Entregar el taller", "Practicar ramas" };

foreach (var tarea in tareas)
{
    Console.WriteLine($"- {tarea}");
}