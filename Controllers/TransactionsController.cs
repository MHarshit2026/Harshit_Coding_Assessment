using Harshit_Coding_Assessment.Features.Sales;
using Microsoft.AspNetCore.Mvc;

namespace Harshit_Coding_Assessment.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly SalesLedger _salesLedger;

    public TransactionsController(SalesLedger salesLedger)
    {
        _salesLedger = salesLedger;
    }

    // GET api/transactions
    [HttpGet]
    public async Task<ActionResult<List<SaleRecord>>> List()
    {
        return await _salesLedger.GetAllAsync();
    }

    // POST api/transactions
    [HttpPost]
    public async Task<ActionResult<SaleRecord>> Log([FromBody] SellRequest request)
    {
        var sale = await _salesLedger.RecordAsync(request);
        if (sale is null)
        {
            return BadRequest("Drug not found or not enough stock on hand.");
        }

        return CreatedAtAction(nameof(List), new { id = sale.Id }, sale);
    }
}
