using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Requests.Answer;
using TestingPlatform.Responses.Answer;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnswersController : ControllerBase
{
    private readonly IAnswerRepository _answerRepository;
    private readonly IMapper _mapper;

    public AnswersController(IAnswerRepository answerRepository, IMapper mapper)
    {
        _answerRepository = answerRepository;
        _mapper = mapper;
    }

    [HttpGet("question/{questionId:int}")]
    public async Task<IActionResult> GetAnswersByQuestionId(int questionId)
    {
        try
        {
            var answers = await _answerRepository.GetAllByQuestionIdAsync(questionId);
            var response = _mapper.Map<IEnumerable<AnswerResponse>>(answers);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAnswerById(int id)
    {
        try
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            var response = _mapper.Map<AnswerResponse>(answer);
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
    public async Task<IActionResult> CreateAnswer([FromBody] CreateAnswerRequest request)
    {
        try
        {
            var answerDto = _mapper.Map<Application.Dtos.AnswerDto>(request);
            var id = await _answerRepository.CreateAsync(answerDto);
            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAnswer(int id, [FromBody] UpdateAnswerRequest request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest(new { message = "ID в URL и в теле запроса не совпадают" });

            var answerDto = _mapper.Map<Application.Dtos.AnswerDto>(request);
            await _answerRepository.UpdateAsync(answerDto);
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
    public async Task<IActionResult> DeleteAnswer(int id)
    {
        try
        {
            await _answerRepository.DeleteAsync(id);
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