using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Requests.Test;
using TestingPlatform.Responses.Test;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestsController : ControllerBase
{
    private readonly ITestRepository _testRepository;
    private readonly IMapper _mapper;

    public TestsController(ITestRepository testRepository, IMapper mapper)
    {
        _testRepository = testRepository;
        _mapper = mapper;
    }

    [HttpGet("manage")]
    public async Task<IActionResult> GetAllTestsForManage(
        [FromQuery] bool? isPublic = null,
        [FromQuery] List<int>? groupIds = null,
        [FromQuery] List<int>? studentIds = null)
    {
        try
        {
            var tests = await _testRepository.GetAllAsync(
                isPublic, 
                groupIds ?? new List<int>(), 
                studentIds ?? new List<int>());
            var response = _mapper.Map<IEnumerable<TestResponse>>(tests);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}/manage")]
    public async Task<IActionResult> GetTestByIdForManage(int id)
    {
        try
        {
            var test = await _testRepository.GetByIdAsync(id);
            var response = _mapper.Map<TestForManagerResponse>(test);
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

    [HttpGet("student/{studentId:int}")]
    public async Task<IActionResult> GetTestsForStudent(int studentId)
    {
        try
        {
            var tests = await _testRepository.GetAllForStudent(studentId);
            var response = _mapper.Map<IEnumerable<TestForStudentResponse>>(tests);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("recent")]
    public async Task<IActionResult> GetRecentTests([FromQuery] int count = 5)
    {
        try
        {
            var tests = await _testRepository.GetTopRecentAsync(count);
            var response = _mapper.Map<IEnumerable<TestResponse>>(tests);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateTest([FromBody] CreateTestRequest request)
    {
        try
        {
            var testDto = _mapper.Map<Application.Dtos.TestDto>(request);
            var id = await _testRepository.CreateAsync(testDto);
            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTest(int id, [FromBody] UpdateTestRequest request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest(new { message = "ID в URL и в теле запроса не совпадают" });

            var testDto = _mapper.Map<Application.Dtos.TestDto>(request);
            await _testRepository.UpdateAsync(testDto);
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
    public async Task<IActionResult> DeleteTest(int id)
    {
        try
        {
            await _testRepository.DeleteAsync(id);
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