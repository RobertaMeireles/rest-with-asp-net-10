using RestWithASPNET10.Model;
using RestWithASPNET10.Services.Interfaces;

namespace RestWithASPNET10.Services
{
    public class PersonServices : IPersonServices
    {
        public List<Person> FindAll()
        {
            List<Person> list = new List<Person>();
            for(int i = 0; i < 8; i++) {
                list.Add(MockPerson(i));
            }
            return list;
        }

        // -----------------------------------------------------------
        public Person FindById(long id)
        {
            var person = MockPerson((int) id);
            return person;
        }

        // -----------------------------------------------------------
        public Person Create(Person person)
        {
            person.Id = new Random().Next(1,100); // Simulated
            return person;
        }

        // -----------------------------------------------------------
        public Person Update(Person person)
        {
            return person;
        }

        // -----------------------------------------------------------
        public void Delete(long id)
        {
            // Simulated logic.
        }

        // -----------------------------------------------------------
        public Person MockPerson(int i)
        {
            var person = new Person
            {
                Id = new Random().Next(1, 100),
                FirstName = "John " + i,
                LastName = "Doe " + i,
                Address = "123 Main " + i,
                Gender = "Male"

            };
            return person;
        }
    }
}
