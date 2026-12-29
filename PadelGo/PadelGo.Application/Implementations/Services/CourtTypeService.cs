using PadelGo.Application.Interfaces.Services;
using PadelGo.Domain.Entities;
using PadelGo.Domain.Interfaces.Repositories;

namespace PadelGo.Application.Implementations.Services;

public class CourtTypeService : GenericService<CourtType>, ICourtTypeService
{
    public CourtTypeService(IGenericRepository<CourtType> repository) : base(repository)
    {
    }
}