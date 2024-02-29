using MediatR;
using Microsoft.EntityFrameworkCore;
using NationalPopulationRegister.Application.Exceptions;
using NationalPopulationRegister.Database;

namespace NationalPopulationRegister.Application.Commands;

public class UpdatePersonCommandHandler : IRequestHandler<UpdatePersonCommand>
{
    private readonly DatabaseContext _database;

    public UpdatePersonCommandHandler(DatabaseContext database)
    {
        _database = database;
    }

    public async Task Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
    {
        var entity = await _database.People.FirstOrDefaultAsync(p => p.PersonalIdentifier == request.PersonalIdentifier, cancellationToken: cancellationToken)
                     ?? throw new PersonNotFoundException(request.PersonalIdentifier!);

        if(request.FirstName != null)
            entity.FirstName = request.FirstName;
        
        if(request.LastName != null)
            entity.LastName = request.LastName;
        
        if(request.Age != null)
            entity.Age = (int)request.Age;
        
        if(request.Address != null)
            entity.Address = request.Address;
        
        await _database.SaveChangesAsync(cancellationToken);
    }
}