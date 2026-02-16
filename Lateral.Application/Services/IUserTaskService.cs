using Lateral.Application.Dtos;

namespace Lateral.Application.Services
{
    public interface IUserTaskService
    {
        public Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        public Task<IReadOnlyCollection<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);

        public Task<UserDto> CreateUserAsync(CreateUserDto createUserDto, CancellationToken cancellationToken = default);

        public Task<UserDto?> UpdateUserAsync(UpdateUserDto updateUserDto, CancellationToken cancellationToken = default);
    }
}
