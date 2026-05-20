namespace Lab5_RestAPI.Entities;

public class ComponentType
{
    public int Id { get; set; }
    public string Abbreviation { get; set; } = String.Empty;
    public string Name { get; set; } = String.Empty;

    public ICollection<Component> Components { get; set; } = [];
}