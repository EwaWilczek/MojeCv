using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MojeCV.Data;
using MojeCV.Models;
using MojeCV.ViewModels;

namespace MojeCV.Controllers;

public class CvController : Controller
{
    private readonly CvContext _context;

    public CvController(CvContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new CvViewModel
        {
            Osoba = await _context.Osoba.OrderBy(o => o.Id).FirstOrDefaultAsync() ?? new Osoba(),
            Doswiadczenia = await _context.Doswiadczenie.ToListAsync(),
            Umiejetnosci = await _context.Umiejetnosc.ToListAsync()
        };
        return View(model);
    }
}
