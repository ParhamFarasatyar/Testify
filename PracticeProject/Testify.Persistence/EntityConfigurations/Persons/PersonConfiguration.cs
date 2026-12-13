using System.Data.Entity.ModelConfiguration;
using Testify.Domain.BaseInfo.Persons;

namespace Testify.Persistence.EntityConfigurations.Persons;

public class PersonConfiguration : EntityTypeConfiguration<Person>
{
    public PersonConfiguration()
    {
        ToTable("Persons");

        HasKey(p => p.Id);

        Property(p => p.FirstName).IsRequired().HasMaxLength(100);

        Property(p => p.LastName).IsOptional().HasMaxLength(100);

        Property(p => p.Age).IsRequired();
    }
}