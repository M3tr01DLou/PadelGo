using PadelGo.Domain.Entities;
using PadelGo.Domain.Interfaces.Repositories;
using PadelGo.Infraestructure.Data;

namespace PadelGo.Infraestructure.Implementations;

public class CourtTypeRepository : GenericRepository<CourtType>, ICourtTypeRepository
{
    private readonly DataContext _context;

    public CourtTypeRepository(DataContext context) : base(context)
    {
        _context = context;
    }
}