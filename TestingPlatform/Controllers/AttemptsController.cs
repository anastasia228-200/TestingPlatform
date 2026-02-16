using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Extensions;
using TestingPlatform.Requests.Attempt;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student")]
public class AttemptsController : ControllerBase
{
    private readonly IAttemptRepository _attemptRepository;
    private readonly IStudentAnswerRepository _studentAnswerRepository;
    private readonly IMapper _mapper;

    public AttemptsController(
        IAttemptRepository attemptRepository,
        IStudentAnswerRepository studentAnswerRepository,
        IMapper mapper)
    {
        _attemptRepository = attemptRepository;
        _studentAnswerRepository = studentAnswerRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Начать попытку прохождения теста
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateAttempt([FromBody] CreateAttemptRequest request)
    {
        try
        {
            var studentId = HttpContext.TryGetUserId();
            
            var attemptDto = _mapper.Map<Application.Dtos.AttemptDto>(request);
            attemptDto.StudentId = studentId;
            
            var id = await _attemptRepository.CreateAsync(attemptDto);
            
            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }
        catch (System.Security.Authentication.AuthenticationException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Завершить попытку
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAttempt(int id, [FromBody] UpdateAttemptRequest request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest(new { message = "ID в URL и в теле запроса не совпадают" });

            var studentId = HttpContext.TryGetUserId();
            
            var attemptDto = _mapper.Map<Application.Dtos.AttemptDto>(request);
            attemptDto.StudentId = studentId;
            
            await _attemptRepository.UpdateAsync(attemptDto);
            
            return Ok();
        }
        catch (System.Security.Authentication.AuthenticationException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Application.Exceptions.EntityNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Добавить ответ студента на вопрос
    /// </summary>
    [HttpPost("answer")]
    public async Task<IActionResult> CreateStudentAnswer([FromBody] CreateStudentAnswerRequest request)
    {
        try
        {
            var studentId = HttpContext.TryGetUserId();
            
            var answerDto = _mapper.Map<Application.Dtos.UserAttemptAnswerDto>(request);
            
            await _studentAnswerRepository.CreateAsync(answerDto);
            
            return StatusCode(StatusCodes.Status201Created, new { message = "Ответ сохранен" });
        }
        catch (System.Security.Authentication.AuthenticationException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Application.Exceptions.EntityNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}
