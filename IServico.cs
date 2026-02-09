namespace ManutencaoTechLog;

public interface IServico
{
    bool PrecisaManutencao { get; }
    PrioridadeEnum Prioridade { get; }

    void RealizarReparo();

}
