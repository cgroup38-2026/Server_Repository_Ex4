using Microsoft.AspNetCore.Mvc;
using Firsthomework1.BL;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Firsthomework1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]




    public class UsersController : ControllerBase
    {
        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<Users> Get()
        {
            return Users.read();//applying read method through the User class
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }




        //[HttpPost("Login")]
        //public IActionResult loginPost([FromBody] Users user1)
        //{
        //    Users tempUser = Users.login(user1);
        //    if (tempUser != null)
        //    {
        //        return Ok(tempUser);
        //    }
        //    else {
        //        return Ok(new {});
        //    }


        //}


        [HttpPost("Login")]
        public Users PostLog([FromBody] Users user)
        {
            return Users.readLoginUser(user);

        }


        [HttpPost("EditFullUser")]
        public int PostEditFullUser([FromBody] EditFullUser user)
        {
            return Users.editUser(user);

        }

      


        // POST api/<UsersController>
        [HttpPost]
        public int Post(Users user)
        {
           return Users.insertUserDB(user);
            
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {

        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }


        


    }
}
