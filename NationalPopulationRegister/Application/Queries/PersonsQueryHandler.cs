using MediatR;
using Microsoft.EntityFrameworkCore;
using NationalPopulationRegister.Database;

namespace NationalPopulationRegister.Application.Queries;

public class PersonsQueryHandler : IRequestHandler<PersonsQuery, List<PersonEntity>>
{
    private readonly DatabaseContext _database;

    public PersonsQueryHandler(DatabaseContext database)
    {
        _database = database;
    }

    public async Task<List<PersonEntity>> Handle(PersonsQuery request, CancellationToken cancellationToken)
    {
        return await _database.People
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);
    }
}