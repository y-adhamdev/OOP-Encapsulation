using System.Threading.Tasks.Dataflow;
using Microsoft.VisualBasic;

class GradeBook
{
    private  string _studentName = string.Empty;
    private int[] _grades = [];

    public GradeBook(string name, int[] grades)
    {
        StudentName = name;
        Grades = grades;
    }
    public string StudentName
    {
        get => _studentName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Student name cannot be empty!", nameof(value));
            }
            _studentName = value;
        }
    }

    public int[] Grades
    {
        set
        {
            if(value == null)
            {
                throw new ArgumentException("Grades cannot be empty!");
            }
            for(int i = 0; i < value.Length; i++)
            {
                if(value[i] < 0 || value[i] > 100)
                {
                    throw new ArgumentOutOfRangeException("Grades must be between 0 and 100", nameof(value));
                }
            }
             _grades = new int[value.Length];
            Array.Copy(value, _grades, value.Length);
        } 
    }

    public bool TryUpdateGrade(int index, int grade)
    {
        if(index >= 0 && _grades.Length > index && grade >= 0 && grade <= 100)
        {
            _grades[index] = grade;
            return true;
        }
        return false;
    }

    public int[] GetGrades()
    {
        int[] copy = new int[_grades.Length];
        Array.Copy(_grades, copy, _grades.Length);
        
        // for(int i = 0; i < copy.Length; i++)
        // {
        //     Console.Write(copy[i] + " ");
        // }
        // System.Console.WriteLine();
        
        return copy;
    }

    public int GetAverage()
    {
        if(_grades.Length == 0)
        {
            return 0;
        }
         
        int sum = 0;
        for(int i = 0; i < _grades.Length; i++)
        {
            sum += _grades[i]; 
        }
        return sum / _grades.Length;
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
                int[] grades = [];

                var gradeBook1 = new GradeBook("Ali", grades);
                System.Console.WriteLine(gradeBook1.GetAverage());
                // grades[0] = 0;

                // int[] result = gradeBook1.GetGrades();
                // result[1] = 0;

                // Console.WriteLine(gradeBook1.TryUpdateGrade(1, 100)); // true
                // Console.WriteLine(gradeBook1.TryUpdateGrade(3, 50));  // false
                // Console.WriteLine(gradeBook1.TryUpdateGrade(0, 101)); // false

            }
            catch(ArgumentOutOfRangeException ex)
            {
                System.Console.WriteLine(ex.Message);
            }catch(ArgumentException ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}