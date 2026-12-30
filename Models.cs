using Microsoft.EntityFrameworkCore;
namespace CollegeComplaints;

public enum Role { DepartmentHead, Admin }
public enum Submitter { Student, Employee }
public enum Status { New, InProgress, Resolved, Rejected }

public class Department { public int Id { get; set; } public string Name { get; set; } = ""; }

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public Role Role { get; set; }
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
}

public class Complaint
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public Status Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Submitter Type { get; set; }
    public string Name { get; set; } = "";
    public string? StudentNumber { get; set; }
    public byte[]? Image { get; set; }
    public string? ImageType { get; set; }
    public string Code { get; set; } = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(5));
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public List<Reply> Replies { get; set; } = [];
}

public class Reply
{
    public int Id { get; set; }
    public int ComplaintId { get; set; }
    public string Author { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Complaint> Complaints => Set<Complaint>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.UserName).IsUnique();
        b.Entity<Complaint>().HasIndex(c => c.Code).IsUnique();
    }
}

public static class Arabic
{
    public static string Text(this Status s) => s switch
    { Status.New => "جديدة", Status.InProgress => "قيد المعالجة", Status.Resolved => "تم الحل", _ => "مرفوضة" };
    public static string Text(this Role r) => r switch
    { Role.DepartmentHead => "رئيس قسم", _ => "مدير النظام" };
}
