using app_bank.Controllers.Services;
using app_bank.Models;
using app_bank.Models.DTOs;
using app_bank.Models.DTOs.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace app_bank.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly DbBankContext _context;
    private readonly IHashService _hashService;

    public TransactionsController(DbBankContext context)
    {
        _context = context;
        _hashService = new BCryptService();
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var publicTransactions = await _context.Transactions
        .AsNoTracking()
        .Where(t => t.FromAccountNavigation.User == userId ||
                    t.ToAccountNavigation.User == userId)
        .Select(t => new PublicTransactionDTO
        {
            Id = t.Id,
            Amount = t.Amount,
            Description = t.Description,
            CreatedAt = t.CreatedAt,
            Nature = t.FromAccountNavigation.User == userId
                ? TransactionType.Debit
                : TransactionType.Credit
        })
        .OrderByDescending(t => t.CreatedAt)
        .ToListAsync();

        var balance = await _context.Accounts
            .Where(a => a.User == userId)
            .Select(a => a.Balance)
            .FirstOrDefaultAsync();

        ViewBag.Balance = balance;

        return View(publicTransactions);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionDTO model)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        Account userAccount = await _context.Accounts
            .Include(a => a.UserNavigation)
            .FirstOrDefaultAsync(a=>a.User == userId);

        if (userAccount!.Balance < model.Amount)
        {
            ModelState.AddModelError("", "Insufficient Balance");
            return View(model);
        }

        if (model.ToAccount == User.FindFirstValue("Document") ||
           model.ToAccount == User.FindFirstValue("Email"))
        {
            ModelState.AddModelError("", "Invalid Key");
            return View(model);
        }

        if(!_hashService.HashMatch(model.Pin, userAccount.UserNavigation.TransactionPinHash))
        {
            ModelState.AddModelError("", "Wrong Pin");
            return View(model);
        }

        Account? receivingAccount = await _context.Accounts
            .Include(a => a.UserNavigation)
            .FirstOrDefaultAsync(a => a.UserNavigation.Document == model.ToAccount ||
                                 a.UserNavigation.Email == model.ToAccount);

        if(receivingAccount == null)
        {
            ModelState.AddModelError("", "Invalid Key");
            return View(model);
        }

        Transaction transaction = new Transaction
        {
            FromAccount = userId,
            ToAccount = receivingAccount.UserNavigation.Id,
            Description = model.Description ?? "",
            CreatedAt = DateTime.Now,
            Amount = model.Amount
        };

        _context.Transactions.Add(transaction);

        userAccount.Balance -= model.Amount;
        _context.Update(userAccount);

        receivingAccount.Balance += model.Amount;
        _context.Update(receivingAccount);

        await _context.SaveChangesAsync();

        return RedirectToAction("Details", new { id = transaction.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var accountId))
        {
            return Unauthorized();
        }

        var transaction = await _context.Transactions
            .AsNoTracking()
            .Include(t => t.FromAccountNavigation)
                .ThenInclude(a => a.UserNavigation)
            .Include(t => t.ToAccountNavigation)
                .ThenInclude(a => a.UserNavigation)
            .FirstOrDefaultAsync(t =>
                t.Id == id &&
                (t.FromAccount == accountId || t.ToAccount == accountId));

        if (transaction == null)
        {
            return NotFound();
        }

        var publicTransaction = new PublicTransactionDTO
        {
            Id = transaction.Id,
            FromAccount = transaction.FromAccountNavigation,
            ToAccount = transaction.ToAccountNavigation,
            Amount = transaction.Amount,
            Description = transaction.Description,
            CreatedAt = transaction.CreatedAt,
            Nature = transaction.FromAccount == accountId
                ? TransactionType.Debit
                : TransactionType.Credit
        };

        return View(publicTransaction);
    }
}
