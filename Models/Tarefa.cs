// o model deve ser apenas para dados e rergas simples
// Aqui foi definido os atributos da classe tarefa
namespace TarefaAPI.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public bool Concluida { get; set; }
    }
}