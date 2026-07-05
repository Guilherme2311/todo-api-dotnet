namespace ToDoApi.DTOs;

public class TarefaDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public bool Concluida { get; set; }

    public DateTime DataCriacao { get; set; }

    public string TipoTarefa { get; set; } = string.Empty;
}