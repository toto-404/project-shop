class Order
{
    // private int orderNumber;
    // private double totalAmount;
    // private bool isPaid;


    //partie 3 tranformation
    public int orderNumber;
    public double totalAmount;
    public bool isPaid;

    //p3
    private Customer customer; //attribut customer avec type Customer; ref Customer.cs
    private List<Product> products = new List<Product>(); // ref Product.cs

    //p2

    public Order()
    {
        
    }

    public Order(int ordernum, double totalamnt, bool ispaid)
    {
        this.orderNumber = ordernum;
        this.totalAmount = totalamnt;
        this.isPaid = ispaid;
    }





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