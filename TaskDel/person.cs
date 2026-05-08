using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;

namespace TaskDel
{
    internal class Person
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public byte Age { get; set; }
        public static void PrintPerson(Person person)
        {
            Console.WriteLine($"Name: {person.Name}, Surname: {person.Surname}, Age: {person.Age}");
        }
    }
}
