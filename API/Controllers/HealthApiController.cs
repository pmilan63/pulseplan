using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using REPOSITORY.Interfaces;


namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthApiController : ControllerBase
    {
        private readonly IHealthInterface _healthRepository;

        public HealthApiController(IHealthInterface healthRepository)
        {
            _healthRepository = healthRepository;
        }
        [HttpGet("check-database-connection")]
        public async Task<IActionResult> CheckDatabaseConnection()
        {
            try
            {
                var isConnected = await _healthRepository.CheckDatabaseConnectionAsync();
                if (isConnected)
                {
                    return Ok(new
                    {
                        status = "Healthy",
                        message = "Database connection is successful."
                    });
                }
                return StatusCode(500, new
                {
                    status = "Unhealthy",
                    message = "Database connection failed."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(503, new { status = "Unhealthy", error = ex.Message });
            }
        }
    }
}