namespace Domain.Models
{
    public class Product
    {   
        public Product() { }

        public Product(
                Guid? id,
                string name,
                int price,
                int quantity,
                string category
            ) 
        { 
            Id = id ?? Guid.NewGuid();
            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }

        public Guid Id { get; } 
        public string Name { get; } = null!;
        public int Price { get; }
        public int Quantity { get; }
        public string Category { get; } = null!;
    }
}