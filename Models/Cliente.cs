using System.ComponentModel.DataAnnotations;

namespace ApiClientes.Models
{

    public class Cliente // Corrigido para começar com letra maiúscula
    {
        public int Id { get; set; }

        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        [Required(ErrorMessage = "O nome é obrigatorio")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres.")]
        [Required(ErrorMessage = "O email é obrigatorio")]
        public string Email { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "O cpf deve ter no máximo 100 caracteres.")]
        [Required(ErrorMessage = "O cpf é obrigatorio")]
        public string Cpf { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "O telefone deve ter no máximo 15 caracteres.")]
        [Required(ErrorMessage = "O telefone é obrigatorio")]
        public string Telefone { get; set; } = string.Empty;

        [StringLength(11, ErrorMessage = "A data de nascimento deve ter no máximo 11 caracteres.")]
        [Required(ErrorMessage = "A data de nascimento é obrigatoria")]
        public string DataNascimento { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "O endereco deve ter no máximo 200 caracteres.")]
        [Required(ErrorMessage = "O endereco é obrigatorio")]
        public string Endereco { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Acidade deve ter no máximo 100 caracteres.")]
        [Required(ErrorMessage = "Acidade é obrigatorio")]
        public string Cidade { get; set; } = string.Empty;

        

        [Required(ErrorMessage = "O estado é obrigatório.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "Use a sigla do estado (ex: SP, RJ).")]
        public string Estado { get; set; } = string.Empty;

        

        [Required(ErrorMessage = "O cep é obrigatório.")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "O cep deve ter 8 caracteres.")]
        public string Cep { get; set; } = string.Empty;
       

    }
}







