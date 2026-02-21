
class Program
{
    public void Main()
    {
        StudentRegistration registration = new StudentRegistration();

        bool running = true;

        while (running)
        {
            Console.WriteLine("Welcome to Amty College of Education....");
            Console.WriteLine("\n===== STUDENT REGISTRATION SYSTEM =====");
            Console.WriteLine("1. Register Student");
            Console.WriteLine("2. Find Student by Registration Number");
            Console.WriteLine("3. Display All Students");
            Console.WriteLine("4. Exit");

            Console.Write("Choose option: ");

            // Prevent crash if user enters wrong input
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    RegisterStudent(registration);
                    break;

                case 2:
                    FindStudent(registration);
                    break;

                case 3:
                    registration.DisplayAllStudents();
                    break;

           
                case 4:
                    running = false;
                    Console.WriteLine("Thank you for visiting.....");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void RegisterStudent(StudentRegistration registration)
    {
        Console.Write("Enter Registration Number: ");
        string registrationNumber = Console.ReadLine()!;

        Console.Write("Enter Name: ");
        string name = Console.ReadLine()!;

        Console.Write("Enter Course: ");
        string course = Console.ReadLine()!;

        Student student = new Student(registrationNumber, name, course);
        registration.AddStudent(student);
    }

    static void FindStudent(StudentRegistration registration)
    {
        Console.Write("Enter Registration Number: ");
        string registrationNumber = Console.ReadLine()!;


        Student student = registration.GetStudentByRegistrationNumber(registrationNumber);


        if (student != null)
        {
            Console.WriteLine("\n--- Student Found ---");
            student.Display();
        }
        else
        {
            Console.WriteLine("Student not found!");
        }
    }
}