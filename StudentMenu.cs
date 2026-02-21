// // Console.WriteLine("1. Register student");
// // Console.WriteLine("2. Find student by registration number");

// // public void FindStudent(Dictionary<string, Student> students)
// // {
// //     Console.Write("Enter Registration Number: ");
// //     string reg = Console.ReadLine();

// //     if (students.ContainsKey(registrationNumber))
// //     {
// //         Student student = students[registrationNumber];
// //         Console.WriteLine($"FullName: {students.fullName}");
// //         Console.WriteLine($"Course: {students.Course}");
// //     }
// //     else
// //     {
// //         Console.WriteLine("Student not found!");
// //     }
// // }

// public class StudentMenu
// {
//     public void Menu()
//     {
//         Console.WriteLine("Welcome to Amty College of Education....");

//         Console.WriteLine("1. Register Student\n2. Get Student by registration number\n3. List of Students\n4. Exit ");
//         int option;

//         while(!int.TryParse(Console.ReadLine(), out option))
//         {
//             Console.Write("Choose valid option! ");
//         }

//         bool run = true;

//         StudentRegistration _studentRegistration = new StudentRegistration();

//         while (run)
//         {
//             switch (option)
//             {
//                 case 1:
//                     _studentRegistration.CreateStudent();
//                     Menu();
//                     break;
//                 case 4:
//                 Console.WriteLine("Thank you for visiting....");
//                 run = false;
//                 break;
//             }
//         }
//     }
// }




using System;
using System.Collections.Generic;

public class StudentRegistration
{
    private Dictionary<string, Student> students 
        = new Dictionary<string, Student>();

    public void AddStudent(Student student)
    {
        if (students.ContainsKey(student.RegistrationNumber))
        {
            Console.WriteLine("Student with this registration number already exists.");
            return;
        }

        students.Add(student.RegistrationNumber, student);
        Console.WriteLine("Student registered successfully!");
    }

    public Student? GetStudentByRegistrationNumber(string registrationNumber)
    {
        if (students.ContainsKey(registrationNumber))
        {
            return students[registrationNumber];
        }

        return null;
    }

    public void DisplayAllStudents()
    {
        foreach (var student in students.Values)
        {
            student.Display();
            Console.WriteLine("-------------------");
        }
    }
}