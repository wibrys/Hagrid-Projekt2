public class Student
{
    public string Name {get;set;}
    public  HogwartHouse House {get;set;}
    public int Year {get;set;}

    public Student (string name,  HogwartHouse house, int year)
    {
        this.Name=name;
        this.House=house;
        this.Year=year;
    }
    
     public List<Creature> AssignedCreatures = new List<Creature>();
}