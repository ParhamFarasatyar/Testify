using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Application.BaseInfos.PersonManagement.SearchPersons;
using Testify.Domain.BaseInfo.Persons;

namespace Testify.Persistence.DataAccess.BaseInfos.PersonManagement;

public class PersonDataAccess(IDb db, ISearchPersons searchPersons) : IPersonDataAccess
{
    public void Delete(int id)
    {
        var person = GetById(id);

        if (person is null)
            return;

        db.Remove(person);
    }

    public Person GetById(int id)
    {
        return searchPersons.Respond(new ISearchPersons.Request
        {
            Id = id
        }).SingleOrDefault(p => p.Id == id);
    }

    public void Update(Person person)
    {
        db.Update(person);
    }
}