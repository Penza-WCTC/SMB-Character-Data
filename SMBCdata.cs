class Character
{
    public UInt64 Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string species { get; set; } = string.Empty;
    public string First_Apperance { get; set; } = string.Empty;
    public string Year_Created { get; set; } = string.Empty;

    public string Display()
    {
        return $"Id: {Id}\nName: {Name}\nDescription: {Description}\nSpecies: {species}\nFirst_Apperance: {First_Apperance}\nYear_Created: {Year_Created}\n";
    }
}