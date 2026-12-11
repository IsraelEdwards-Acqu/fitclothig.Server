using FITClothing.API.Data;
using FITClothing.Shared.Models;
using FITClothing.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace FITClothing.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ArticlesController(
        ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var articles =
            await _context.Articles
                .Where(x => x.IsPublished)
                .OrderByDescending(
                    x => x.PublishedDate)
                .ToListAsync();

        return Ok(articles);
    }
    [HttpGet("{slug}")]
    public async Task<ActionResult<Article>>
    GetBySlug(string slug)
    {
        var article =
            await _context.Articles
                .FirstOrDefaultAsync(
                    x => x.Slug == slug);

        if (article is null)
        {
            return NotFound();
        }

        return article;
    }
}