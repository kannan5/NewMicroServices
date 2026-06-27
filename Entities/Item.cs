namespace Play.Catalog.Service.Entities
{
    public record Item
    {
        public Item(Guid guid, string name, string description, decimal price, DateTimeOffset utcNow)
        {
            Guid = guid;
            Name = name;
            Description = description;
            Price = price;
            UtcNow = utcNow;
        }

        public Guid Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public decimal Price { get; init; }
        public DateTimeOffset CreatedDate { get; init; }
        public Guid Guid { get; }
        public DateTimeOffset UtcNow { get; }
    }
}