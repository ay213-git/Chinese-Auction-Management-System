
using Microsoft.Extensions.Logging;
using projectApi.BLL.interfaces;
using projectApi.DAL.interfaces;
using EF_core.Models;
using EF_core.Models.DTO;
using AutoMapper;
using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static projectApi.BLL.GiftBLL;

namespace projectApi.BLL
{
    public class UserBLL : IUserBLL
    {
        private readonly IUserDal _userDal;
        private readonly IMapper _mapper;
        private readonly ILogger<UserBLL> _logger;

        public UserBLL(IUserDal userDal, IMapper mapper, ILogger<UserBLL> logger)
        {
            _userDal = userDal;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<UserDTO>> GetAll()
        {
            try
            {
                _logger.LogInformation("Attempting to fetch all users.");

                var users = await _userDal.GetAll();
                var userDTOs = _mapper.Map<List<UserDTO>>(users);

                _logger.LogInformation("Successfully fetched all users. Total users: {UserCount}", userDTOs.Count);
                return userDTOs;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while fetching all users. Error: {ErrorMessage}", ex.Message);
                throw new CustomException("Error fetching all users", ex);
            }
        }

        public async Task<UserDTO?> GetById(int id)
        {
            try
            {
                _logger.LogInformation("Attempting to fetch user with ID: {UserId}", id);

                var user = await _userDal.GetById(id);
                if (user == null)
                {
                    _logger.LogWarning("User with ID: {UserId} not found.", id);
                    return null;
                }

                var userDTO = _mapper.Map<UserDTO>(user);
                _logger.LogInformation("Successfully fetched user with ID: {UserId}", id);

                return userDTO;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while fetching user with ID: {UserId}. Error: {ErrorMessage}", id, ex.Message);
                throw new CustomException("Error fetching user by ID", ex);
            }
        }

        private async Task<bool> EmailExists(string email)
        {
            var existingUser = await _userDal.GetByEmail(email);
            return existingUser != null;
        }

        public async Task Create(UserDTO userDTO)
        {
            try
            {
                _logger.LogInformation("Attempting to create new user with email: {UserEmail}", userDTO.Email);

                if (await EmailExists(userDTO.Email))
                {
                    _logger.LogWarning("Email {UserEmail} already exists.", userDTO.Email);
                    throw new InvalidOperationException("Email already exists");
                }

                var user = _mapper.Map<User>(userDTO);
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDTO.Password);
                //user.Role = "user";

                await _userDal.Add(user);
                _logger.LogInformation("Successfully created user with email: {UserEmail}", userDTO.Email);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError("Validation error while creating user with email: {UserEmail}. Error: {ErrorMessage}", userDTO.Email, ex.Message);
                throw new CustomException("Email already exists", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while creating user with email: {UserEmail}. Error: {ErrorMessage}", userDTO.Email, ex.Message);
                throw new CustomException("Error creating user", ex);
            }
        }

        public async Task Update(UserDTO userDTO)
        {
            try
            {
                _logger.LogInformation("Attempting to update user with ID: {UserId}", userDTO.Id);

                var user = await _userDal.GetById(userDTO.Id);
                if (user == null)
                {
                    _logger.LogWarning("User with ID: {UserId} not found for update.", userDTO.Id);
                    throw new InvalidOperationException("User not found");
                }

                _mapper.Map(userDTO, user);

                if (!string.IsNullOrEmpty(userDTO.Password))
                {
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDTO.Password);
                }

                await _userDal.Update(user);
                _logger.LogInformation("Successfully updated user with ID: {UserId}", userDTO.Id);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError("Validation error while updating user with ID: {UserId}. Error: {ErrorMessage}", userDTO.Id, ex.Message);
                throw new CustomException("User not found", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while updating user with ID: {UserId}. Error: {ErrorMessage}", userDTO.Id, ex.Message);
                throw new CustomException("Error updating user", ex);
            }
        }

        public async Task Delete(int id)
        {
            try
            {
                _logger.LogInformation("Attempting to delete user with ID: {UserId}", id);

                await _userDal.Delete(id);
                _logger.LogInformation("Successfully deleted user with ID: {UserId}", id);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while deleting user with ID: {UserId}. Error: {ErrorMessage}", id, ex.Message);
                throw new CustomException("Error deleting user", ex);
            }
        }

        public async Task<User?> ValidateLogin(string email, string password)
        {
            try
            {
                _logger.LogInformation("Attempting to validate login for email: {UserEmail}", email);

                var user = await _userDal.GetByEmail(email);
                if (user == null)
                {
                    _logger.LogWarning("Login failed. User with email: {UserEmail} not found.", email);
                    return null;
                }

                bool verified = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
                if (!verified)
                {
                    _logger.LogWarning("Login failed for email: {UserEmail}. Incorrect password.", email);
                    return null;
                }

                //var userDTO = _mapper.Map<UserDTO>(user);
                _logger.LogInformation("Login successful for email: {UserEmail}", email);

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred during login validation for email: {UserEmail}. Error: {ErrorMessage}", email, ex.Message);
                throw new CustomException("Error validating login", ex);
            }
        }
    }
}
