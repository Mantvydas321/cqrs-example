using MediatR;
using Microsoft.EntityFrameworkCore;
using NationalPopulationRegister.Application.Exceptions;
using NationalPopulationRegister.Database;

namespace NationalPopulationRegister.Application.Queries;

public class PersonQueryHandler: IRequestHandler<PersonQuery, PersonEntity>
{
    private readonly DatabaseContext _database;

    public PersonQueryHandler(DatabaseContext database)
    {
        _database = database;
    }

    public async Task<PersonEntity> Handle(PersonQuery request, CancellationToken cancellationToken)
    {
        return await _database.People.FirstOrDefaultAsync(p => p.PersonalIdentifier == request.PersonalIdentifier, cancellationToken: cancellationToken)
               ?? throw new PersonNotFoundException(request.PersonalIdentifier);
    }
}