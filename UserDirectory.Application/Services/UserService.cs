using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserDirectory.Application.DTO_s;
using UserDirectory.Application.Interfaces.Repositories;
using UserDirectory.Application.Interfaces.services;
using UserDirectory.Core.Models;

namespace UserDirectory.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        private readonly IMapper _mapper;

        public UserService(
            IUserRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserResponseDto>>
            GetAllAsync()
        {
            var users =
                await _repository.GetAllAsync();

            return _mapper.Map
                <IEnumerable<UserResponseDto>>(users);
        }

        public async Task<UserResponseDto?>
            GetByIdAsync(int id)
        {
            var user =
                await _repository.GetByIdAsync(id);

            if (user == null)
                return null;

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto>
            CreateAsync(CreateUserDto dto)
        {
            var user =
                _mapper.Map<User>(dto);

            var createdUser =
                await _repository.CreateAsync(user);

            return _mapper.Map<UserResponseDto>(
                createdUser);
        }

        public async Task<bool>
            UpdateAsync(int id, UpdateUserDto dto)
        {
            var user =
                await _repository.GetByIdAsync(id);

            if (user == null)
                return false;

            user.Name = dto.Name;
            user.Age = dto.Age;
            user.City = dto.City;
            user.State = dto.State;
            user.Pincode = dto.Pincode;

            await _repository.UpdateAsync(user);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user =
                await _repository.GetByIdAsync(id);

            if (user == null)
                return false;

            await _repository.DeleteAsync(user);

            return true;
        }


    }
}
