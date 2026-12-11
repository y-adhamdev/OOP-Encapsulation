class WaterTank
{
    private int _capasity;
    private int _water;

    public WaterTank(int capasity, int water)
    {
        if(capasity < water)
        {
            throw new ArgumentException("Water amount cannot be greater than tanl capasity");
        }
        Capasity = capasity;
        Water = water;
    }
    public int Capasity
    {
        get => _capasity;
        private set
        {
            if(value < 0)
            {
                throw new ArgumentException("Tank capasity cannot be negative!");
            }
            _capasity = value;
        }
    }

    public int Water
    {
        get => _water;
        private set
        {
            if(value < 0)
            {
                throw new ArgumentException("Water amount cannot be negative!");
            }
            _water = value;
        }
    }

    public bool Fill(int amount)
    {
        if(amount > 0 && (amount+Water) <= Capasity)
        {
            Water += amount;
            return true;
        }
        return false;
    }

    public bool Use(int amount)
    {
        if(amount > 0 && Water > amount)
        {
            Water -= amount;
            return true;
        }
        return false;
    }

    public int GetFreeCapacity()
    {
        return _capasity - _water;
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
                var tank1 = new WaterTank(100, 40);
                Console.WriteLine(tank1.Fill(30)); // true
                Console.WriteLine(tank1.Use(20)); // true
                Console.WriteLine(tank1.Fill(60));// false
                Console.WriteLine(tank1.Use(0)); // false
                Console.WriteLine(tank1.GetFreeCapacity()); // 50
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}