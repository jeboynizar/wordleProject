using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using wordleProject.Data;
using wordleProject.Models;

namespace wordleProject.Controllers
{
    public class WordlemodelsController : Controller
    {
        private readonly wordleProjectContext _context;

        public WordlemodelsController(wordleProjectContext context)
        {
            _context = context;
        }

        // GET: Wordlemodels
        // GET: Words
        public async Task<IActionResult> Index(int? length)
        {
            var words = from w in _context.Wordlemodel
                        select w;

            if (length.HasValue)
            {
                words = words.Where(w => w.Length == length.Value);
            }

            return View(await words.ToListAsync());
        }


        // GET: Wordlemodels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wordlemodel = await _context.Wordlemodel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (wordlemodel == null)
            {
                return NotFound();
            }

            return View(wordlemodel);
        }

        // GET: Wordlemodels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Wordlemodels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Letters,Length,Created")] Wordlemodel wordlemodel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(wordlemodel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(wordlemodel);
        }

        // GET: Wordlemodels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wordlemodel = await _context.Wordlemodel.FindAsync(id);
            if (wordlemodel == null)
            {
                return NotFound();
            }
            return View(wordlemodel);
        }

        // POST: Wordlemodels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Letters,Length,Created")] Wordlemodel wordlemodel)
        {
            if (id != wordlemodel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(wordlemodel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WordlemodelExists(wordlemodel.Id))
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
            return View(wordlemodel);
        }

        // GET: Wordlemodels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wordlemodel = await _context.Wordlemodel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (wordlemodel == null)
            {
                return NotFound();
            }

            return View(wordlemodel);
        }

        // POST: Wordlemodels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var wordlemodel = await _context.Wordlemodel.FindAsync(id);
            if (wordlemodel != null)
            {
                _context.Wordlemodel.Remove(wordlemodel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WordlemodelExists(int id)
        {
            return _context.Wordlemodel.Any(e => e.Id == id);
        }
    }
}
