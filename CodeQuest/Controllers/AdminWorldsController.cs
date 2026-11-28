using CodeQuest.Application.DTOs.Admin;
using CodeQuest.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeQuest.API.Controllers;

[ApiController]
[Route("api/admin/worlds")]
[Authorize(Roles = "Admin")]
public class AdminWorldsController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminWorldsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AdminWorldDto>>> GetWorlds()
    {
        return Ok(await _adminService.GetWorldsAsync());
    }

    [HttpPost]
    public async Task<ActionResult<AdminWorldDto>> CreateWorld(WorldInputDto dto)
    {
        var world = await _adminService.CreateWorldAsync(dto);
        return CreatedAtAction(nameof(GetWorlds), new { }, world);
    }
}

