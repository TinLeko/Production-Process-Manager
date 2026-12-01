using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PPM.Api.Dtos.WorkPosition;
using PPM.Api.Helpers;
using PPM.Api.Models;

namespace PPM.Api.Repository.Interfaces
{
    public interface IWorkPositionRepository
    {
        Task<List<WorkPosition>> GetAllAsync(QueryObject query);
        Task<WorkPosition?> GetByIdAsync(int id);
        Task<WorkPosition> CreateAsync(WorkPosition workPositionModel);
        Task<WorkPosition?> UpdateAsync(int id, UpdateWorkPositionRequestDto workPositionDto);
        Task<WorkPosition?> DeleteAsync(int id);
        Task<bool> WorkPositionExists(int id);
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task<WorkPosition?> GetUserWorkPositionAsync(int id);
    }
}