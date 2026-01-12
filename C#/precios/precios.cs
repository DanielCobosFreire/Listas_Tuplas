using System;
using System.Collections.Generic;

class Precios
{
    private List<int> listaPrecios = new List<int> { 50, 75, 46, 22, 80, 65, 8 };

    public void MostrarMinMax()
    {
        int min = int.MaxValue, max = int.MinValue;
        foreach (var precio in listaPrecios)
        {
            if (precio < min) min = precio;
            if (precio > max) max = precio;
        }
        Console.WriteLine($"Menor precio: {min}, Mayor precio: {max}");
    }
}

class ProgramaPrecios
{
    static void Main() => new Precios().MostrarMinMax();
}
