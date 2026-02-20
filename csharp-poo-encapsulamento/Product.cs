abstract class Product
{
    private string image;
    public string Name { get; }
    public string Description { get; }
    public decimal Price { get; private set; }
    public Rating Rating { get; private set; }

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

    public Product(string name, string description, decimal price, string image)
    {
        this.Name = name;
        this.Description = description;
        this.Price = price;
        this.Image = image;
    }

    public void ChangePriceWithDiscount(decimal discount)
    {
        Price = Price * (1 - discount / 100);
    }

    public void ChangePriceWithDiscount(int discount)
    {
        Price = Price - discount;
    }

    public void Rate(int grade, string comments)
    {
        Rating = new Rating(grade, comments);
    }

    public virtual void Delivery(string address)
    {
        Console.WriteLine("Entrega Generica");
    }
}