using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCNDD.Data;
using MVCNDD.Models;

namespace MVCNDD.Controllers
{

    public class TerceiroSetoresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TerceiroSetoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TerceiroSetores

        [Authorize]

        public async Task<IActionResult> Index()
        {
            return View(await _context.TerceiroSetores.ToListAsync());
        }

        // GET: TerceiroSetores/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceiroSetores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }

            return View(terceiroSetor);
        }

        // GET: TerceiroSetores/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: TerceiroSetores/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,RazaoSocial,CNPJ,Entidade")] TerceiroSetor terceiroSetor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terceiroSetor);
        }

        // GET: TerceiroSetores/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceiroSetores.FindAsync(id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }
            return View(terceiroSetor);
        }

        // POST: TerceiroSetores/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RazaoSocial,CNPJ,Entidade")] TerceiroSetor terceiroSetor)
        {
            if (id != terceiroSetor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(terceiroSetor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TerceiroSetorExists(terceiroSetor.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(terceiroSetor);
        }

        // GET: TerceiroSetores/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceiroSetores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }

            return View(terceiroSetor);
        }

        // POST: TerceiroSetores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var terceiroSetor = await _context.TerceiroSetores.FindAsync(id);
            if (terceiroSetor != null)
            {
                _context.TerceiroSetores.Remove(terceiroSetor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TerceiroSetorExists(int id)
        {
            return _context.TerceiroSetores.Any(e => e.Id == id);
        }
    }
}
