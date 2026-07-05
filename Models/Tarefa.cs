namespace ToDoApi.Models;

public class Tarefa
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public bool Concluida { get; set; }

    public DateTime DataCriacao { get; set; }

    public int TipoTarefaId { get; set; }

    public TipoTarefa? TipoTarefa { get; set; }
}