using System.Security;

class CinemaShow
{
    private string _title = string.Empty;
    private int _seatCount;

    private bool[] IsSeatBooked = [];

    public CinemaShow(string title, int seatCount)
    {
        Title = title;
        SeatCount = seatCount;
        IsSeatBooked = new bool[seatCount];
        Array.Fill(IsSeatBooked, false);
    }
    public string Title
    {
        get => _title;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Tiitle cannot be empty!", nameof(value));
            }
            _title = value;
        }

    }

    public int SeatCount
    {
        get => _seatCount;
        private set
        {
            if(value < 0)
            {
                throw new ArgumentException("Seat count cannot be negative!", nameof(value));
            }
            _seatCount = value;
        }
    }

    public bool Reserve(int seatNumber)
    {
        if(seatNumber >= 0 && seatNumber <= SeatCount && IsSeatBooked[seatNumber] == false)
        {
            IsSeatBooked[seatNumber] = true;
            return true;
        }
        return false;
    }
    public bool Cancel(int seatNumber)
    {
        if(seatNumber >= 0 && seatNumber <= SeatCount && IsSeatBooked[seatNumber] == true)
        {
            IsSeatBooked[seatNumber] = false;
            return true;
        }
        return false;
    }
    public int GetAvailableSeats()
    {
        int count = 0;
        foreach(bool x in IsSeatBooked)
        {
            if(x == false) count++;
        }
        return count;
    }

    public bool[] GetSeats()
    {
        bool[] copy = new bool[IsSeatBooked.Length];
        Array.Copy(IsSeatBooked, copy, IsSeatBooked.Length);
        return copy;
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
                var cinema1 = new CinemaShow("Adventure", 4);
                Console.WriteLine(cinema1.Reserve(1)); // true
                Console.WriteLine(cinema1.Reserve(3)); // true
                Console.WriteLine(cinema1.Reserve(3)); // false
                Console.WriteLine(cinema1.Reserve(5)); // false
                Console.WriteLine(cinema1.Cancel(1));  // true
                Console.WriteLine(cinema1.Cancel(2));  // false
                cinema1.GetSeats();
                System.Console.WriteLine(cinema1.GetAvailableSeats());

                var cinema2 = new CinemaShow("Adventure", 4);
                System.Console.WriteLine(cinema2.GetAvailableSeats());


            }catch(ArgumentException ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}