using MediatR;
using NationalPopulationRegister.Application.Exceptions;
using NationalPopulationRegister.Database;

namespace NationalPopulationRegister.Application.Commands;

public class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand>
{
    private readonly DatabaseContext _database;

    public CreatePersonCommandHandler(DatabaseContext database)
    {
        _database = database;
    }

    public async Task Handle(CreatePersonCommand request, CancellationToken cancellationToken)
    {
        if(_database.People.Any(p => p.PersonalIdentifier == request.PersonalIdentifier))
            throw new PersonAlreadyExistsException(request.PersonalIdentifier);

        var entity = new PersonEntity
        {
            PersonalIdentifier = request.PersonalIdentifier,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Age = request.Age,
            Address = request.Address
        };

        _database.People.Add(entity);
        await _database.SaveChangesAsync(cancellationToken);
    }
}