namespace project_shop;

//Classe Product
class Product
{
    private string? name;
    private double price;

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
}

//Class Customer
class Customer
{
    private string? firstName;
    private string? lastName;
    private string? email;

    public string? GetFirstName()
    {
        return firstName;
    }

    public string? GetLastName()
    {
        return lastName;
    }

    public string? GetEmail()
    {
        return email;
    }

    public void SetFirstName(string firstName)
    {
        this.firstName = firstName;
    }

    public void SetLastName(string lastName)
    {
        this.lastName = lastName;
    }

    public void SetEmail(string email)
    {
        this.email = email;
    }
}

//class order

class Order
{
    // private int orderNumber;
    // private double totalAmount;
    // private bool isPaid;


    //partie 3 tranformation
    public int orderNumber;
    public double totalAmount;
    public bool isPaid;





        //partie 2 avec les accesseurs get/set

    //     public int GetOrderNumber()
    //     {
    //         return orderNumber;
    //     }
    //     public double GetTotalAmount()
    //     {
    //         return totalAmount;
    //     }
    //     public bool GetIsPaid()
    //     {
    //         return isPaid;
    //     }

    //     public void SetOrderNumber(int orderNumber)
    //     {
    //         this.orderNumber = orderNumber;
    //     }
    //     public void SetTotalAmount(double totalAmount)
    //     {
    //         this.totalAmount = totalAmount;
    //     }
    //     public void SetIsPaid(bool isPaid)
    //     {
    //         this.isPaid = isPaid;
    //     }
    // 
}

// claass Item avec les propriétés

class Item
{
    private string? name;
    private double price;
    private int quantity;

// propriétés pour les attributs de la classe Item
    public string? Name
    {
        get {return name;}
        set {name = value;}
    }

    public double Price
    {
        get {return price;}
        set {price = value;}
    }

    public int Quantity
    {
        get  {return quantity;}
        set  {quantity = value;}
    }

}

// class Supplier

class Supplier
{
    private string? name;
    private string? city;
    private string? phone;

    public string? Name
    {
        get {return name;}
        set {name = value;}
    }

    public string? City
    {
        get {return city;}
        set {city = value;}
    }

    public string? Phone
    {
        get {return phone;}
        set {phone = value;}
    }
}

//classe category

class Category
{
    private string? name;
    private string? description;

    public string? Name
    {
        get {return name;}
        set {name = value;}
    }

    public string? Description
    {
        get {return description;}
        set {description = value;}
    }
}

//classe ProductID
// avec propriété en lecture seule pour l'identifiant du produit

class ProductId
{
    private int id;
    private string? name;
    private double price;
    static int nextId = 0;

    //l'id avec propriété en lecture seule

    public int Id
    {
        get;
    }

//les restes sont possible de lire et d'écrire/modifier
    public string? Name
    {
        get {return name;}
        set {name = value;}
    }

    public double Price
    {
        get {return price;}
        set {price = value;}
    }

    //constructeur pour initialiser l'id automatiquement
    public ProductId(string? name, double price)
    {
        this.name = name;
        this.price = price;
        nextId++;
        this.Id = nextId;  
    }
}


class Program
{
    static void Main(string[] args)
    {
        //cree le produit
        Product produit = new Product ();
        produit.SetName("Laptop");
        produit.SetPrice(1200.00);

        //affiche le produit
        Console.WriteLine($"Nom de produit: {produit.GetName()}");
        Console.WriteLine($"Prix de produit: {produit.GetPrice()}");


        //cree le client
        Customer client = new Customer();

        client.SetFirstName("Alice");
        client.SetLastName("Martin");
        client.SetEmail("alice@email.com");

        //affiche le  client
        Console.WriteLine($"Prénom:{client.GetFirstName()}");
        Console.WriteLine($"Nom:{client.GetLastName()}");
        Console.WriteLine($"Email:{client.GetEmail()}");


        Order commande = new Order();
        //modification de la partie 2 en partie 3 pour assigner les valeurs de la commande sans utiliser les accesseurs get/set
        commande.orderNumber = 1001;
        commande.totalAmount = 300.00;
        commande.isPaid = true;

        //affiche la commande
        //modification de la partie 2 en partie 3 pour afficher les valeurs de la commande sans utiliser les accesseurs get/set
        Console.WriteLine($"Numéro de commande: {commande.orderNumber}");
        Console.WriteLine($"Montant total: {commande.totalAmount}");
        Console.WriteLine($"Commande payée: {commande.isPaid}");

        // cree et affiche un item avec les propriétés

        //cree un item et utilise les propriétés pour assigner les valeurs
        Item valeurs = new Item();
        valeurs.Name = "Smartphone";
        valeurs.Price = 800.00;
        valeurs.Quantity = 25;

        //affiche les valeurs de l'item en utilisant les propriétés
        Console.WriteLine($"Nom: {valeurs.Name}");
        Console.WriteLine($"Prix: {valeurs.Price}");
        Console.WriteLine($"Quantité: {valeurs.Quantity}");


        //cree un fournisseur et utilise les propriétés pour assigner les valeurs

        Supplier fournisseur = new Supplier();
        fournisseur.Name = "TechSupply";
        fournisseur.City = "Paris";
        fournisseur.Phone = "0102030405";

        //affiche les valeurs du fournisseur en utilisant les propriétés
        Console.WriteLine($"Nom: {fournisseur.Name}");
        Console.WriteLine($"Ville: {fournisseur.City}");
        Console.WriteLine($"Téléphone: {fournisseur.Phone}");

        //cree une catégorie et utilise les propriétés pour assigner les valeurs

        Category electronics = new Category();
        Category books = new Category();
        Category clothing = new Category();

        electronics.Name = "Electronics";
        electronics.Description = "Electronic devices";

        books.Name = "Books";
        books.Description = "Books and literature";

        clothing.Name = "Clothing";
        clothing.Description = "Clothes and accessories";

        //affiche les valeurs de la catégorie en utilisant les propriétés
        Console.WriteLine($"Nom: {electronics.Name}");
        Console.WriteLine($"Description: {electronics.Description}");

        Console.WriteLine($"Nom: {books.Name}");
        Console.WriteLine($"Description: {books.Description}");
        
        Console.WriteLine($"Nom: {clothing.Name}");
        Console.WriteLine($"Description: {clothing.Description}");

        //cree un produit avec un identifiant en utilisant la classe productId avec le constructeur pour initialiser l'id automatiquement

        ProductId laptop  = new ProductId("Laptop",600.00);
        
        // ProductId smartphone  = new ProductId("Smartphone",800.00);
        //affiche les valeurs du produit avec l'identifiant en utilisant les propriétés

        Console.WriteLine($"Id: {laptop.Id}");
        Console.WriteLine($"Nom: {laptop.Name}");
        Console.WriteLine($"Prix: {laptop.Price}");

        // Console.WriteLine($"Id: {smartphone.Id}");
        // Console.WriteLine($"Nom: {smartphone.Name}");
        // Console.WriteLine($"Prix: {smartphone.Price}");


    }
}
