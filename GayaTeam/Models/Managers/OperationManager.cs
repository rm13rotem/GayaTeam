using GayaTeam.Data;
using GayaTeam.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.CodeDom.Compiler;

namespace GayaTeam.Models.Managers
{
    public class OperationManager : IOperationManager
    {
        private readonly GayaDbContext _db;
        private readonly IOperationExecutor _executor;

        public OperationManager(GayaDbContext db, IOperationExecutor executor)
        {
            _db = db;
            _executor = executor;

        }

        public async Task<List<Operation>> GetAllOperations()
        {
            return await _db.Operations.ToListAsync();
        }
        public async Task<string> ExecuteAction(string operationExpression, string a, string b)
        {
            Operation operation = await _db.Operations.FirstOrDefaultAsync(x => x.Expression == operationExpression);
            if (operation == null)
            {
                //throw new InvalidOperationException("Operation not found.");
                return string.Empty;
            }
            //else
            var result = _executor.Execute(operationExpression, a, b);

            var execution = new OperationExecution
            {
                OperationId = operation.Id,
                FieldA = a,
                FieldB = b,
                Result = result,
                ExecutedAt = DateTime.UtcNow
            };

            _db.OperationExecutions.Add(execution);
            await _db.SaveChangesAsync();
            return result;
        }

        public async Task<Operation> GetOperator(int operationId)
        {
            return await _db.Operations.FirstOrDefaultAsync(x => x.Id == operationId);
        }
    }
}
