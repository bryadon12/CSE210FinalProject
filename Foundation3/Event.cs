
public class Event
{
    private string _title;
    private string _description;
    private string _time;
    private Address _address;
    private string _type;
    private string _date;


    public Event(string title, string description, string time, Address address, string type, string date)
    {
        _title = title;
        _description = description;
        _time = time;
        _address = address;
        _type = type;
        _date = date;
    }

    public string Details()
    {
        return $"{_title}\n{_description}\n{_time}\n{_address}";
    }

    public string ShortDescription()
    {
        return $"{_type}: {_title}\n{_date}";
    }

    public virtual string FullDetails()
    {
        return ShortDescription();
    }
}
