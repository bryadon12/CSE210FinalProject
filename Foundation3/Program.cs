class Program
{
    public static void Main(String[] args)
    {
        Address address = new Address("234 Main st.", "Rexburg", "ID", "USA");
        Reception reception = new Reception("Reception", "Come celebrate and eat dinner with us", "5pm", address, "Reception", "Nov 05 2025", "email@gmail.com");

        Lecture lecture = new Lecture("Social Studies", "Come learn about WW1", "2pm", address, "Lecture", "Nov 08 2025", "Peter Griffin", 400);

        OutdoorGathering outdoorGathering = new OutdoorGathering("Spikeball", "Come play spikeball with us", "4pm", address, "Outdoor Gathering", "Nov 06 2025", "Clear Skies");


        Console.WriteLine(reception.Details());
        Console.WriteLine(reception.ShortDescription());
        Console.WriteLine(reception.FullDetails());
        Console.WriteLine();

        Console.WriteLine(lecture.Details());
        Console.WriteLine(lecture.ShortDescription());
        Console.WriteLine(lecture.FullDetails());
        Console.WriteLine();

        Console.WriteLine(outdoorGathering.Details());
        Console.WriteLine(outdoorGathering.ShortDescription());
        Console.WriteLine(outdoorGathering.FullDetails());
        Console.WriteLine();

    }
}