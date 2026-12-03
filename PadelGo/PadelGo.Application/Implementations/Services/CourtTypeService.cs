using PadelGo.Application.DTOs;
using PadelGo.Application.Interfaces.Services;
using PadelGo.Application.Mappings;
using PadelGo.Domain.Entities;
using PadelGo.Domain.Interfaces.Repositories;

namespace PadelGo.Application.Implementations.Services;

public class CourtTypeService : GenericService<CourtType, CourtTypeDTO>, ICourtTypeService
{
    private readonly ICourtTypeRepository _courtTypeRepository;

    public CourtTypeService(ICourtTypeRepository courtTypeRepository)
        : base(
            courtTypeRepository,
            entity => entity.ToDto(),
            dto => dto.ToEntity()
        )
    {
        _courtTypeRepository = courtTypeRepository;
    }
}