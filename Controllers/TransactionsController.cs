using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayShield.Models.DTOs;
using PayShield.Models.Enums;
using PayShield.Services;

namespace PayShield.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly IPaymentService _paymentService;
    private readonly ITransactionReviewService _reviewService;

    public TransactionsController(
        IPaymentService paymentService,
        ITransactionReviewService reviewService)
    {
        _paymentService = paymentService;
        _reviewService = reviewService;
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
        if (page < 1)
            page = 1;

        if (pageSize < 10)
            pageSize = 10;
        else if (pageSize > 100)
            pageSize = 100;

        var dashboardData = await _paymentService.GetDashboardAsync(
            status, paymentMode, searchRef, page, pageSize, cancellationToken);

        int totalPages = 1;
        if (dashboardData.TotalCount > 0)
        {
            double rawPages = (double)dashboardData.TotalCount / pageSize;
            totalPages = (int)Math.Ceiling(rawPages);
        }

        ViewBag.Metrics = dashboardData.Metrics;
        ViewBag.SelectedStatus = status;
        ViewBag.SelectedPaymentMode = paymentMode;
        ViewBag.SearchRef = searchRef;
        ViewBag.CurrentPage = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalCount = dashboardData.TotalCount;
        ViewBag.TotalPages = totalPages;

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
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(cancellationToken);
            return View(request);
        }

        var result = await _paymentService.ProcessPaymentAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await LoadDropdownsAsync(cancellationToken);
            return View(request);
        }

        TempData["PaymentAlert"] = result.Message;
        if (result.Status != null)
        {
            TempData["PaymentStatus"] = result.Status.ToString();
        }

        return RedirectToAction(nameof(Index));
    }

    // 5. Manager-Only Override Action: POST /Transactions/Approve/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken = default)
    {
        var managerName = User.Identity?.Name ?? "Manager";
        var result = await _reviewService.ApproveTransactionAsync(id, managerName, cancellationToken);

        TempData["PaymentAlert"] = result.Message;
        TempData["PaymentStatus"] = result.IsSuccess ? "Success" : "Blocked";

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadDropdownsAsync(CancellationToken cancellationToken)
    {
        var lookups = await _paymentService.GetCreateFormLookupsAsync(cancellationToken);
        ViewBag.Wallets = lookups.Wallets;
        ViewBag.Merchants = lookups.Merchants;
    }
}
