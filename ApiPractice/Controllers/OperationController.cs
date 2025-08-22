using ApiPractice.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Xml.Linq;

namespace ApiPractice.Controllers

{

    [Route("api/[controller]")]
    [ApiController]
    public class OperationController : ControllerBase
    {
        private IPeopleServices _peopleServices;
        public OperationController(IPeopleServices peopleServices)
        {
            _peopleServices = peopleServices;
        }


        [HttpGet("All")]
        public List<People> GetPeople() => DataBaseSimulation.People;

        //Primera opcion sin validacion
        //[HttpGet("{id}")]
        //public People Get(int id) => DataBaseSimulation.People.First(p => p.Id == id);

        //Segunda opcion con validacion
        [HttpGet("{id}")]
        public ActionResult<People> Get(int id)
        {
            var people = DataBaseSimulation.People.FirstOrDefault(p => p.Id == id);
            if (people == null)
            {
                return NotFound();
            }
            return Ok(people);
        }  

        //Buscar por coincidencia
        [HttpGet("search/{search}")]
        public List<People> Get(string search) => DataBaseSimulation.People.Where(p => p.Name.ToUpper().Contains(search.ToUpper())).ToList();

        [HttpPost]
        public IActionResult Add(People person) {
        
            if (!_peopleServices.Validator(person))
            {
                return BadRequest();
            }
            return NoContent();
        }
        
        
    }

    
    public class DataBaseSimulation
        {
            public static List<People> People = new List<People>{

                new People()
                {  
                    Id = 1,
                    Name = "Joaquin",
                    Surname = "Gil",
                    Age = 25,
                },
                new People()
                {
                    Id = 2,
                    Name = "María",
                    Surname = "Lopez",
                    Age = 30,
                },
                new People()
                {
                    Id = 3,
                    Name = "Carlos",
                    Surname = "Martinez",
                    Age = 28,
                },
                new People()
                {
                    Id = 4,
                    Name = "Ana",
                    Surname = "Fernandez",
                    Age = 22,
                },
                new People()
                {
                    Id = 5,
                    Name = "Luis",
                    Surname = "Perez",
                    Age = 35,
                }
            };
    }

    public class People ()
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Surname { get; set; }
            public int Age { get; set; }
    };  
}
