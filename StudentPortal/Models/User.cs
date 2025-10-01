namespace StudentPortal.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";   // plaintext in Vulnerable mode, bcrypt in Hardened
    public string Role { get; set; } = "student";     // "student" | "admin"
    public Student? Student { get; set; }
}
