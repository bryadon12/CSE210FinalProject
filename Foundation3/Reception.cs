public class Reception : Event
{
    private string _email;

    public Reception(string title, string description, string time, Address address, string type, string date, string email) : base(title, description, time, address, type, date)
    {
        _email = email;
    }

    public override string FullDetails()
    {
        return $"{Details()}\nRSVP to {_email}";
    }
}