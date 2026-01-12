using System;
using System.Collections.Generic;

class Loteria
{
    public List<int> Numeros { get; set; } = new List<int>();

    public void AgregarNumero(int numero) => Numeros.Add(numero);

    public void MostrarOrdenados()
    {
        Numeros.Sort();
        Console.WriteLine("Números ganadores: " + string.Join(", ", Numeros));
    }
}

class ProgramaLoteria
{
    static void Main()
    {
        Loteria loteria = new Loteria();
        Console.WriteLine("Introduce 6 números ganadores:");
        for (int i = 0; i < 6; i++)
            loteria.AgregarNumero(int.Parse(Console.ReadLine()));

        loteria.MostrarOrdenados();
    }
}
