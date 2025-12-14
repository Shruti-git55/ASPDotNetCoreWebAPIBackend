using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASPDotNetCoreWebAPI.Data;
using ASPDotNetCoreWebAPI.Models;
using ASPDotNetCoreWebAPI.DTOs;

namespace ASPDotNetCoreWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetItems()
        {
            var result = _context.Items
            .Select(p => new
            {
                id = p.Id,
                subject = p.Subject,
                description = p.Description,
                date = p.Date,
                itemLabels = p.ItemLabels
                    .Select(c => new {
                        id = c.LabelId,
                        name = c.Label.Name,
                        color = c.Label.Color,
                        description = c.Label.Description
                    }).ToList()
            })
            .ToList();
            return Ok(result);
        }

        [HttpGet("filter/{labelId}")]
        public async Task<IActionResult> FilterByLabel(int labelId)
        {
            var items = await _context.Items
                .Where(i => i.ItemLabels.Any(l => l.LabelId == labelId))
                .Select(i => new
                {
                    id = i.Id,
                    subject = i.Subject,
                    description = i.Description,
                    date = i.Date,
                    itemLabels = i.ItemLabels.Select(il => new
                    {
                        id = il.Label.Id,
                        name = il.Label.Name,
                        color = il.Label.Color,
                        description = il.Label.Description
                    }).ToList()
                })
                .ToListAsync();


            return Ok(items);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ItemDto item)
        {
            if (string.IsNullOrWhiteSpace(item.Subject))
                return BadRequest("Item name is required");

            var newItem = new Item
            {
                Subject = item.Subject,
                Description = item.Description,
                Date = item.Date
            };

            _context.Items.Add(newItem);
            await _context.SaveChangesAsync();
            
            return Ok(newItem); 
        }
    }
}