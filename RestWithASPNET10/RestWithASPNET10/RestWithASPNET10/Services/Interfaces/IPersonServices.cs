using RestWithASPNET10.Model;

namespace RestWithASPNET10.Services.Interfaces
{
    public interface IPersonServices
    {

        Person FindById(long id);

        List<Person> FindAll();

        Person Create(Person person);

        Person Update(Person person);

        void Delete(long id);


    }
}
