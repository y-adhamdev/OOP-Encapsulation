class SavingsGoal
{
    private string _name = string.Empty;
    private decimal _target;
    private decimal _saved;

    public SavingsGoal(string name, decimal target, decimal saved)
    {
        Name = name;
        Target = target;
        Saved = saved;
    }
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name cannot be empty!", nameof(value));
            }
            _name = value;
        }
    }
    public decimal Target
    {
        get => _target;
        set
        {
            if(value < 0)
            {
                throw new ArgumentException("Target cannot be negative!", nameof(value));
            }
            _target = value;
        }
    }
    public decimal Saved
    {
        get => _saved;
        set
        {
            if(value < 0 && value > Target)
            {
                throw new ArgumentException("saved must be between 0 and target!", nameof(value));
            }
            _saved = value;
        }
    }

    public bool TryAdd(decimal amount)
    {
        if(amount > 0 && (Saved+amount) <= Target)
        {
            Saved += amount;
            return true;
        }
        return false;
    }

    public bool TryWithdraw(decimal amount)
    {
        if(amount > 0 && amount < Saved)
        {
            Saved -= amount;
            return true;
        }
        return false;
    }

    public decimal GetRemaining()
    {
        return Target - Saved;
    }
    public bool IsReached()
    {
        return Saved == Target;
    }
}

namespace MyApplication
{
    class Program
    {
        static void Main()
        {
            try
            {
                var goal1 = new SavingsGoal("Laptop", 1000m, 200m);
                System.Console.WriteLine(goal1.TryAdd(500m)); // true
                System.Console.WriteLine(goal1.TryWithdraw(100m)); // true
                System.Console.WriteLine(goal1.TryAdd(500m)); // false
                System.Console.WriteLine(goal1.TryWithdraw(0m)); // false
                System.Console.WriteLine(goal1.TryAdd(400m)); // true
                System.Console.WriteLine(goal1.GetRemaining()); // 0
                System.Console.WriteLine(goal1.IsReached()); // true

            }
            catch(ArgumentException ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}