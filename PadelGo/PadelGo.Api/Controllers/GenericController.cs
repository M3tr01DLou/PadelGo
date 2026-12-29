using Microsoft.AspNetCore.Mvc;
using PadelGo.Application.Interfaces.Services;

namespace PadelGo.Api.Controllers;

public class GenericController<T> : Controller where T : class
{
    private readonly IGenericService<T> _service;

    public GenericController(IGenericService<T> service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public virtual async Task<IActionResult> PostAsync(T model)
    {
        var action = await _service.AddAsync(model);
        if (action.IsSuccess)
        {
            return Ok(action.Result);
        }
        return BadRequest(action.Message);
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public virtual async Task<IActionResult> PutAsync(T model)
    {
        var action = await _service.UpdateAsync(model);
        if (action.IsSuccess)
        {
            return Ok(action.Result);
        }
        return BadRequest(action.Message);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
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