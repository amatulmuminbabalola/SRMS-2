// public void RegisterStudent(Dictionary<string, Student> students)
// {
//     Student student = new Student();

//     Console.Write("Enter Registration Number: ");
//     students.registrationNumber = Console.ReadLine();

//     Console.Write("Enter Name: ");
//     students.fullName = Console.ReadLine();

//     Console.Write("Enter Course: ");
//     students.course = Console.ReadLine();

//     students.Add(student.registrationNumber);
// }


// using System.Globalization;

// public class StudentRegistration
// {
//     List<Student> studentDb = new List<Student>();
//     public void CreateStudent()
//     {
//         Console.Write("Enter your RegistrationNumber: ");
//         string registrationNumber = Console.ReadLine()!;

//         Console.Write("Enter your email: ");
//         string email = Console.ReadLine()!;

//         Console.Write("Enter your phonenumber: ");
//         string phoneNumber = Console.ReadLine()!;

//         Console.Write("Enter your prefered course name: ");
//         string course = Console.ReadLine()!;

//         Console.Write("Enter your date of birth(e.g 15/06/1990): ");
//         string dateofBirthString = Console.ReadLine()!;
//         var format = "dd/MM/yyyy";
//         DateTime dateOfBirth = DateTime.ParseExact(dateofBirthString, format, CultureInfo.InvariantCulture);



//         Student student = new Student(
//             registrationNumber,
//             email,
//             phoneNumber,
//             dateOfBirth,
//             course
//             );
        
//         student. fullName = GeneratefullName(course);
        
//         string message = "";
//         int age = student.ValidateStudentAge(dateOfBirth);

//         while(age < 18)
//         {
//             Console.WriteLine("Sorry!, You Cannot proceed due to your minority");
//             return;
//         }
//         studentDb.Add(student);
//         message = studentDb.Any() ? $"Congratulations! You have successfully registered. \nDetails: {student.PrintStudentDetails()}"
//         : "Unable to register";
        
//         Console.WriteLine(message);
        
//         return;

//     }


//     private string GeneratefullName(string courseName)
//     {
//         string firstLetter = courseName.Substring(0, 1);
//         string lastLetter = courseName.Substring(courseName.Length - 1, 1);

//         string regNo =  $"{firstLetter}{lastLetter}-" + Guid.NewGuid().ToString().Substring(0, 7).Replace("-", "").Trim();
//         return regNo.ToUpper();
//     }
// }