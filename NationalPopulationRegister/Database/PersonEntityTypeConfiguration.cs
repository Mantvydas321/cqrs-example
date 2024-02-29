using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NationalPopulationRegister.Database;

public class PersonEntityTypeConfiguration: IEntityTypeConfiguration<PersonEntity>
{
    public void Configure(EntityTypeBuilder<PersonEntity> builder)
    {
        builder.HasKey(s => s.PersonalIdentifier);
        builder.Property(s => s.PersonalIdentifier).ValueGeneratedNever();

        builder.Property(s => s.FirstName).IsRequired();
        builder.Property(s => s.LastName).IsRequired();
        builder.Property(s => s.Age).IsRequired();
        
        builder.OwnsOne(s => s.Address);
    }
}