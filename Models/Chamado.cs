// Models/Chamado.cs

namespace SistemaChamados.Models;

public class Chamado
{
    public int Id { get; set; }
    public required string Titulo { get; set; }
    public required string Descricao { get; set; }
    public Prioridade Prioridade { get; set; } = Prioridade.Media;
    public Status Status { get; set; } = Status.Aberto;
    public DateTime CriadoEm { get; set; } = DateTime.Now;
    public DateTime? FechadoEm { get; set; }
}

public enum Prioridade
{
    Baixa,
    Media,
    Alta,
    Critica
}

public enum Status
{
    Aberto,
    EmAndamento,
    Resolvido,
    Fechado
}