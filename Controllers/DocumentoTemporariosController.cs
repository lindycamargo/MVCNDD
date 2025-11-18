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

    public class DocumentoTemporariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DocumentoTemporariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DocumentoTemporarios
        [Authorize]

        public async Task<IActionResult> Index()
        {
            return View(await _context.DocumentosTemporarios.ToListAsync());
        }

        // GET: DocumentoTemporarios/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoTemporario = await _context.DocumentosTemporarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentoTemporario == null)
            {
                return NotFound();
            }

            return View(documentoTemporario);
        }

        // GET: DocumentoTemporarios/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: DocumentoTemporarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,Tipo,Responsavel")] DocumentoTemporario documentoTemporario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(documentoTemporario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documentoTemporario);
        }

        // GET: DocumentoTemporarios/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoTemporario = await _context.DocumentosTemporarios.FindAsync(id);
            if (documentoTemporario == null)
            {
                return NotFound();
            }
            return View(documentoTemporario);
        }

        // POST: DocumentoTemporarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,Tipo,Responsavel")] DocumentoTemporario documentoTemporario)
        {
            if (id != documentoTemporario.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(documentoTemporario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentoTemporarioExists(documentoTemporario.Id))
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
            return View(documentoTemporario);
        }

        // GET: DocumentoTemporarios/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoTemporario = await _context.DocumentosTemporarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentoTemporario == null)
            {
                return NotFound();
            }

            return View(documentoTemporario);
        }

        // POST: DocumentoTemporarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var documentoTemporario = await _context.DocumentosTemporarios.FindAsync(id);
            if (documentoTemporario != null)
            {
                _context.DocumentosTemporarios.Remove(documentoTemporario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DocumentoTemporarioExists(int id)
        {
            return _context.DocumentosTemporarios.Any(e => e.Id == id);
        }
    }
}
