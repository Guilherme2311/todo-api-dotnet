using System.ComponentModel.DataAnnotations;

namespace ToDoApi.DTOs;

public class CreateTarefaDto
{
    [Required]
    [MaxLength(100)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Descricao { get; set; } = string.Empty;

    [Required]
    public int TipoTarefaId { get; set; }
}