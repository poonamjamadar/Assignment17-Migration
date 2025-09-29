using System;
using Assignment17_Migration.Data;
using Assignment17_Migration.Model;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        var connectionString = "server=localhost;database=Assignment17DB;user=root;password=pooni;";
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 37));
        optionsBuilder.UseMySql(connectionString, serverVersion);

        using (var context = new AppDbContext(optionsBuilder.Options))
        {
            // ✅ Employees data
            context.Employees.Add(new Employee { Name = "Amit Sharma", Designation = "Developer" });
            context.Employees.Add(new Employee { Name = "Neha Patil", Designation = "Manager" });

            // ✅ Students data
            context.Students.Add(new Student { Name = "Riya Singh", Course = "Computer Science" });
            context.Students.Add(new Student { Name = "Rahul Joshi", Course = "Electronics" });

            // ✅ Users data
            context.Users.Add(new User { Email = "poonam@example.com", PasswordHash = "123456", Role = "Admin" });
            context.Users.Add(new User { Email = "raj@example.com", PasswordHash = "abcdef", Role = "User" });

            // Save changes to database
            context.SaveChanges();

            Console.WriteLine("✅ Data inserted successfully!");
        }
    }
}

