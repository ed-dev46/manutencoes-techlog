namespace ManutencaoTechLog;

public class Drone : Ativo, IServico
{
    public bool PrecisaManutencao => HorasUso > 50;

    public PrioridadeEnum Prioridade => PrioridadeEnum.URGENTE;

    public Drone(string id, int horas) : base(id, horas)
    {
    }

    public void RealizarReparo()
    {
        Console.WriteLine($"DRONE: REALIZANDO REPARO N{Id}");
        HorasUso = 0;
    }
}
