using GayaTeam.Data;
using GayaTeam.Models;
using GayaTeam.Models.ViewModels;
using GayaTeam.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GayaTeam.Controllers
{

    public class HomeController : Controller
    {
        private readonly GayaDbContext _db;
        private readonly IOperationExecutor _executor;

        public HomeController(GayaDbContext db, IOperationExecutor executor)
        {
            _db = db;
            _executor = executor;
        }

        public async Task<IActionResult> Index()
        {
            return View(new CalculatorViewModel
            {
                Operations = await _db.Operations.ToListAsync()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Index(CalculatorViewModel model)
        {
            var operation = await _db.Operations.FindAsync(model.SelectedOperationId);
            model.Result = _executor.Execute(operation.Expression, model.FieldA, model.FieldB);

            var exec = new OperationExecution
            {
                OperationId = operation.Id,
                FieldA = model.FieldA,
                FieldB = model.FieldB,
                Result = model.Result,
                ExecutedAt = DateTime.UtcNow
            };

            _db.OperationExecutions.Add(exec);
            await _db.SaveChangesAsync();

            model.LastThree = await _db.OperationExecutions
                .Where(x => x.OperationId == operation.Id)
                .OrderByDescending(x => x.ExecutedAt)
                .Take(3)
                .ToListAsync();

            model.MonthlyCount = await _db.OperationExecutions
                .CountAsync(x => x.OperationId == operation.Id &&
                    x.ExecutedAt.Month == DateTime.UtcNow.Month);

            model.Operations = await _db.Operations.ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> AllOperations()
        {
            var operations = await _db.Operations
                .OrderBy(o => o.DisplayName)
                .ToListAsync();

            return View(operations);
        }

        [HttpGet]
        public IActionResult AddOperation()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveOperation(int id)
        {
            var op = await _db.Operations.FindAsync(id);
            if (op == null) return NotFound();

            _db.Operations.Remove(op);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(AllOperations));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOperation(Operation model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _db.Operations.Add(model);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(AllOperations));
        }

        [HttpGet]
        public async Task<IActionResult> AllCalculations()
        {
            var data = await _db.OperationExecutions
                .Include(x => x.Operation)
                .OrderByDescending(x => x.ExecutedAt)
                .ToListAsync();

            return View(data);
        }
    }

}
