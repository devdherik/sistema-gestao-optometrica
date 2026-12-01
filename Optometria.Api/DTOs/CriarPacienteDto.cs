using System.ComponentModel.DataAnnotations;

namespace Optometria.Api.DTOs;

public class CriarPacienteDto
{

    [Required(ErrorMessage = "O nome completo do paciente é obrigatório.")]
    public string  NomeCompleto {get; set; } = string.Empty;

    [Required(ErrorMessage = "A data de nascimento do paciente é obrigatória.")]
    public DateOnly? DataNascimento {get; set; }

    [Required(ErrorMessage = "O telefone do paciente é obrigatório.")]
    public string? Telefone {get; set; }
    public string? Observacoes {get; set; }
    
}