using MediatR;
using NationalPopulationRegister.Model;

namespace NationalPopulationRegister.Application.Commands;

public class CreatePersonCommand: IRequest
{
    public required string PersonalIdentifier { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required int Age { get; set; }
    public required Address Address { get; set; }
}