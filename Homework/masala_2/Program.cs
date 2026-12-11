class StudySession
{
    private string _topic = string.Empty;
    private int _plannedMinutes;
    public int SpentMinutes{get; private set;} = 0;

    public StudySession(string topic, int plannedMinutes)
    {
        Topic = topic;
        PlannedMinutes = plannedMinutes;
    }

    public string Topic
    {
        get => _topic;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Topic cannot be empty!");
            }
            _topic = value;
        }
    }

    public int PlannedMinutes
    {
        get => _plannedMinutes;
        set
        {
            if(value < 10 || value > 120 || value < SpentMinutes)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Duration must be between 10 and 120!");
            }
            _plannedMinutes = value;
        }
    }

    public bool RecordMinutes(int minutes)
    {
        if(minutes > 0 && SpentMinutes+minutes <= PlannedMinutes)
        {
            SpentMinutes += minutes;
            return true;
        }
        return false;
    }

    public int GetRemainingMinutes()
    {
        return Math.Abs(PlannedMinutes - SpentMinutes);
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
                var session1 = new StudySession("C#", 40);
                System.Console.WriteLine(session1.RecordMinutes(25)); // true
                System.Console.WriteLine(session1.RecordMinutes(20)); // false
                session1.PlannedMinutes = 60; // true
                System.Console.WriteLine($"Plan: {session1.PlannedMinutes}");
                System.Console.WriteLine($"Spent: {session1.SpentMinutes}");
                // session1.PlannedMinutes = 20; // false
                System.Console.WriteLine(session1.RecordMinutes(35)); // 
                System.Console.WriteLine(session1.GetRemainingMinutes());
            }
            catch(ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}