class PhysicalProduct : Product
{
    public int Stock { get; }

    public PhysicalProduct(string name, string description, decimal price, string image) : base(name, description, price, image)
    {
        this.Stock = 0;

    }

    public PhysicalProduct(string name, string description, decimal price, string image, int stock) : base(name, description, price, image)
    {
        this.Stock = stock;
    }

    public bool IsAvailable()
    {
        return Stock > 0;
    }

    public override void Delivery(string address)
    {
        Console.WriteLine($"Calculando Frete com base no {address} e enviando {Name}");
    }
}