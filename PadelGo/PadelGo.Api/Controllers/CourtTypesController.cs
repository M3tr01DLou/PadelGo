using Microsoft.AspNetCore.Mvc;
using PadelGo.Application.DTOs;
using PadelGo.Application.Interfaces.Services;

namespace PadelGo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourtTypesController : GenericController<CourtTypeDTO>
{
    private readonly ICourtTypeService _courtTypeService;

    public CourtTypesController(ICourtTypeService courtTypeService) : base(courtTypeService)
    {
        _courtTypeService = courtTypeService;
    }
}