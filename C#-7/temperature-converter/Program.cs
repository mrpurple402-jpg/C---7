class TemperatureConverter
{
    static void Main()
    {
        Console.WriteLine("Вас приветвует приложение Конвертер температуры");
        Console.WriteLine("Выберете единицу измерения температуры, котомую  хотите ввести:");
        Console.WriteLine("1. Цельсий");
        Console.WriteLine("2. Фарунгейт");
        Console.WriteLine("3.Кельвин");
        Console.Write("Введите номер опции (1-3): ");
        string choiсe = Console.ReadLine();
        Console.Write("Введите значение температуры: ");
        double temperature = Convert.ToDouble(Console.ReadLine());
        switch (choiсe)
        {
            case "1":
                ConvertFromCelsius(temperature);
                break;
            case "2":
                ConvertFromFahrenheit(temperature);
                break;
            case "3":
                ConvertFromKelvin(temperature);
                break;
            default:
                break;
        }
    }

    static void ConvertFromCelsius(double c)
    {
        double F = (c * 9 / 5) + 32;
        double K = c + 273.15;
        Console.WriteLine($"температура {F:F2} по Фаренгейту");
        Console.WriteLine($"температура {K:F2} по Кельвину");
    }
    static void ConvertFromFahrenheit(double f)
    {
        double C = (f - 32) * 5 / 9;
        double K = C + 273.15;
        Console.WriteLine($"температура {C:F2} по Цельсию");
        Console.WriteLine($"температура {K:F2} по Кельвину");
    }
    static void ConvertFromKelvin(double k)
    {
        double C = k - 273.15;
        double F = (C * 9 / 5) + 32;
        Console.WriteLine($"температура {C:F2} по Цельсию");
        Console.WriteLine($"температура {F:F2} по Фаренгейту");
    }
}