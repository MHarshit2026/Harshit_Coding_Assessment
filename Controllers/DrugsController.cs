using Harshit_Coding_Assessment.Features.Drugs;
using Microsoft.AspNetCore.Mvc;

namespace Harshit_Coding_Assessment.Controllers;

[ApiController]
[Route("api/inventory")]
public class DrugsController : ControllerBase
{
    private readonly DrugStore _drugStore;

    public DrugsController(DrugStore drugStore)
    {
        _drugStore = drugStore;
    }

    // GET api/inventory?search=paracetamol
    [HttpGet]
    public async Task<ActionResult<List<Drug>>> List([FromQuery] string? search)
    {
        return await _drugStore.FindAsync(search);
    }

    // POST api/inventory
    [HttpPost]
    public async Task<ActionResult<Drug>> Register([FromBody] AddDrugRequest request)
    {
        var drug = await _drugStore.AddAsync(request);
        return CreatedAtAction(nameof(List), new { id = drug.Id }, drug);
    }
}
