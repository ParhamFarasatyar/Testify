using System;
using PracticeProject.Domain.BaseInfo.Persons;

namespace PracticeProject.Domain.BaseInfo.Users;

public class User : IEntity
{
    public User(Role role, string email, string password, Person person)
    {
        Role = role;
        Email = email;
        Password = password;
        Person = person ?? throw new ArgumentNullException(nameof(person));
    }

    public User()
    {
    }

    public int Id { get; set; }

    public int PersonId { get; set; }

    public Person Person { get; set; }

    public Role Role { get; set; }
    
    public SkillLevel? SkillLevel { get; set; }
    
    public int? TotalXp { get; set; }
    
    public decimal Rate { get; set; }

    public string Email { get; set; }

    public string Password { get; set; }
}