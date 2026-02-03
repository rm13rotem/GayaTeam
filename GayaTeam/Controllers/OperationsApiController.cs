using GayaTeam.Data;
using GayaTeam.Models;
using GayaTeam.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GayaTeam.Controllers
{

    [ApiController]
    [Route("v1/api/operations")]
    public class OperationsApiController : ControllerBase
    {
        private readonly GayaDbContext _db;
        private readonly IOperationExecutor _executor;

        public OperationsApiController(GayaDbContext db, IOperationExecutor executor)
        {
            _db = db;
            _executor = executor;
        }

        [HttpGet]
        public async Task<IActionResult> GetOperations()
        {
            return Ok(await _db.Operations.ToListAsync());
        }

        [HttpPost("execute")]
        public async Task<IActionResult> Execute(int operationId, string a, string b)
        {
            var operation = await _db.Operations.FindAsync(operationId);
            if (operation == null) return NotFound();

            var result = _executor.Execute(operation.Expression, a, b);

            var execution = new OperationExecution
            {
                OperationId = operationId,
                FieldA = a,
                FieldB = b,
                Result = result,
                ExecutedAt = DateTime.UtcNow
            };

            _db.OperationExecutions.Add(execution);
            await _db.SaveChangesAsync();

            return Ok(result);
        }
    }
}