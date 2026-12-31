using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using REPOSITORY.Interfaces;
using REPOSITORY.Models;

namespace API.Controllers
{

    public class RegisterVM
    {
        public string Fullname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginVM
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/[controller]")]
    public class AuthApiController : ControllerBase
    {
        private readonly IAuthInterface _authRepo;

        public AuthApiController(IAuthInterface authRepo)
        {
            _authRepo = authRepo;
        }

        #region Check Email
        [HttpGet("check-email")]
        public async Task<IActionResult> CheckEmail(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return new JsonResult(new { success = false, message = "Email is required." });
                }

                bool exists = await _authRepo.EmailExistsAsync(email);
                return new JsonResult(new { success = true, exists });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CheckEmail Failed: " + ex);
                return new JsonResult(new { success = false, message = "Internal server error." });
            }
        }
        #endregion

        #region Register User
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterVM request)
        {
            try
            {
                if (request == null ||
                    string.IsNullOrWhiteSpace(request.Fullname) ||
                    string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Password))
                {
                    return new JsonResult(new { success = false, message = "All fields are required." });
                }
                if (await _authRepo.EmailExistsAsync(request.Email))
                {
                    return new JsonResult(new { success = false, message = "Email already registered." });
                }

                var user = new t_User
                {
                    c_fullname = request.Fullname.Trim(),
                    c_email = request.Email.Trim().ToLowerInvariant(),
                    c_passwordhash = HashPassword(request.Password)
                };

                int userId = await _authRepo.RegisterAsync(user);

                if (userId == -1)
                {
                    return new JsonResult(new { success = false, message = "Email already registered." });
                }
                if (userId > 0)
                {
                    return new JsonResult(new
                    {
                        success = true,
                        message = "User registered successfully.",
                        userId
                    });
                }
                return new JsonResult(new
                {
                    success = false,
                    message = "Internal server error."
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] Register Failed: " + ex);
                return new JsonResult(new { success = false, message = "Internal server error." });
            }
        }
        #endregion

        #region Login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginVM request)
        {
            try
            {
                if (request == null ||
                    string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Password))
                {
                    return new JsonResult(new { success = false, message = "Invalid login credentials." });
                }

                var user = await _authRepo.GetUserByEmailAsync(request.Email);
                if (user == null ||
                string.IsNullOrWhiteSpace(user.c_passwordhash) || 
                !VerifyPassword(request.Password, user.c_passwordhash))
                {
                    return new JsonResult(new { success = false, message = "Invalid email or password." });
                }

                return new JsonResult(new
                {
                    success = true,
                    message = "Login Successful",
                    user = new
                    {
                        userId = user.c_userid,
                        fullName = user.c_fullname,
                        email = user.c_email
                    }
                });
            }
            catch(Exception ex)
            {
                Console.WriteLine("[ERROR] Login Failed: " + ex);
                return new JsonResult(new { success = false, message = "Internal server error." });
            }
        }
        #endregion

        private static string HashPassword(string password)
        {
            const int iterations = 100_000;
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, iterations, HashAlgorithmName.SHA256, 32
            );
            return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split('.');
            if (parts.Length != 3 || !int.TryParse(parts[0], out int iterations))
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expectedHash = Convert.FromBase64String(parts[2]);
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }

    }
}