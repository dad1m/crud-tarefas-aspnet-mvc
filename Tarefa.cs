using System;
using System.ComponentModel.DataAnnotations;

namespace CrudTarefas.Models
{
    public class Tarefa
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Custo { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DataLimite { get; set; }

        public int OrdemApresentacao { get; set; }
    }
}
