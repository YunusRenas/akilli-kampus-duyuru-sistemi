using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Entities;

public sealed class Student : User
{
    public Student(string fullName, string email, string phoneNumber, string studentNumber)
        : base(fullName, email, phoneNumber)
    {
        StudentNumber = studentNumber;
    }

    public override UserType Type => UserType.Student;
    public string StudentNumber { get; private set; }
}
