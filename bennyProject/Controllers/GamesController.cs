using Firsthomework1.BL;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Firsthomework1.Controllers
{
  

    


    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        // GET: api/<GamesController>
        [HttpGet]
        public IEnumerable<Games> Get()
        {
            return Games.read();//applying read method through the Game class

        }
        // GET: api/<GamesController>
        [HttpGet ("GetByName")]
        public IEnumerable<Games> Get(string name, int userId)
        {
            return Games.readGetByName(name, userId);// applying readGetByName method through the Game class

        }

        [HttpGet("GetUserGames")]
        public List<Games> GetUserGames(int userId)
        {
            return Games.getUserGames(userId);

        }

        [HttpGet("GetAllTags")]
        public List<string> GetAllTags()
        {
            return Games.getAllTags();

        }
        [HttpGet("GetRecomGames")]
        public List<Games> GetRecomGames(int userId)
        {
            return Games.getRecommendGames(userId);

        }

        // GET api/<GamesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        [HttpPost("tag")]
        public List<Games> GetGameTag([FromBody] List<string> tags)
        {
            return Games.getGamesWithMultipleTags(tags);
        }

        // POST api/<GamesController>
        [HttpPost]
        public int Post([FromBody] UserGame usergame)
        {
            Games.insert(usergame.NewGame, usergame.UserId);
            return 1;
            
        }
        [HttpPost ("send")]
        public int Post([FromBody] Games[] games)
        {
            return Games.InsertGames(games);

        }

        [HttpPost("AddToCart")]
        public int PostAdd([FromBody] AddToCart add)
        {
            return Games.addGame(add.GameId, add.UserId);

        }

        // PUT api/<GamesController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Games game)
        {
            //int result = Games.UpdateGame(id, game);
            //if (result == 1)
            //{
            //    return Ok(1);
            //}
            //else
            //{
            //    return Ok(0); 
            //}
            return Ok(1);
        }

        [HttpPut("update")]
        public int PutUpdate([FromBody] Games game)
        {
            return Games.UpdateGame(game);
            
        }

        // DELETE api/<GamesController>/5
        [HttpDelete("{id}")]
        public int Delete( int id)
        {

            //Games.deleteGame(id);
            return 1;
            

        }

        [HttpDelete("UserGames")]
        public int Delete([FromBody] AddToCart del)
        {


            return Games.DeleteUserGame(del.UserId, del.GameId);


        }
    }

  


}
