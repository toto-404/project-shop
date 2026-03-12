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

    //p2

    public Customer()
    {
        
    }

    public Customer(string firstname, string lastname, string email)
    {
        this.firstName = firstname;
        this.lastName = lastname;
        this.email = email;
    }
}