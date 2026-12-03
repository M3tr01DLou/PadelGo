namespace PadelGo.Application.DTOs;

public class CourtTypeDTO
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public bool Active { get; set; } = true;
}