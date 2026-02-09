using ManutencaoTechLog;
using System.Linq;

List<IServico> ativos = new List<IServico>
{
    new Drone("DR0N332", 32),
    new Drone("DR0N321", 89),
    new Empilhadeira("3MP891", 2387),
    new Empilhadeira("3MP378", 891)
};

var manutencoes = ativos
                .Where(x => x.PrecisaManutencao)
                .OrderByDescending(x => x.Prioridade)
                .ToList();

foreach(var item in manutencoes)
{
    item.RealizarReparo();
}