public class Product
{
    private string image;
    public string Name { get; }
    public string Description { get; }
    public decimal Price { get; private set; }
    public int Stock { get; }

    public Product(string name, string description, decimal price, string image)
    {
        this.Name = name;
        this.Description = description;
        this.Price = price;
        this.Stock = 0;
        this.image = image;
    }

    public bool IsAvailable()
    {
        return Stock > 0;
    }

    public void ChangePriceWithDiscount(decimal discount)
    {
        Price = Price * (1 - discount / 100);
    }

    public string Image
    {
        get
        {
            return image;
        }
        set
        {
            if (value.Length > 0)
            {
                this.image = value;
            }
        }
    }
}