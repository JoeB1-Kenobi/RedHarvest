public class Village
{
    public string Name { get; set; } = "";
    public int Grain { get; set; }
    public int Population { get; set; }
    public int TrustLevel { get; set; }
    public bool Visited {get; set;}
public List<Village> Neighbours { get; set; } = new List<Village>();

    public Village(string name, int grain, int population, int trustLevel)
    {
        Name = name;
        Grain = grain;
        Population = population;
        TrustLevel = trustLevel;
        Visited = false;
    }

}