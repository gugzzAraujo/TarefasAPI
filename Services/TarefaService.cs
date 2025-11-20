using TarefaAPI.Models;
using System.Collections.Generic;
using System.Linq;

/* Guarda as tarefas em memória (List<Tarefa>) — sem banco ainda, mas suficiente para aprender.
Cada método é responsável por uma ação do CRUD: Listar, Obter, Adicionar, Atualizar e Remover.
O Controller vai chamar esses métodos, mas não vai tocar na lista diretamente.  */

namespace TarefaAPI.Services
{
    public class TarefaService
    {
        private readonly List<Tarefa> _tarefas = new List<Tarefa>();
        private int _proximoId = 1;

        // Lista todas as tarefas
        public List<Tarefa> ListarTarefas()
        {
            return _tarefas;
        }

        // Obter tarefa pelo id
        public Tarefa ObterPorId(int id)
        {
            return _tarefas.FirstOrDefault(t => t.Id == id);
        }


        // Adicionar nova tarefa
        public Tarefa AdicionarTarefa(Tarefa tarefa)
        {
            tarefa.Id = _proximoId++;
            tarefa.Concluida = false;
            _tarefas.Add(tarefa);
            return tarefa;
        }

        // Atualizar tarefa
        public bool AtualizarTarefa(int id, Tarefa tarefaAtualizada)
        {
            var tarefa = ObterPorId(id);
            if (tarefa == null) return false;

            tarefa.Titulo = tarefaAtualizada.Titulo;
            tarefa.Concluida = tarefaAtualizada.Concluida;
            return true;
        }

        //Remover tarefa
        public bool RemoverTarefa(int id)
        {
            var tarefa = ObterPorId(id);
            if (tarefa == null) return false;

            _tarefas.Remove(tarefa);
            return true;
        }
    }
}