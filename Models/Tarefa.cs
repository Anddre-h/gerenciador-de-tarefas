namespace TrilhaApiDesafio.Models;

public enum StatusTarefa
{
    Pendente = 0,
    Finalizado = 1
}

public class Tarefa
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime Data { get; set; }
    public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;
}
