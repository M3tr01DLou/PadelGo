using Microsoft.AspNetCore.Mvc;
using PadelGo.Application.DTOs;
using PadelGo.Application.Interfaces.Services;
using PadelGo.Domain.Entities;

namespace PadelGo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourtTypesController : GenericController<CourtType>
{
    public CourtTypesController(IGenericService<CourtType> service) : base(service)
    {
    }
}