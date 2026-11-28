using CodeQuest.Application.DTOs.Admin;
using CodeQuest.Application.Interfaces;
using CodeQuest.Domain.Entities;
using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AdminWorldDto>> GetWorldsAsync()
        {
            return await _context.Worlds
                .AsNoTracking()
                .OrderBy(world => world.Order)
                .ThenBy(world => world.Id)
                .Select(world => new AdminWorldDto
                {
                    Id = world.Id,
                    Title = world.Title,
                    Description = world.Description,
                    Order = world.Order,
                    LevelCount = world.Levels.Count
                })
                .ToListAsync();
        }

        public async Task<AdminWorldDto> CreateWorldAsync(WorldInputDto dto)
        {
            var world = new World
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                Order = dto.Order
            };

            _context.Worlds.Add(world);
            await _context.SaveChangesAsync();

            return new AdminWorldDto
            {
                Id = world.Id,
                Title = world.Title,
                Description = world.Description,
                Order = world.Order,
                LevelCount = 0
            };
        }

        public Task<AdminLevelDto> CreateLevelAsync(LevelInputDto dto) => throw new NotImplementedException();
        public Task<bool> DeleteLevelAsync(int id) => throw new NotImplementedException();
        public Task<bool> DeleteWorldAsync(int id) => throw new NotImplementedException();
        public Task<AdminLevelDto?> GetLevelAsync(int id) => throw new NotImplementedException();
        public Task<List<AdminLevelDto>> GetLevelsAsync(int worldId) => throw new NotImplementedException();
        public Task<AdminLevelDto?> UpdateLevelAsync(int id, LevelInputDto dto) => throw new NotImplementedException();
        public Task<AdminWorldDto?> UpdateWorldAsync(int id, WorldInputDto dto) => throw new NotImplementedException();
        public Task<bool> WorldExistsAsync(int id) => throw new NotImplementedException();
    }
}
