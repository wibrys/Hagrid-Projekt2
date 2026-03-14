public class Creature
{
    public string Name { get; set; }
    public string Species{ get; set; }
    public int DangerLevel { get; set; }
    public int Age { get; set; }
    public string Sound { get; set; }   

    public string GoodOrBad()
    {
        if (DangerLevel >= 6)
        {
            return "This creature is dangerous.";
        }
        else
        {
            return "This creature is not dangerous.";
        }
    }

    


    public Creature(string name, string species, int dangerLevel, int age, string sound)
    {
        Name = name;
        Species = species;
        DangerLevel = dangerLevel;
        Age = age;
        Sound=sound;
        
    }
    
    public void PrintInfo()
    {
    Console.WriteLine("Name: " + Name);
    Console.WriteLine("Species: " + Species);
    Console.WriteLine("Danger Level: " + DangerLevel);
    Console.WriteLine("Age: " + Age);

    }

    public void MakeSound()
    {
        Console.WriteLine($"Kreatur macht: {Sound}");
    }
    List<Creature> kreaturen = new List<Creature>();


}

