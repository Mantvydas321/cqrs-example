namespace NationalPopulationRegister.Application.Exceptions;

public class PersonAlreadyExistsException: Exception
{
    public PersonAlreadyExistsException(string personalIdentifier)
        : base($"Person with personal identifier {personalIdentifier} already exists.")
    {
    }
}