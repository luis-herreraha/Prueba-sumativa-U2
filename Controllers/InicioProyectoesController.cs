using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using U1_evaluacion_sumativa.Models;

namespace U1_evaluacion_sumativa.Controllers
{
    public class InicioProyectoesController : Controller
    {
        private readonly DbProyectoRedesContext _context;

        public InicioProyectoesController(DbProyectoRedesContext context)
        {
            _context = context;
        }

        // GET: InicioProyectoes
        public async Task<IActionResult> Index()
        {
            var dbProyectoRedesContext = _context.InicioProyectos.Include(i => i.Proyectos);
            return View(await dbProyectoRedesContext.ToListAsync());
        }

        // GET: InicioProyectoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inicioProyecto = await _context.InicioProyectos
                .Include(i => i.Proyectos)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inicioProyecto == null)
            {
                return NotFound();
            }

            return View(inicioProyecto);
        }
        // GET: InicioProyectoes/Create
        public IActionResult Create()
        {
            ViewData["ProyectosId"] = new SelectList(_context.Proyectos, "Id", "Id");
            return View();
        }

        // POST: InicioProyectoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EntidadInvolucrada,FechaInicio,FechaFinalizacion,Estado,Observaciones,ProyectosId")] InicioProyecto inicioProyecto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(inicioProyecto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProyectosId"] = new SelectList(_context.Proyectos, "Id", "Id", inicioProyecto.ProyectosId);
            return View(inicioProyecto);
        }

        // GET: InicioProyectoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inicioProyecto = await _context.InicioProyectos.FindAsync(id);
            if (inicioProyecto == null)
            {
                return NotFound();
            }
            ViewData["ProyectosId"] = new SelectList(_context.Proyectos, "Id", "Id", inicioProyecto.ProyectosId);
            return View(inicioProyecto);
        }

        // POST: InicioProyectoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EntidadInvolucrada,FechaInicio,FechaFinalizacion,Estado,Observaciones,ProyectosId")] InicioProyecto inicioProyecto)
        {
            if (id != inicioProyecto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inicioProyecto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InicioProyectoExists(inicioProyecto.Id))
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
            ViewData["ProyectosId"] = new SelectList(_context.Proyectos, "Id", "Id", inicioProyecto.ProyectosId);
            return View(inicioProyecto);
        }

        // GET: InicioProyectoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inicioProyecto = await _context.InicioProyectos
                .Include(i => i.Proyectos)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inicioProyecto == null)
            {
                return NotFound();
            }

            return View(inicioProyecto);
        }

        // POST: InicioProyectoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inicioProyecto = await _context.InicioProyectos.FindAsync(id);
            if (inicioProyecto != null)
            {
                _context.InicioProyectos.Remove(inicioProyecto);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InicioProyectoExists(int id)
        {
            return _context.InicioProyectos.Any(e => e.Id == id);
        }
    }
}
