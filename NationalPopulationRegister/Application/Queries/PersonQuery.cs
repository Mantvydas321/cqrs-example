using MediatR;
using NationalPopulationRegister.Database;

namespace NationalPopulationRegister.Application.Queries;

public class PersonQuery: IRequest<PersonEntity>
{
    public required string PersonalIdentifier { get; set; }
}