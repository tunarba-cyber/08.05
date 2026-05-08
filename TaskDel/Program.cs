namespace TaskDel
{
    internal class Program
    {
        static void Main()
        {
            Person person = new Person { Name = "John", Surname = "Doe", Age = 30 };
            Person person2 = new Person { Name = "Jane", Surname = "Smith", Age = 25 };
            Person person3 = new Person { Name = "Alice", Surname = "Johnson", Age = 28 };
            List<Person> people = new List<Person>();
            people.Add(person);
            people.Add(person2);
            people.Add(person3);
            List<Person> john = people.FindAll(s=> s.Name=="John");
            john.ForEach(Person.PrintPerson);
            List<Person> surname = people.FindAll(s => s.Surname == "Smith");
            surname.ForEach(Person.PrintPerson);
            List<Person> age = people.FindAll(s => s.Age >26 );
            age.ForEach(Person.PrintPerson);
        }
    }
}
