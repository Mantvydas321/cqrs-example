using MediatR;
using Microsoft.EntityFrameworkCore;
using NationalPopulationRegister.Application.Exceptions;
using NationalPopulationRegister.Database;

namespace NationalPopulationRegister.Application.Commands;

public class DeletePersonCommandHandler : IRequestHandler<DeletePersonCommand>
{
    private readonly DatabaseContext _database;

    public DeletePersonCommandHandler(DatabaseContext database)
    {
        _database = database;
    }

    public async Task Handle(DeletePersonCommand request, CancellationToken cancellationToken)
    {
        var entity = await _database.People.FirstOrDefaultAsync(p => p.PersonalIdentifier == request.PersonalIdentifier, cancellationToken: cancellationToken)
                     ?? throw new PersonNotFoundException(request.PersonalIdentifier);

        _database.People.Remove(entity);
        await _database.SaveChangesAsync(cancellationToken);
    }
}