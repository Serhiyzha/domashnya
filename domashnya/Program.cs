using domashnya;
using System;
class Program
{
    static void Main()
    {
        int[,] newmatrix = {
            { 10, 20 },
            { 2, 5 }
        };

        MyMatrix classi = new MyMatrix(newmatrix);
        Console.WriteLine("Середнє в першому рядку: " + classi[0]);
        Console.WriteLine("Добуток усіх чисел: " + classi.result);
    }
}