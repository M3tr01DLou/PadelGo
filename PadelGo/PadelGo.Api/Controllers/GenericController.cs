using Microsoft.AspNetCore.Mvc;
using PadelGo.Application.Interfaces.Services;
using PadelGo.Domain.Interfaces.Repositories;

namespace PadelGo.Api.Controllers;

public class GenericController<TDto> : Controller where TDto : class
{
    private readonly IGenericService<TDto> _service;

    public GenericController(IGenericService<TDto> service)
    {
        _service = service;
    }

    [HttpGet]
    public virtual async Task<IActionResult> GetAsync()
    {
        var action = await _service.GetAsync();
        if (action.IsSuccess)
        {
            return Ok(action.Result);
        }
        return BadRequest();
    }

    [HttpGet("{id}")]
    public virtual async Task<IActionResult> GetAsync(int id)
    {
        var action = await _service.GetAsync(id);
        if (action.IsSuccess)
        {
            return Ok(action.Result);
        }
        return NotFound();
    }

    [HttpPost]
    public virtual async Task<IActionResult> PostAsync(TDto model)
    {
        var action = await _service.AddAsync(model);
        if (action.IsSuccess)
        {
            return Ok(action.Result);
        }
        return BadRequest(action.Message);
    }

    [HttpPut]
    public virtual async Task<IActionResult> PutAsync(TDto model)
    {
        var action = await _service.UpdateAsync(model);
        if (action.IsSuccess)
        {
            return Ok(action.Result);
        }
        return BadRequest(action.Message);
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> DeleteAsync(int id)
    {
        var action = await _service.DeleteAsync(id);
        if (action.IsSuccess)
        {
            return NoContent();
        }
        return BadRequest(action.Message);
    }

    //[HttpGet("Paginated")]
    //public virtual async Task<IActionResult> GetAsync([FromQuery] PaginationDTO pagination)
    //{
    //    var action = await _repository.GetAsync(pagination);
    //    if (action.IsSuccess)
    //    {
    //        return Ok(action.Result);
    //    }
    //    return BadRequest();
    //}

    //[HttpGet("TotalPages")]
    //public virtual async Task<IActionResult> GetTotalPagesAsync([FromQuery] PaginationDTO pagination)
    //{
    //    var action = await _repository.GetTotalPagesAsync(pagination);
    //    if (action.IsSuccess)
    //    {
    //        return Ok(action.Result);
    //    }
    //    return BadRequest();
    //}
}