using PadelGo.Application.Interfaces.Services;
using PadelGo.Domain.Interfaces.Repositories;
using PadelGo.Domain.Responses;

namespace PadelGo.Application.Implementations.Services;

public class GenericService<TEntity, TDto> : IGenericService<TDto>
    where TEntity : class
    where TDto : class
{
    private readonly IGenericRepository<TEntity> _repository;
    private readonly Func<TEntity, TDto> _toDto;
    private readonly Func<TDto, TEntity> _toEntity;

    public GenericService(
        IGenericRepository<TEntity> repository,
        Func<TEntity, TDto> toDto,
        Func<TDto, TEntity> toEntity)
    {
        _repository = repository;
        _toDto = toDto;
        _toEntity = toEntity;
    }

    public virtual async Task<ActionResponse<TDto>> AddAsync(TDto model)
    {
        var respuesta = await _repository.AddAsync(_toEntity(model));

        if (!respuesta.IsSuccess)
        {
            return new ActionResponse<TDto>
            {
                IsSuccess = respuesta.IsSuccess,
                Message = respuesta.Message,
            };
        }

        return new ActionResponse<TDto>
        {
            IsSuccess = respuesta.IsSuccess,
            Message = respuesta.Message,
            Result = _toDto(respuesta.Result!)
        };
    }

    public virtual async Task<ActionResponse<TDto>> DeleteAsync(int id)
    {
        var respuesta = await _repository.DeleteAsync(id);

        if (!respuesta.IsSuccess)
        {
            return new ActionResponse<TDto>
            {
                IsSuccess = respuesta.IsSuccess,
                Message = respuesta.Message,
            };
        }

        return new ActionResponse<TDto>
        {
            IsSuccess = respuesta.IsSuccess
        };
    }

    public virtual async Task<ActionResponse<IEnumerable<TDto>>> GetAsync()
    {
        var respuesta = await _repository.GetAsync();
        return new ActionResponse<IEnumerable<TDto>>
        {
            IsSuccess = respuesta.IsSuccess,
            Message = respuesta.Message,
            Result = respuesta.Result!.Select(_toDto)
        };
    }

    public virtual async Task<ActionResponse<TDto>> GetAsync(int id)
    {
        var respuesta = await _repository.GetAsync(id);

        if (!respuesta.IsSuccess)
        {
            return new ActionResponse<TDto>
            {
                IsSuccess = respuesta.IsSuccess,
                Message = respuesta.Message,
            };
        }

        return new ActionResponse<TDto>
        {
            IsSuccess = respuesta.IsSuccess
        };
    }

    public virtual async Task<ActionResponse<TDto>> UpdateAsync(TDto model)
    {
        var respuesta = await _repository.UpdateAsync(_toEntity(model));

        if (!respuesta.IsSuccess)
        {
            return new ActionResponse<TDto>
            {
                IsSuccess = respuesta.IsSuccess,
                Message = respuesta.Message,
            };
        }

        return new ActionResponse<TDto>
        {
            IsSuccess = respuesta.IsSuccess,
            Message = respuesta.Message,
            Result = _toDto(respuesta.Result!)
        };
    }

    //public virtual async Task<ActionResponse<IEnumerable<T>>> GetAsync(PaginationDTO pagination) => await _repository.GetAsync(pagination);

    //public virtual async Task<ActionResponse<int>> GetTotalRecordsAsync() => await _repository.GetTotalRecordsAsync();
}