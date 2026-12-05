using Microsoft.AspNetCore.Mvc;
using PayShield.Models.DTOs;
using PayShield.Models.Enums;
using PayShield.Services;

namespace PayShield.Controllers;

public class TransactionsController : Controller
{
    private readonly IPaymentService _paymentService;

    public TransactionsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    // 1. Dashboard Page: GET /Transactions/Index
    [HttpGet]
    public async Task<IActionResult> Index(
        TransactionStatus? status,
        PaymentMode? paymentMode,
        string? searchRef,
        int page = 1,
        int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        // Page aur PageSize ko safe range mein rakho
        if (page < 1)
            page = 1;

        if (pageSize < 10)
            pageSize = 10;
        else if (pageSize > 100)
            pageSize = 100;

        // Service se dashboard ka saara data ek object mein lo
        var dashboardData = await _paymentService.GetDashboardAsync(
            status, paymentMode, searchRef, page, pageSize, cancellationToken);

        // Total pages ka simple math
        int totalPages = 1;
        if (dashboardData.TotalCount > 0)
        {
            double rawPages = (double)dashboardData.TotalCount / pageSize;
            totalPages = (int)Math.Ceiling(rawPages);
        }

        // Extra info ViewBag mein rakho
        ViewBag.Metrics = dashboardData.Metrics;
        ViewBag.SelectedStatus = status;
        ViewBag.SelectedPaymentMode = paymentMode;
        ViewBag.SearchRef = searchRef;
        ViewBag.CurrentPage = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalCount = dashboardData.TotalCount;
        ViewBag.TotalPages = totalPages;

        // Table rows View par bhejo
        return View(dashboardData.Items);
    }

    // 2. Single Transaction Detail Page: GET /Transactions/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var transaction = await _paymentService.GetTransactionDetailAsync(id, cancellationToken);

        if (transaction == null)
            return NotFound();

        return View(transaction);
    }

    // 3. Payment Form Dikhana: GET /Transactions/Create
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
    {
        await LoadDropdownsAsync(cancellationToken);
        return View(new CreatePaymentRequestDto());
    }

    // 4. Payment Form Submit Karna: POST /Transactions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreatePaymentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        // Basic form validation check
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(cancellationToken);
            return View(request);
        }

        // Payment aur Fraud Risk check chalao
        var result = await _paymentService.ProcessPaymentAsync(request, cancellationToken);

        // Agar balance kam ho ya wallet inactive ho
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await LoadDropdownsAsync(cancellationToken);
            return View(request);
        }

        // Success message save karke Index par redirect karo (PRG Pattern)
        TempData["PaymentAlert"] = result.Message;
        if (result.Status != null)
        {
            TempData["PaymentStatus"] = result.Status.ToString();
        }

        return RedirectToAction(nameof(Index));
    }

    // Helper: Form ke dropdowns bharne ke liye
    private async Task LoadDropdownsAsync(CancellationToken cancellationToken)
    {
        var lookups = await _paymentService.GetCreateFormLookupsAsync(cancellationToken);
        ViewBag.Wallets = lookups.Wallets;
        ViewBag.Merchants = lookups.Merchants;
    }
}