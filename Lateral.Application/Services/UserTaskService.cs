using Lateral.Application.Dtos;
using Lateral.Domain.Entities;
using Lateral.Domain.Repositories;

namespace Lateral.Application.Services
{
    public class UserTaskService : IUserTaskService
    {
        private readonly IUserRepository _userRepository;

        public UserTaskService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(id, cancellationToken);
            return user != null ? MapToDto(user) : null;
        }

        public async Task<IReadOnlyCollection<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var users = await _userRepository.GetAllAsync(cancellationToken);
            return users.Select(MapToDto).ToList();
        }

        public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto, CancellationToken cancellationToken = default)
        {
            var existingUser = await _userRepository.GetByEmailAsync(createUserDto.Email, cancellationToken);
            if (existingUser != null)
                throw new InvalidOperationException($"The user with email: '{createUserDto.Email}' exists.");

            var user = new UserTask
            {
                Id = Guid.NewGuid(),
                Name = createUserDto.Name,
                Email = createUserDto.Email
            };

            await _userRepository.AddAsync(user, cancellationToken);
            return MapToDto(user);
        }

        public async Task<UserDto?> UpdateUserAsync(UpdateUserDto updateUserDto, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(updateUserDto.Id, cancellationToken);
            if (user == null)
                return null;

            if (user.Email != updateUserDto.Email)
            {
                var existingUser = await _userRepository.GetByEmailAsync(updateUserDto.Email, cancellationToken);
                if (existingUser != null)
                    throw new InvalidOperationException($"The user with email:'{updateUserDto.Email}' exists.");
            }

            user.Name = updateUserDto.Name;
            user.Email = updateUserDto.Email;

            await _userRepository.UpdateAsync(user, cancellationToken);
            return MapToDto(user);
        }

        private static UserDto MapToDto(UserTask user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }
    }
}
