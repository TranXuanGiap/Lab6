using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lab3_4.Data;
using Lab3_4.Models;

namespace Lab3_4.Controllers
{
    public class LearnersController : Controller
    {
        private readonly MyWebAppContext _context;
        private int pageSize = 3;

        public LearnersController(MyWebAppContext context)
        {
            _context = context;
        }

        // ===================== INDEX =====================
        public IActionResult Index(int? mid, string? keyword)
        {
            var learners = _context.Learners
                                   .Include(l => l.Major)
                                   .AsQueryable();

            ViewBag.Majors = _context.Majors.ToList();

            if (mid != null)
            {
                learners = learners.Where(l => l.MajorId == mid);
                ViewBag.mid = mid;
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToLower();
                learners = learners.Where(l =>
                    l.FirstMidName.ToLower().Contains(keyword) ||
                    l.LastName.ToLower().Contains(keyword));
                ViewBag.keyword = keyword;
            }

            int pageNum = (int)Math.Ceiling(learners.Count() / (float)pageSize);
            ViewBag.pageNum = pageNum;

            var result = learners.Take(pageSize).ToList();

            return View(result);
        }

        // ===================== AJAX FILTER =====================
        public IActionResult LearnerFilter(int? mid, string? keyword, int pageIndex = 1)
        {
            var learners = _context.Learners
                                   .Include(l => l.Major)
                                   .AsQueryable();

            if (mid != null)
            {
                learners = learners.Where(l => l.MajorId == mid);
                ViewBag.mid = mid;
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToLower();
                learners = learners.Where(l =>
                    l.FirstMidName.ToLower().Contains(keyword) ||
                    l.LastName.ToLower().Contains(keyword));
                ViewBag.keyword = keyword;
            }

            int pageNum = (int)Math.Ceiling(learners.Count() / (float)pageSize);
            ViewBag.pageNum = pageNum;

            var result = learners
                .OrderBy(l => l.LearnerId)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return PartialView("LearnerTable", result);
        }


        // ===================== CRUD =====================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var learner = await _context.Learners
                .Include(l => l.Major)
                .FirstOrDefaultAsync(m => m.LearnerId == id);

            if (learner == null) return NotFound();

            return View(learner);
        }

        public IActionResult Create()
        {
            ViewData["MajorId"] = new SelectList(_context.Majors, "MajorId", "MajorName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LearnerId,LastName,FirstMidName,EnrollmentDate,MajorId")] Learner learner)
        {
            if (ModelState.IsValid)
            {
                _context.Add(learner);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["MajorId"] = new SelectList(_context.Majors, "MajorId", "MajorName", learner.MajorId);
            return View(learner);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var learner = await _context.Learners.FindAsync(id);
            if (learner == null) return NotFound();

            ViewData["MajorId"] = new SelectList(_context.Majors, "MajorId", "MajorName", learner.MajorId);
            return View(learner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LearnerId,LastName,FirstMidName,EnrollmentDate,MajorId")] Learner learner)
        {
            if (id != learner.LearnerId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(learner);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["MajorId"] = new SelectList(_context.Majors, "MajorId", "MajorName", learner.MajorId);
            return View(learner);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var learner = await _context.Learners
                .Include(l => l.Major)
                .FirstOrDefaultAsync(m => m.LearnerId == id);

            if (learner == null) return NotFound();

            return View(learner);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var learner = await _context.Learners.FindAsync(id);
            if (learner != null)
                _context.Learners.Remove(learner);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
