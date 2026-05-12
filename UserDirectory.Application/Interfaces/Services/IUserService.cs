using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserDirectory.Application.DTO_s;

namespace UserDirectory.Application.Interfaces.services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseDto>>
            GetAllAsync();

        Task<UserResponseDto?>
            GetByIdAsync(int id);

        Task<UserResponseDto>
            CreateAsync(CreateUserDto dto);

        Task<bool>
            UpdateAsync(int id, UpdateUserDto dto);

        Task<bool>
            DeleteAsync(int id);
    }
}
