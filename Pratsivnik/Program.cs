using System;

class Pracivnyk
{
    public string Name { get; set; }

    public Pracivnyk(string name)
    {
        Name = name;
    }

    public (decimal, string) Rozrahunok(decimal fixedSalary)
    {
        return (fixedSalary, "Фіксована ставка");
    }

    public (decimal, string) Rozrahunok(decimal hoursSalary, int hoursWorked)
    {
        decimal salary = hoursSalary * hoursWorked;
        return (salary, "Погодинна оплата");
    }

    public (decimal, string) Rozrahunok(decimal baseSalary, decimal bonus)
    {
        decimal salary = baseSalary + bonus;
        return (salary, "З урахуванням премії");
    }
}

class Program
{
    static void Main()
    {
        Pracivnyk p1 = new Pracivnyk("Іван");
        Pracivnyk p2 = new Pracivnyk("Олена");
        Pracivnyk p3 = new Pracivnyk("Петро");

        var s1 = p1.Rozrahunok(15000m);
        var s2 = p2.Rozrahunok(120m, 160);
        var s3 = p3.Rozrahunok(10000m, 2500m);

        Console.WriteLine($"{p1.Name}: {s1.Item1} грн ({s1.Item2})");
        Console.WriteLine($"{p2.Name}: {s2.Item1} грн ({s2.Item2})");
        Console.WriteLine($"{p3.Name}: {s3.Item1} грн ({s3.Item2})");
    }
}

