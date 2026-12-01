using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PPM.Api.Data;
using PPM.Api.Dtos.WorkPosition;
using PPM.Api.Helpers;
using PPM.Api.Mappers;
using PPM.Api.Models;
using PPM.Api.Repository.Interfaces;

namespace PPM.Api.Repository
{
    public class WorkPositionRepository : IWorkPositionRepository
    {
        private readonly ApplicationDBContext _context;
        public WorkPositionRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<WorkPosition> CreateAsync(WorkPosition workPositionModel)
        {
            await _context.WorkPositions.AddAsync(workPositionModel);
            await _context.SaveChangesAsync();
            return workPositionModel;
        }

        public async Task<WorkPosition?> DeleteAsync(int id)
        {
            var workPositionModel = await _context.WorkPositions.FirstOrDefaultAsync(w => w.Id == id);
            if (workPositionModel == null)
            {
                return null;
            }

            _context.WorkPositions.Remove(workPositionModel);
            await _context.SaveChangesAsync();
            return workPositionModel;
        }

        public async Task<List<WorkPosition>> GetAllAsync(QueryObject query)
        {
            var workPositions = _context.WorkPositions.Include(w => w.PipelineSteps).AsQueryable();
            if (!string.IsNullOrWhiteSpace(query.Name))
            {
                workPositions = workPositions.Where(w => w.Name.Contains(query.Name));
            }

            workPositions = query.isDescending ? workPositions.OrderByDescending(w => w.Name) : workPositions.OrderBy(w => w.Name);
            var skipNumber = (query.PageNumber - 1) * query.PageSize;

            return await workPositions.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<WorkPosition?> GetByIdAsync(int id)
        {
            return await _context.WorkPositions.FindAsync(id);
        }

        public async Task<WorkPosition?> GetUserWorkPositionAsync(int id)
        {
            var positionId = await _context.Users.Where(u => u.Id == id).Select(u => u.WorkPositionId).FirstOrDefaultAsync();
            if (positionId is null or <= 0)
            {
                return null;
            }
            return await GetByIdAsync(positionId.Value);
        }

        public Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            var trimmed = name.Trim();
            return _context.WorkPositions.AnyAsync(w => w.Name == trimmed && (excludeId == null || w.Id != excludeId));
        }

        public async Task<WorkPosition?> UpdateAsync(int id, UpdateWorkPositionRequestDto workPositionUpdateDto)
        {
            var existingWorkPosition = await _context.WorkPositions.Include(w => w.PipelineSteps).FirstOrDefaultAsync(w => w.Id == id);
            if (existingWorkPosition == null)
            {
                return null;
            }

            existingWorkPosition.Name = workPositionUpdateDto.Name.Trim();
            existingWorkPosition.Description = workPositionUpdateDto.Description.Trim();

            await _context.SaveChangesAsync();
            return existingWorkPosition;
        }

        public Task<bool> WorkPositionExists(int id)
        {
            return _context.WorkPositions.AnyAsync(w => w.Id == id);
        }
    }
}