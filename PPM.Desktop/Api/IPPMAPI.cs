using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PPM.Desktop.Models;
using Refit;

namespace PPM.Desktop.Api
{
    public interface IPPMAPI
    {
        [Post("/api/authentication/login")]
        Task<LoginResponse> LoginAsync([Body] LoginRequest request);

        [Get("/api/work-positions?PageSize=200")]
        Task<List<WorkPositionDto>> GetWorkPositionsAsync();

        [Post("/api/work-positions")]
        Task<WorkPositionDto> CreateWorkPositionAsync([Body] SaveWorkPositionRequest request);

        [Put("/api/work-positions/{id}")]
        Task<WorkPositionDto> UpdateWorkPositionAsync(int id, [Body] SaveWorkPositionRequest request);

        [Delete("/api/work-positions/{id}")]
        Task DeleteWorkPositionAsync(int id);

        [Get("/api/users?PageSize=200")]
        Task<List<UserDto>> GetUsersAsync();

        [Put("/api/users/{userId}/work-position")]
        Task<UserDto> AssignWorkPositionAsync(int userId, [Body] AssignWorkPositionRequest request);

        [Delete("/api/users/{id}")]
        Task DeleteUserAsync(int id);

        [Get("/api/me/work-position")]
        Task<WorkPositionDto> GetMyWorkPositionAsync();
    }
}