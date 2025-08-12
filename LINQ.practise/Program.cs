

List<Student> Students = new List<Student>()
{
    new Student
    {
        Id = Guid.NewGuid(),
        FirstName = "Nodirkhanjon",
        LastName = "Abdumurotov",
        Age = 23,
        Gender = 0,
        Status = Status.Inactive,
        DateOfStart = new DateTime(2020 - 01 - 01),
        DateOfEnd = DateTime.Now
    },
    
    new Student
    {
        Id = Guid.NewGuid(),
        FirstName = "Mustafo",
        LastName = "Ravshanov",
        Age = 20,
        Gender = 0,
        Status = 0,
        DateOfStart = new DateTime(2023 - 01 - 01),
        DateOfEnd = DateTime.Now
    },
    
    new Student
    {
        Id = Guid.NewGuid(),
        FirstName = "Oybek",
        LastName = "Ne'matov",
        Age = 21,
        Gender = 0,
        Status = Status.Inactive,
        DateOfStart = new DateTime(2022 - 01 - 01),
        DateOfEnd = DateTime.Now
    },
    
    new Student
    {
        Id = Guid.NewGuid(),
        FirstName = "Bobur",
        LastName = "Mengliyev",
        Age = 24,
        Gender = 0,
        Status = 0,
        DateOfStart = new DateTime(2019 - 01 - 01),
        DateOfEnd = DateTime.Now
    },
    new Student
    {
        Id = Guid.NewGuid(),
        FirstName = "Aloiddin",
        LastName = "Akramov",
        Age = 15,
        Gender = 0,
        Status = Status.Active,
        DateOfStart = new DateTime(2022 - 01 - 01),
        DateOfEnd = DateTime.Now
    }
};

//  ----------------------------  Task 1  ---------------------------------
IEnumerable<string> results = from student in Students
        where student.Gender == 0
        select student.FirstName+" "+student.LastName;
        

foreach (string result in results)
{
    Console.WriteLine(result);
}

//  ----------------------------  Task 2  ---------------------------------
IEnumerable<string> results2 = from student in Students
    where student.Status == Status.Inactive
    select student.FirstName+" "+student.LastName;
        

foreach (string result in results2)
{
    Console.WriteLine(result);
}

//  ----------------------------  Task 3  ---------------------------------
IEnumerable<string> results3 = from student in Students
    where DateTime.Now.Year - student.Age >= 2000
    select student.FirstName+" "+student.LastName;
        

foreach (string result in results3)
{
    Console.WriteLine(result);
}

//  ----------------------------  Task 4  ---------------------------------
IEnumerable<string> results4 = from student in Students
    where student.Status == Status.Active && student.Age>20
    select student.FirstName+" "+student.LastName;

foreach (string result in results4)
{
    Console.WriteLine(result);
}

//  ----------------------------  Task 5  ---------------------------------
IEnumerable<string> results5 = from student in Students
    where DateTime.Now.Year-student.DateOfStart.Year>=16
    select student.FirstName+" "+student.LastName;

foreach (string result in results5)
{
    Console.WriteLine(result);
}

//  ----------------------------  Task 6  ---------------------------------
IEnumerable<String> results6 = 
    Students.Where(student=> DateTime.Now.Year-student.DateOfStart.Year>=18)
        .Select(student=>student.FirstName+" "+student.LastName);

foreach (var result in results6)
{
    Console.WriteLine(result);
}


//  ----------------------------  Task 7  ---------------------------------
IEnumerable<String> results7 = 
    Students.Where(student=>student.FirstName.StartsWith('A') || student.FirstName.StartsWith('I'))
        .Select(student=>student.FirstName+" "+student.LastName);

foreach (var result in results7)
{
    Console.WriteLine(result);
}


//  ----------------------------  Task 8  ---------------------------------
IEnumerable<String> results8 = 
    Students.Where(student=> student.FirstName.StartsWith(student.LastName.First()))
        .Select(student=>student.FirstName+" "+student.LastName);

foreach (var result in results8)
{
    Console.WriteLine(result);
}


//  ----------------------------  Task 9  ---------------------------------
IEnumerable<String> results9 = 
    Students.Where(student=>DateTime.Now.Year - student.DateOfEnd.Year <=student.Age-20)
        .Select(student=>student.FirstName+" "+student.LastName);

foreach (var result in results9)
{
    Console.WriteLine(result);
}

//  ----------------------------  Task 10  ---------------------------------
IEnumerable<String> results10 = 
    Students.Where(student=>student.Gender!=Gender.Female 
                            && student.Status==Status.Active 
                            && student.DateOfStart.Year <=DateTime.Now.Date.Year-2
                            && student.Age<16)
        .Select(student=>student.FirstName+" "+student.LastName);

foreach (var result in results10)
{
    Console.WriteLine(result);
}


public class Student
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public Gender Gender { get; set; }
    public Status Status { get; set; }
    public DateTime DateOfStart { get; set; }
    public DateTime DateOfEnd { get; set; }
}

public enum Gender
{
    Male=0,
    Female=1
}

public enum Status
{
    Active=0,
    Inactive=1
}