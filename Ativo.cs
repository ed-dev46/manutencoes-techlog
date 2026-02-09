namespace ManutencaoTechLog;

public abstract class Ativo
{
    public string Id { get; }
    public int HorasUso { get; protected set; }

    public Ativo(string id, int horas)
    {
        this.Id = id;
        this.HorasUso = horas;
    }

    void RegistrarHorasUso(int horas)
    {
        if (horas > 0)
        {
            HorasUso += horas;
        } else
        {
            Console.WriteLine("ERRO: NÃO É PERMITIDO REGISTRAR HORAS NEGATIVAS");
        }
    }

}
