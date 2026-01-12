using System;
using System.Collections.Generic;

class Asignatura
{
    public string Nombre { get; set; }
    public double Nota { get; set; }

    public Asignatura(string nombre)
    {
        Nombre = nombre;
    }

    public void MostrarNota()
    {
        Console.WriteLine($"En {Nombre} has sacado {Nota}");
    }
}

class ProgramaNotas
{
    static void Main()
    {
        List<Asignatura> asignaturas = new List<Asignatura>
        {
            new Asignatura("Matemáticas"),
            new Asignatura("Física"),
            new Asignatura("Química"),
            new Asignatura("Historia"),
            new Asignatura("Lengua")
        };

        foreach (var asignatura in asignaturas)
        {
            Console.Write($"Introduce la nota de {asignatura.Nombre}: ");
            asignatura.Nota = double.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nResultados:");
        foreach (var asignatura in asignaturas)
            asignatura.MostrarNota();
    }
}
