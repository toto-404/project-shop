class Product
{
    private string? name;
    private double price;

    //p3

    private Supplier supplier;// ref; Supplier.cs

    public Supplier GetSupplier()
    {
        return supplier;
    }

    public Supplier SetSupplier(Supplier supplier)
    {
        this.supplier = supplier;
    }

    //accesseur get/set pour les attributs pour name

    //rappel: Get = Lire et Set = Ecrire

    public string? GetName()
    {
        return name;
    }

    public void SetName(string name)
    {
        this.name = name;
    }

    //accesseur get/set pour les attributs pour price

    public double GetPrice()
    {
        return price;
    }

    public void SetPrice(double price)
    {
        this.price = price;
    }

    //p2

    public Product()
    {
        
    }

    public Product( string name, double price)
    {
        this.name = name;
        this.price = price;
    }
}
