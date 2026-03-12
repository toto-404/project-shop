namespace project_shop;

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

        //p3 avec les constructeurs
        Supplier techsupply = new Supplier ("TechSupply", "Paris", "0102030405");
    }
}
