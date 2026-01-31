using System.ComponentModel.DataAnnotations;

namespace AgendaTarefas.Models
{
    public class Tarefa
    {
        public Guid Id { get; set; }

        [Required]
        public required string Titulo { get; set; }

        public string? Descricao { get; set; }

        [Required]
        public DateTime Data { get; set; }

        public StatusTarefa Status { get; set; }
    }

  
}
