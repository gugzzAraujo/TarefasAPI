using Microsoft.AspNetCore.Mvc;
using TarefaAPI.Models;
using TarefaAPI.Services;
using System.Collections.Generic;

namespace TarefaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly TarefaService _service;

        public TarefaController(TarefaService service)
        {
            _service = service;
        }

        // GET: api/tarefa
        [HttpGet]
        public ActionResult<List<Tarefa>> Get()
        {
            return Ok(_service.ListarTarefas());
        }

        // GET: api/tarefa/5
        [HttpGet("{id}")]
        public ActionResult<Tarefa> Get(int id)
        {
            var tarefa = _service.ObterPorId(id);
            if (tarefa == null)
                return NotFound("Tarefa não encontrada");

            return Ok(tarefa);
        }

        // POST: api/tarefa
        [HttpPost]
        public ActionResult<Tarefa> Post([FromBody] Tarefa tarefa)
        {
            var novaTarefa = _service.AdicionarTarefa(tarefa);
            return CreatedAtAction(nameof(Get), new { id = novaTarefa.Id }, novaTarefa);
        }

        // PUT: api/tarefa/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Tarefa tarefaAtualizada)
        {
            var atualizado = _service.AtualizarTarefa(id, tarefaAtualizada);
            if (!atualizado)
                return NotFound("Tarefa não encontrada para atualizar.");

            return NoContent();
        }

        // DELETE: api/tarefa/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var removido = _service.RemoverTarefa(id);
            if (!removido)
                return NotFound("Tarefa não encontrada para excluir.");

            return NoContent();
        }
    }
}
