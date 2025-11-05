public class OutdoorGathering : Event
{
    private string _statementOfWeather;

    public OutdoorGathering(string title, string description, string time, Address address, string type, string date, string statementOfWeather) : base(title, description, time, address, type, date)
    {
        _statementOfWeather = statementOfWeather;
    }

    public override string FullDetails()
    {
        return $"{Details()}\n{_statementOfWeather}";
    }
}