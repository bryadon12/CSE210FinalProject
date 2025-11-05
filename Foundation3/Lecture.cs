public class Lecture : Event
{
    private string _speaker;
    private int _capacity;

    public Lecture(string title, string description, string time, Address address, string type, string date, string speaker, int capacity) : base(title, description, time, address, type, date)
    {
        _capacity = capacity;
        _speaker = speaker;
    }

    public override string FullDetails()
    {
        return $"{Details()}\nSpeaker: {_speaker}\nCapacity: {_capacity}";
    }
}