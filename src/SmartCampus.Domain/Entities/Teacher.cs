using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Entities;

public sealed class Teacher : User
{
    public Teacher(string fullName, string email, string phoneNumber, string department)
        : base(fullName, email, phoneNumber)
    {
        Department = department;
    }

    public override UserType Type => UserType.Teacher;
    public string Department { get; private set; }
}
