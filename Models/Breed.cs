namespace RazasPerrosApp.Models
{
    public class BreedResponse
    {
        public List<BreedData> Data { get; set; } = new();
    }

    public class BreedData
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public BreedAttributes Attributes { get; set; }
    }

    public class BreedAttributes
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public LifeSpan Life { get; set; }
        public Weight Male_Weight { get; set; }
        public Weight Female_Weight { get; set; }
    }

    public class LifeSpan
    {
        public int Min { get; set; }
        public int Max { get; set; }
    }

    public class Weight
    {
        public int Min { get; set; }
        public int Max { get; set; }
    }
}
