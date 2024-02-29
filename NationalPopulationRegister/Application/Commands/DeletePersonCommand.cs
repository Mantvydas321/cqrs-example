using MediatR;

namespace NationalPopulationRegister.Application.Commands;

public class DeletePersonCommand: IRequest
{
    public required string PersonalIdentifier { get; set; }
}