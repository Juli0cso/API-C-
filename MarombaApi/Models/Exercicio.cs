using System.ComponentModel.DataAnnotations;

namespace MarombaApi.Models
{
    public class Exercicio
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "Qual o nome do exercício? Não pode faltar!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 50 caracteres.")]
        public string Nome { get; set; } = string.Empty; // Corrigido

        [Required(ErrorMessage = "Qual o grupo muscular? Peito, Costas, Perna...?")]
        [StringLength(30)]
        public string GrupoMuscular { get; set; } = string.Empty; // Corrigido

        [Range(1, 10, ErrorMessage = "As séries devem ser entre 1 e 10. Foco!")]
        public int Series { get; set; }

        [Required(ErrorMessage = "Faltou as repetições (ex: '8-12' ou 'Até a falha').")]
        [StringLength(20)]
        public string Repeticoes { get; set; } = string.Empty; // Corrigido

        [Range(30, 300, ErrorMessage = "Descanso deve ser entre 30 e 300 segundos.")]
        public int DescansoSegundos { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
    }
}