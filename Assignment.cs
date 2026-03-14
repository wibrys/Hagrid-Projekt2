public class Assignment
{
    public Student Student {get;set;}
    public Creature Creature {get;set;}

     public Assignment(Student student, Creature creature)
    {
        Student = student;
        Creature = creature;
    }
    
    public static void AssignCreature(Student s, Creature c)
    {
        s.AssignedCreatures.Add(c);
        Console.WriteLine($"Creature {c.Name}:{c.Species} wurde {s.Name} zugewiesen.");
    }
}



