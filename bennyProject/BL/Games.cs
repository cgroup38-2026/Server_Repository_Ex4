using System.Reflection.Metadata.Ecma335;
namespace Firsthomework1.BL
{
    public class UserGame
    {
        public Games NewGame { get; set; }
        public int UserId { get; set; }
    }

    public class AddToCart
    {
        public int GameId { get; set; }
        public int UserId { get; set; }
    }
    public class Games
    {
        int id;
        string name;
        string streamUrl;
        string image;
        string releaseDate;
        string reviewSummary;
        int? price;
        List<string>? tags;
        bool? windows;
        bool? linux;
        bool? mac;
         List<Games> gamesList = new List<Games>();

        public Games() { }

        public Games(int id, string name, string streamUrl, string image, string releaseDate,
            string reviewSummary, int price, List<string> tags, bool windows, bool linux, bool mac)
        {
            Id = id;
            Name = name;
            StreamUrl = streamUrl;
            Image = image;
            ReleaseDate = releaseDate;
            ReviewSummary = reviewSummary;
            Price = price;
            Tags = tags;
            Windows = windows;
            Linux = linux;
            Mac = mac;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string StreamUrl { get => streamUrl; set => streamUrl = value; }
        public string Image { get => image; set => image = value; }
        public string ReleaseDate { get => releaseDate; set => releaseDate = value; }
        public string ReviewSummary { get => reviewSummary; set => reviewSummary = value; }
        public int? Price { get => price; set => price = value; }
        public List<string>? Tags { get => tags; set => tags = value; }
        public bool? Windows { get => windows; set => windows = value; }
        public bool? Linux { get => linux; set => linux = value; }
        public bool? Mac { get => mac; set => mac = value; }

        public static int insert(Games game, int userId)
        {
            DBservices db = new DBservices();
            Games insertedGame = new Games();
            if (db.readGame(game.Name) == null)
            {
                db.Insert(game);
                insertedGame = db.readGame(game.name);
                db.insertUserGame(userId, insertedGame.Id);
                return 1;
            }
            else
            {
                return 0;
            }
        }



        public static int addGame(int gameId, int userId)
        {
            DBservices db = new DBservices();
            db.insertUserGame(userId, gameId);
            return 1;
        }
        public static List<Games> read()
        {
            DBservices db = new DBservices();
            return db.readAllGames();
        }

        public static List<Games> getUserGames(int userId)
        {
            DBservices db = new DBservices();
            List<int> gamesId = new List<int>();
            gamesId = db.getUsersGamesId(userId);
            List<Games> userGames = new List<Games>();
            for(int i = 0; i < gamesId.Count; i++)
            {
                userGames.Add(db.readGame(gamesId[i]));
            }
            return userGames;
        }

        public static List<Games> readGetByName(string name, int userId)
        {
            
                
            List<Games> specipicGames = new List<Games>();
            foreach (Games game in getUserGames(userId) )
            {
                if (game.Name.Contains(name, StringComparison.OrdinalIgnoreCase))//checking if the word that sent to us is inside the name of a game
                {
                    specipicGames.Add(game);// if it is , the game is added
                }
            }
            return specipicGames; // returning a new list 
        }

        //public static void deleteGame(int id)
        //{
        //    Games dbGames = new Games();

        //    for (int i=0;i<dbGames.gamesList.Count;i++)
        //    {
        //        if(dbGames.gamesList[i].Id == id)
        //        {
        //            dbGames.gamesList.RemoveAt(i);
        //            return;
        //        }

        //    }
        //}


        public static int UpdateGame(Games game)
        {
            List<Games> allGames = new List<Games>();
           DBservices dBservices = new DBservices();
            allGames = dBservices.readAllGames();
            for(int i = 0; i < allGames.Count; i++)
            {
                if (allGames[i].Name.Equals(game.Name, StringComparison.OrdinalIgnoreCase))
                {
                    return dBservices.EditGame(game);
                }

            }
            return -50;
          

        }

        public static List <Games> getGamesWithTag(string tag)
        {
            DBservices db = new DBservices();
            List <Games> tagGames = new List<Games>();
            List<int> gamesId = new List<int>();
            gamesId = db.getGamesWithTag(tag);
            for(int i = 0; i < gamesId.Count; i++)
            {
                tagGames.Add(db.readGame(gamesId[i]));
            }
            return tagGames;
        }


   

        public static List<string> getAllTags()
        {
            DBservices db = new DBservices();
            return db.getAllTgs();
        }

        public static int InsertGames(Games[] games)
        {

            DBservices db = new DBservices();

            for (int i = 0; i < games.Length; i++)
            {
                db.Insert(games[i]);
            }
            return 1;
        }

        public static int DeleteUserGame(int userId, int gameId)
        {
            DBservices db = new DBservices();
            return db.DeleteUserGame(userId, gameId);
        }


        public static List <Games> getRecommendGames(int userId)
        {
            DBservices db = new DBservices();
            List <string> tags = new List<string>();
            List<Games> userGames = new List<Games>();
            List <Games> recomGames = new List<Games> ();
            List <Games> recomGamesToReturn = new List<Games> ();
            tags = db.getAllUserTags(userId);
            if (tags == null || tags.Count == 0) return recomGamesToReturn;
            tags.Sort();

            string mostFrequentTag = tags[0];
            int maxCount = 1;

            string currentTag = tags[0];
            int currentCount = 1;

            for (int i = 1; i < tags.Count; i++)
            {
                if (tags[i] == currentTag)
                {
                    currentCount++;
                }
                else
                {
                    if (currentCount > maxCount)
                    {
                        maxCount = currentCount;
                        mostFrequentTag = currentTag;
                    }

                    currentTag = tags[i];
                    currentCount = 1;
                }
            }

            if (currentCount > maxCount)
            {
                mostFrequentTag = currentTag;
            }

            recomGames = getGamesWithTag(mostFrequentTag);
            userGames = getUserGames(userId);
            foreach (Games game in userGames)
            {
                recomGames.Remove(game);
            }
            if (recomGames.Count <= 5)
            {
                recomGamesToReturn = recomGames;
            }
            else
            {
                recomGamesToReturn = recomGames.GetRange(0, 5);
            }
            return recomGamesToReturn;
            
        }
        public static List<Games> getGamesWithMultipleTags(List<string> tags)
        {
            if (tags == null || tags.Count == 0) return new List<Games>();

            List<Games> tagGames = getGamesWithTag(tags[0]);

            for (int i = 1; i < tags.Count; i++)
            {
                List<Games> nextTagGames = getGamesWithTag(tags[i]);
                tagGames = tagGames.Intersect(nextTagGames).ToList();
            }

            return tagGames;
        }


        // override equal method to identify equal games by thier name
        public override bool Equals(object obj)
        {
            if (obj is Games otherGame)
            {
                return this.Name == otherGame.Name; 
            }
            return false;
        }
        public override int GetHashCode()
        {
            
            if (this.Name == null)
            {
                return 0;
            }
            else
            {
               
                return this.Name.GetHashCode();
            }
        }
    }
}






