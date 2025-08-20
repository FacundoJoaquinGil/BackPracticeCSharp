using ApiPractice.Controllers;

namespace ApiPractice.Services
{
    public class PeopleServices : IPeopleServices 
    {
        public bool Validator(People people)
        {
            if (string.IsNullOrEmpty(people.Name))
            {
                return false;
            }
            return true;
        }
    }
}
