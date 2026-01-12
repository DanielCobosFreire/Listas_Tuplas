using System;

class Palindromo
{
    public static bool EsPalindromo(string palabra)
    {
        palabra = palabra.ToLower();
        char[] invertida = palabra.ToCharArray();
        Array.Reverse(invertida);
        return palabra == new string(invertida);
    }
}

class ProgramaPalindromo
{
    static void Main()
    {
        Console.Write("Introduce una palabra: ");
        string palabra = Console.ReadLine();
        Console.WriteLine(Palindromo.EsPalindromo(palabra)
            ? "Es palíndromo"
            : "No es palíndromo");
    }
}
