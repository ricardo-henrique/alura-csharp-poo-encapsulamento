class DigitalProduct : Product, IExpiry
{
    private string downloadLink;
    public DateTime PurchaseDate { get; }
    public string DownloadLink
    {
        get
        {
            return downloadLink;
        }
        set
        {
            if (value.Length > 0)
            {
                this.downloadLink = value;
            }
        }
    }

    public DigitalProduct(string name, string description, decimal price, string image, string downloadLink) : base(name, description, price, image)
    {
        this.DownloadLink = downloadLink;
    }

    public bool IsExpired()
    {
        return DateTime.Now > PurchaseDate.AddYears(2);
    }

    public override void Delivery(string address)
    {
        Console.WriteLine($"Enviando {Name} para o email {address} ");
    }
}