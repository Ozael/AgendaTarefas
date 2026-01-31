using AgendaTarefas.Data;
using AgendaTarefas.Models;
using Microsoft.AspNetCore.Mvc;

namespace AgendaTarefas.Controllers
{
    public class TarefasController : Controller
    {
        private readonly AppDbContext _context;

        public TarefasController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var tarefas = _context.Tarefas
                .OrderBy(t => t.Data)
                .ToList();

            return View(tarefas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Tarefa tarefa)
        {
            if (!ModelState.IsValid)
                return View(tarefa);

            tarefa.Id = Guid.NewGuid();
            tarefa.Status = StatusTarefa.Pendente;

            _context.Tarefas.Add(tarefa);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(Guid id)
        {
            var tarefa = _context.Tarefas.FirstOrDefault(t => t.Id == id);

            if (tarefa == null)
                return NotFound();

            return View(tarefa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Tarefa tarefa)
        {
            if (!ModelState.IsValid)
                return View(tarefa);

            var tarefaDb = _context.Tarefas.FirstOrDefault(t => t.Id == tarefa.Id);

            if (tarefaDb == null)
                return NotFound();

            tarefaDb.Titulo = tarefa.Titulo;
            tarefaDb.Descricao = tarefa.Descricao;
            tarefaDb.Data = tarefa.Data;
            tarefaDb.Status = tarefa.Status;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Finalizar(Guid id)
        {
            var tarefa = _context.Tarefas.FirstOrDefault(t => t.Id == id);

            if (tarefa == null)
                return NotFound();

            tarefa.Status = StatusTarefa.Finalizada;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(Guid id)
        {
            var tarefa = _context.Tarefas.FirstOrDefault(t => t.Id == id);

            if (tarefa == null)
                return NotFound();

            _context.Tarefas.Remove(tarefa);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
