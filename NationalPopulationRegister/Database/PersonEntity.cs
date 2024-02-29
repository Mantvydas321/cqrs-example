using NationalPopulationRegister.Model;

namespace NationalPopulationRegister.Database;

public class PersonEntity
{
    public required string PersonalIdentifier { get; init; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required int Age { get; set; }
    public required Address Address { get; set; }
    
    public string FullName => $"{FirstName} {LastName}";
}