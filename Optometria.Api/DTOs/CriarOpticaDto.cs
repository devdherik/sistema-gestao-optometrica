using System.ComponentModel.DataAnnotations;

namespace Optometria.Api.DTOs;

public class CriarOpticaDto
{
    [Required(ErrorMessage = "O nome da Ótica é obrigatório.")]
    public string Nome {get; set; } = string.Empty;

    [Required(ErrorMessage = "O contato da ótica é obrigatório.")]
    public string? Contato {get; set; }

    [Required(ErrorMessage = "O endereço da ótica é obrigatório.")]
    public string? Endereco {get; set; }
}