namespace StringsParcial2;

using System.ComponentModel;
using System.Globalization;

internal class Program
{
    private static void Atividade1(string filePath)
    {
        StreamReader reader = new StreamReader($"{filePath}\\nomes_telefones.txt");
        string line = "";

        while ((line = reader.ReadLine()) != null)
        {
            string test = line.Replace('(', ' ').Replace(')', ' ').Replace('-', ' ');

            Console.WriteLine(test);
        }
    }

    private static void Atividade2(string filePath)
    {
        StreamReader reader = new StreamReader($"{filePath}\\nomes_telefones.txt");
        string line = "";

        while ((line = reader.ReadLine()) != null)
        {
            int limit = line.IndexOf('(');
            string fullName = line.Substring(0, limit-1);

            // todos os nomes tem o comprimento maior que 12 :v
            Console.WriteLine(fullName.ToUpper());
        }
    }

    private static void Atividade3(string filePath)
    {
        StreamReader reader = new StreamReader($"{filePath}\\datas.txt");
        string line = "";

        while ((line = reader.ReadLine()) != null)
        {
            string[] year = line.Split('/');
            Console.WriteLine(year[2]);
        }
    }

    private static void Atividade4(string filePath)
    {
        StreamReader reader = new StreamReader($"{filePath}\\marcas_carros.txt");
        string line = "";

        while ((line = reader.ReadLine()) != null)
        {
            string[] carInfo = line.Split('\t');
            Console.WriteLine(carInfo[0]);
        }
    }

    private static void Atividade5(string filePath)
    {
        StreamReader reader = new StreamReader($"{filePath}\\produtos_estoque.txt");
        string line = "";
        double totalPrice = 0.0;
        int totalInStock = 0;

        while ((line = reader.ReadLine()) != null)
        {
            string[] currentLine = line.Split('\t');
            string price = currentLine[1].Replace('$', ' ').Trim();
            int inStock = int.Parse(currentLine[2].Replace('|', ' ').Trim());

            if (Double.TryParse(price, NumberStyles.Number, CultureInfo.InvariantCulture, out double correctPrice))
            {
                totalPrice += correctPrice; // Output: 67.89
            }
            else
            {
                throw new FormatException("Invalid string");
            }

            totalInStock += inStock;
        }

        Console.WriteLine($"Total in $ {totalPrice}\nTotal in stock {totalInStock}");
    }

    static void Main(string[] args)
    {
        const string directory = "./toParse/";

        Console.WriteLine("---------------");

        Atividade1(directory);

        Console.WriteLine("---------------");

        Atividade2(directory);

        Console.WriteLine("---------------");

        Atividade3(directory);

        Console.WriteLine("---------------");

        Atividade4(directory);

        Console.WriteLine("---------------");

        Atividade5(directory);
    }
}
