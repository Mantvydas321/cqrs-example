using System.Net;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NationalPopulationRegister.Application.Commands;
using NationalPopulationRegister.Application.Exceptions;
using NationalPopulationRegister.Application.Queries;
using NationalPopulationRegister.Database;

namespace NationalPopulationRegister.Controllers;

[Route("api/v1/persons")]
[ApiController]
public class PersonController : ControllerBase
{
    private readonly IMediator _mediator;

    public PersonController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PersonEntity>), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> ListPersons([FromQuery] PersonsQuery query)
    {
        var persons = await _mediator.Send(query);
        return Ok(persons);
    }

    [HttpGet("{personalIdentifier}")]
    [ProducesResponseType(typeof(PersonEntity), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetPerson(string personalIdentifier)
    {
        try
        {
            var person = await _mediator.Send(new PersonQuery() { PersonalIdentifier = personalIdentifier });
            return Ok(person);
        }
        catch (PersonNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.Conflict)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> CreatePerson(CreatePersonCommand command)
    {
        try
        {
            await _mediator.Send(command);
            return Created("/api/v1/persons/" + command.PersonalIdentifier, null);
        }
        catch (PersonAlreadyExistsException)
        {
            return Conflict();
        }
    }

    [HttpPut("{personalIdentifier}")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> UpdatePerson(string personalIdentifier, UpdatePersonCommand command)
    {
        command.PersonalIdentifier = personalIdentifier;
        try
        {
            await _mediator.Send(command);
            return Ok();
        }
        catch (PersonNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{personalIdentifier}")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> DeletePerson(string personalIdentifier)
    {
        try
        {
            await _mediator.Send(new DeletePersonCommand() { PersonalIdentifier = personalIdentifier });
            return Ok();
        }
        catch (PersonNotFoundException)
        {
            return NotFound();
        }
    }
}