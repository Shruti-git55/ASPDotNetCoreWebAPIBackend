using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASPDotNetCoreWebAPI.Data;
using ASPDotNetCoreWebAPI.Models;
using ASPDotNetCoreWebAPI.DTOs;


namespace ASPDotNetCoreWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LabelsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LabelsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLabels() =>
            Ok(await _context.Labels.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(LabelDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Label name is required");

            var newLabel = new Label
            {
                Name = dto.Name,
                Color = dto.Color,
                Description = dto.Description
            };

            _context.Labels.Add(newLabel);
            await _context.SaveChangesAsync();
            
            return Ok(newLabel); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LabelDto dto)
        {
            var label = await _context.Labels.FindAsync(id);
            if (label == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Label name is required");

            label.Name = dto.Name;
            label.Color = dto.Color;
            label.Description = dto.Description;

            await _context.SaveChangesAsync();

            dto.Id = label.Id;

            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var label = await _context.Labels.FindAsync(id);
            if (label == null) return NotFound();

            _context.Labels.Remove(label);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("assign")]
        public async Task<IActionResult> Assign([FromBody] AssignRemoveLabelDto dto)
        {
            if (dto.ItemIds == null || !dto.ItemIds.Any())
                return BadRequest("ItemIds are required");

            bool labelExists = await _context.Labels.AnyAsync(l => l.Id == dto.LabelId);
            if (!labelExists)
                return BadRequest("Invalid LabelId");

            var validItemIds = await _context.Items
                .Where(i => dto.ItemIds.Contains(i.Id))
                .Select(i => i.Id)
                .ToListAsync();

            if (validItemIds.Count != dto.ItemIds.Count)
                return BadRequest("One or more ItemIds are invalid");

            var existingRelations = await _context.ItemLabels
                .Where(il => il.LabelId == dto.LabelId && validItemIds.Contains(il.ItemId))
                .Select(il => il.ItemId)
                .ToListAsync();

            var newRelations = validItemIds
                .Except(existingRelations)
                .Select(itemId => new ItemLabel
                {
                    ItemId = itemId,
                    LabelId = dto.LabelId
                })
                .ToList();

            if (!newRelations.Any())
                return BadRequest("All items already have this label");

            _context.ItemLabels.AddRange(newRelations);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                AssignedCount = newRelations.Count,
                SkippedCount = existingRelations.Count
            });
        }


        [HttpPost("remove")]
        public async Task<IActionResult> Remove([FromBody] AssignRemoveLabelDto dto)
        {
            if (dto.ItemIds == null || !dto.ItemIds.Any())
                return BadRequest("ItemIds are required");

            bool labelExists = await _context.Labels.AnyAsync(l => l.Id == dto.LabelId);
            if (!labelExists)
                return BadRequest("Invalid LabelId");

            var links = await _context.ItemLabels
                .Where(il => il.LabelId == dto.LabelId && dto.ItemIds.Contains(il.ItemId))
                .ToListAsync();

            if (!links.Any())
                return BadRequest("No matching labels found to remove");

            _context.ItemLabels.RemoveRange(links);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                RemovedCount = links.Count
            });
        }


    }

}