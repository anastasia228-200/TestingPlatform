using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Requests.Group;
using TestingPlatform.Responses.Group;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly IGroupRepository _groupRepository;
    private readonly IMapper _mapper;

    public GroupsController(IGroupRepository groupRepository, IMapper mapper)
    {
        _groupRepository = groupRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public IActionResult GetAllGroups()
    {
        try
        {
            var groups = _groupRepository.GetAll();
            var response = _mapper.Map<IEnumerable<GroupResponse>>(groups);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetGroupById(int id)
    {
        try
        {
            var group = _groupRepository.GetById(id);
            var response = _mapper.Map<GroupResponse>(group);
            return Ok(response);
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPost]
    public IActionResult CreateGroup([FromBody] CreateGroupRequest request)
    {
        try
        {
            var groupDto = _mapper.Map<Application.Dtos.GroupDto>(request);
            var id = _groupRepository.Create(groupDto);
            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }
        catch (EntityNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateGroup(int id, [FromBody] UpdateGroupRequest request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest(new { message = "ID в URL и в теле запроса не совпадают" });

            var groupDto = _mapper.Map<Application.Dtos.GroupDto>(request);
            _groupRepository.Update(groupDto);
            return NoContent();
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteGroup(int id)
    {
        try
        {
            _groupRepository.Delete(id);
            return NoContent();
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}