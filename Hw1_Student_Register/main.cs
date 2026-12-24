using System; 

class Program
{
    static void Main(string [] args)
    {
        Console.WriteLine("Enter A student name plz:");
        string name = Console.ReadLine();
        
        Console.WriteLine("Enter The score of student 0-100:");
        string input = Console.ReadLine();
        
        if (int.TryParse(input, out int score))
        {
            // الطالب الأول من مدخلات المستخدم
            Student s1 = new Student(name, score);

            Console.WriteLine("\n-------------------\n");

            // الطالب الثاني
            Student s2 = new Student("Sarya yahya", 100);
        }
        else
        {
            Console.WriteLine("Invalid score format!");
        }
    }
}

// 1. Abstract class Person
public abstract class Person
{
    protected string name; // 1 protected field
    
    public Person(string name)
    {
        this.name = name;
    }
    
    public abstract void Description(); // Abstract Method with no body
}

// 5. Delegate declaration
public delegate void MarkHandler(string msg);

// 2. Class Student : Person
public class Student : Person
{
    // 5. Event declaration named OnMarkAdded
    public event MarkHandler OnMarkAdded;

    private int mark; 

    // Auto-Property / Full Property with Validation (0-100)
    public int Mark
    {
        get { return mark; }
        set
        {
            if (value >= 0 && value <= 100)
            {
                mark = value;
                
                // 1. إطلاق الحدث وطباعة رسالة الإضافة
                if (OnMarkAdded != null)
                {
                    OnMarkAdded("Mark is Added!!");
                }

                // 2. طباعة اسم الطالب وعلامته تلقائياً
                Description();
            }
            else
            {
                Console.WriteLine("The score that entered is not acceptable");
            }
        }
    }

    // 3. Constructor on Student that calls the base constructor
    public Student(string name, int mark) : base(name)
    {
        // 1. الاشتراك بالحدث أولاً
        this.OnMarkAdded += DisplayMessage; 

        // 2. إسناد العلامة ثانياً (هذا سيقوم بتشغيل الـ Event وطباعة الوصف تلقائياً)
        this.Mark = mark; 
    }

    // 4. Override Description() prints name + mark
    public override void Description()
    {
        Console.WriteLine("The Student name is : " + base.name + " His Mark is " + mark);
    }

    // Subscriber Method
    public void DisplayMessage(string msg)
    {
        Console.WriteLine(msg);
    }
}