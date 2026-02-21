// public class Student(string registrationNumber, string email, string phoneNumber, 
// DateTime dateOfBirth, string courseName)
// {
//     public string FirstName = registrationNumber;
//     public string Email = email;
//     public string PhoneNumber = phoneNumber;
//     public DateTime DateOfBirth = dateOfBirth;
//     public string CourseName = courseName;
//     public string fullName {get; set;}
    


//     public string PrintStudentDetails()
//     {
//         return $"RegistrationNumber: {registrationNumber} Email: {Email} Course Registered: {CourseName} FullName: {fullName}";
//     }

//     public int ValidateStudentAge(DateTime dateOfBirth)
//     {
//         DateTime today = DateTime.UtcNow;
//         int age = today.Year - dateOfBirth.Year;

//         if (dateOfBirth.Date > today.AddYears(-age))
//         {
//             age--;
            
//         }
//         return age;
//     }
// }



public class Student
{
    public string RegistrationNumber { get; set; }
    public string Name { get; set; }
    public string Course { get; set; }

    public Student(string registrationNumber, string name, string course)
    {
        RegistrationNumber = registrationNumber;
        Name = name;
        Course = course;
    }

    public void Display()
    {
        Console.WriteLine($"Reg Number: {RegistrationNumber}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Course: {Course}");
    }
}