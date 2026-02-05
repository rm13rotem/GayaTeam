
namespace GayaTeam.Models.Managers
{
    public interface IOperationManager
    {
        Task<string> ExecuteAction(string operationExpression, string a, string b);
        Task<List<Operation>> GetAllOperations();
        Task<Operation> GetOperator(int operationId);
    }
}