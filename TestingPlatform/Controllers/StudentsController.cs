using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Requests.Student;
using TestingPlatform.Responses.Student;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _studentRepository;
    private readonly IMapper _mapper;

    public StudentsController(IStudentRepository studentRepository, IMapper mapper)
    {
        _studentRepository = studentRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Получить всех студентов
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllStudents()
    {
        try
        {
            var students = await _studentRepository.GetAllAsync();
            var response = _mapper.Map<IEnumerable<StudentResponse>>(students);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Получить студента по ID
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetStudentById(int id)
    {
        try
        {
            var student = await _studentRepository.GetByIdAsync(id);
            var response = _mapper.Map<StudentResponse>(student);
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

    /// <summary>
    /// Создать нового студента
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest request)
    {
        try
        {
            var studentDto = new Application.Dtos.StudentDto
            {
                Phone = request.Phone,
                VkProfileLink = request.VkProfileLink,
                User = new Application.Dtos.UserDto
                {
                    Login = request.Login,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    MiddleName = request.MiddleName,
                    LastName = request.LastName
                }
            };

            var id = await _studentRepository.CreateAsync(studentDto, request.Password);
            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Обновить студента
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
    {
        try
        {
            if (id != request.Id)
                return BadRequest(new { message = "ID в URL и в теле запроса не совпадают" });

            var studentDto = _mapper.Map<Application.Dtos.StudentDto>(request);
            await _studentRepository.UpdateAsync(studentDto);
            return NoContent();
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Удалить студента
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        try
        {
            await _studentRepository.DeleteAsync(id);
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
