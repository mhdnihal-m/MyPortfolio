using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Application.Dtos;
using MyPortfolio.Application.Interface;

namespace MyPortfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfolioController (IPortfolioService service) : ControllerBase
{
    private readonly IPortfolioService _Service = service?? throw new ArgumentNullException(nameof(service));

    // GET: api/portfolio/projects
    [HttpGet("projects")]
    public async Task<IActionResult> GetProjects()
    {
        var projects = await _Service.GetAllProjectsAsync();
        return Ok(projects);
    }

    // GET: api/portfolio/skills
    [HttpGet("skills")]
    public async Task<IActionResult> GetSkills()
    {
        var skills = await _Service.GetAllSkillsAsync();
        return Ok(skills);
    }

    // POST: api/portfolio/contact
    [HttpPost("contact")]
    public async Task<IActionResult> SendMessage([FromBody] ContactDto contactDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var result = await _Service.SubmitContactFormAsync(contactDto);
        return result ? Ok(new { message = "Message received! I'll get back to you soon." })
                      : StatusCode(500, "Error saving message");
    }

    // POST: api/portfolio/add-project
    [HttpPost("add-project")]
    public async Task<IActionResult> CreateProject([FromBody] ProjectsDto projectDto)
    {
        await _Service.AddNewProjectAsync(projectDto);
        return Ok(new { message = "Project added to your portfolio!" });
    }

    [HttpPut("update-project/{id}")]
    public async Task<IActionResult> UpdateProject(int id, [FromBody] ProjectsDto projectDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var result = await _Service.UpdateProjectAsync(id, projectDto);

        if (result)
        {
            return Ok(new { message = "Project updated successfully!" });
        }

        return NotFound(new { message = $"Project with ID {id} not found." });
    }
}