using PadelGo.Application.DTOs;
using PadelGo.Domain.Entities;

namespace PadelGo.Application.Mappings;

public static class CourtTypeMapping
{
    public static CourtTypeDTO ToDto(this CourtType entidad)
    {
        return new CourtTypeDTO
        {
            Id = entidad.Id,
            Type = entidad.Type,
            Active = entidad.Active
        };
    }

    public static CourtType ToEntity(this CourtTypeDTO dto)
    {
        return new CourtType
        {
            Id = dto.Id,
            Type = dto.Type,
            Active = dto.Active
        };
    }
}