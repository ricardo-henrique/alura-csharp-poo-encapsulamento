class Database
{
    List<Product> products = new List<Product>
    {

    };

    public Product SearchProductByName(string name)
    {
        foreach (var p in products)
        {
            if (p.Name.Equals(name))
            {
                return p;
            }
        }

        return null;
    }
}