using System;
using System.Linq;

class ListaInversa
{
    public void Mostrar()
    {
        var numeros = Enumerable.Range(1, 10).Reverse();
        Console.WriteLine(string.Join(", ", numeros));
    }
}

class ProgramaLista
{
    static void Main() => new ListaInversa().Mostrar();
}
