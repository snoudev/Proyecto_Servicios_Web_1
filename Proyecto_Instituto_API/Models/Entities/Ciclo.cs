namespace Proyecto_Instituto_API.Models.Entities;

public class Ciclo
{
    public int IdCiclo { get; set; }
    public int NumeroCiclo { get; set; }
    public int DuracionMeses { get; set; }

    public List<MallaCurricular> MallasCurriculares { get; set; } = new();
}