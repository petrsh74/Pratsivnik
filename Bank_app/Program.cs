using System;

class BankAccount
{
    public string Own { get; private set; }
    public decimal Balance { get; private set; }

    public BankAccount(string own, decimal initialBalance)
    {
        if (initialBalance < 0)
            throw new ArgumentException("Початковий баланс повинен бути > 0 ");

        Own = own;
        Balance = initialBalance;
    }

    public void Dep(decimal sum)
    {
        if (sum <= 0)
            throw new ArgumentException("Сума внеску повинна бути > 0");

        Balance += sum;
        Console.WriteLine($"{Own} поповнив рахунок на {sum}  баланс: {Balance}");
    }

    public void Snat(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сума зняття має бути > 0");

        if (amount > Balance)
            throw new InvalidOperationException("Недостатньо коштів на рахунку");

        Balance -= amount;
        Console.WriteLine($"{Own} зняв {amount}  баланс: {Balance}");
    }
}
class Program
{
    static void Main()
    {
        BankAccount acc1 = new BankAccount("Vasa", 1000);
        BankAccount acc2 = new BankAccount("Alya", 500);

        acc1.Dep(200);
        acc1.Snat(300);

        acc2.Dep(100);
        try
        {
            acc2.Snat(700); 
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}

