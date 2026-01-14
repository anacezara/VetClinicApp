using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using VetClinicApp.Data;

namespace VetClinicApp.Controllers;

public class DashboardController : Controller
{
    private readonly VetClinicContext _context;

    public DashboardController(VetClinicContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var history = await _context.PredictionHistories
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(history);
    }
}
