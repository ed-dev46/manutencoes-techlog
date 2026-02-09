namespace ManutencaoTechLog;

public class Empilhadeira : Ativo, IServico
{

    public bool PrecisaManutencao => HorasUso > 1000;

    public PrioridadeEnum Prioridade => PrioridadeEnum.IMPORTANTE;
    
    public Empilhadeira(string id, int horas) : base(id, horas)
    {
    }

    public void RealizarReparo()
    {
        Console.WriteLine($"EMPILHADEIRA: REALIZANDO REPARO N{Id}");
        HorasUso = 0;
    }
}
