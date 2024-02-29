namespace NationalPopulationRegister.Application.Exceptions;

public class PersonNotFoundException: Exception
{
    public PersonNotFoundException(string personalIdentifier)
        : base($"Person with personal identifier {personalIdentifier} was not found.")
    {
    }
}