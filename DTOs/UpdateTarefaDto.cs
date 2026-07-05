using System.ComponentModel.DataAnnotations;

namespace ToDoApi.DTOs;

public class UpdateTarefaDto
{
    [Required]
    [MaxLength(100)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Descricao { get; set; } = string.Empty;

    public bool Concluida { get; set; }

    [Required]
    public int TipoTarefaId { get; set; }
}