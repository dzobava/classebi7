class Student
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }
    public int StudentId { get; set; }
    public int GroupId { get; set; }

    public Student(string name, string surname, int age, int studentId, int groupId)
    {
        Name = name;
        Surname = surname;
        Age = age;
        StudentId = studentId;
        GroupId = groupId;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"სახელი: {Name}");
        Console.WriteLine($"გვარი: {Surname}");
        Console.WriteLine($"ასაკი: {Age}");
        Console.WriteLine($"სტუდენტის ID: {StudentId}");
        Console.WriteLine($"ჯგუფის ID: {GroupId}");
    }
}

class Program
{
    static void Main()
    {
        Student student1 = new Student("nika", "dzobava", 25, 2000, 02);
        student1.PrintInfo();
    }
}
