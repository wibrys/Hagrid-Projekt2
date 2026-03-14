// See https://aka.ms/new-console-template for more information

Creature hedwig = new Creature("Hedwig","Snowy Owl",1,5,"Huhi");
Creature fang =new Creature("Fang", "dog", 1, 5, "Woof");
Creature buskbeak =new Creature("Buckbeak", "Hippogriff", 6, 15, "Screech");
Creature argagog =new Creature("Aragog", "Acromantula", 9, 60, "Hiss");
Creature norbert =new Creature("Norbert", "Dragon", 10, 1, "Roar");
Creature faweks =new Creature("Faweks", "Phoenix", 2, 100, "Roar");


Student harry = new Student("Harry", HogwartHouse.Gryffindor, 3);
Student draco = new Student("Draco", HogwartHouse.Slytherin, 3);
Student luna = new Student("Luna", HogwartHouse.Ravenclaw, 3);
Student cedric = new Student("Cedric", HogwartHouse.Hufflepuff, 3);
Student ron = new Student("Ron", HogwartHouse.Gryffindor, 3);
Student hermiona = new Student("Hermione", HogwartHouse.Gryffindor, 3);

List<Creature> kreaturen = new List<Creature>();
List<Student> hogwartsStudents = new List<Student>();

hedwig.PrintInfo();
fang.PrintInfo();

Assignment.AssignCreature(harry,hedwig);
Assignment.AssignCreature(ron,argagog);



Console.WriteLine("""
1 Add Creature
2 Show Creatures
3 Add Student
4 Assign Creature
5 Show Assignments
6 Statistics
7 Exit
""");


while()
Console.WriteLine("Choose one option");
string input=Console.ReadLine();

switch()
{
    case "1":
    Console.WriteLine("Gib Creature Name");
    string creatureName= Console.ReadLine();
    Console.WriteLine("Gib Creature Species");
    string creatureSpecies= Console.ReadLine();
    Console.WriteLine("DangerLevel von 1 bis 10");
    string creatureDL= Console.ReadLine();
    Console.WriteLine("sound");
    string creatureSouns=Console.ReadLine();
    kreaturen.Add(new Creature{Name=creatureName, Species=creatureSpecies,Age=c});

    break;

    case "2":

    break;
}
