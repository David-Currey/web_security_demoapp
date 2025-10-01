namespace StudentPortal.Models;

public class Student
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string StudentNumber { get; set; } = "";
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
