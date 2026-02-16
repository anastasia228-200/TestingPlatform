using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Interfaces;

public interface IUserRepository
{
    List<UserDto> GetAll();
    UserDto GetById(int id);
    int Create(UserDto userDto);
    void Update(UserDto userDto);
    void Delete(int id);
}