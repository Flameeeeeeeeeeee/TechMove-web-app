using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMoveWebApp.Data;
using TechMoveWebApp.Services;

[Authorize(Roles = "Admin")]
public class ContractsController : Controller
{
    private readonly TechMoveDbContext _context;
    private readonly ExchangeRateService _exchangeService;

    public ContractsController(TechMoveDbContext context, ExchangeRateService exchangeService)
    {
        _context = context;
        _exchangeService = exchangeService;
    }

    
}