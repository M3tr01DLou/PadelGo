using PadelGo.Domain.Responses;

namespace PadelGo.Application.Interfaces.Services;

public interface IGenericService<TDto> where TDto : class
{
    Task<ActionResponse<TDto>> GetAsync(int id);

    Task<ActionResponse<IEnumerable<TDto>>> GetAsync();

    Task<ActionResponse<TDto>> AddAsync(TDto entity);

    Task<ActionResponse<TDto>> DeleteAsync(int id);

    Task<ActionResponse<TDto>> UpdateAsync(TDto entity);

    //Task<ActionResponse<IEnumerable<T>>> GetAsync(PaginationDTO pagination);

    //Task<ActionResponse<int>> GetTotalRecordsAsync();
}