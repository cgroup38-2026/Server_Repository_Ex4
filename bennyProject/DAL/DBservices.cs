using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Text;
using Firsthomework1.BL;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;




/// <summary>
/// DBServices is a class created by me to provides some DataBase Services
/// </summary>
public class DBservices
{

    public DBservices()
    {

    }

    //--------------------------------------------------------------------------------------------------
    // This method creates a connection to the database according to the connectionString name in the web.config 
    //--------------------------------------------------------------------------------------------------
    public SqlConnection connect(String conString)
    {

        // read the connection string from the configuration file
        IConfigurationRoot configuration = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json").Build();
        string cStr = configuration.GetConnectionString(conString);
        SqlConnection con = new SqlConnection(cStr);
        con.Open();
        return con;
    }


    //--------------------------------------------------------------------------------------------------
    // This method inserts a student to the students table 
    //--------------------------------------------------------------------------------------------------
    public int Insert(Games game)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        string tagsString = string.Join(",", game.Tags);
        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Name", game.Name);
        paramDic.Add("@StreamUrl", game.StreamUrl);
        paramDic.Add("@Image", game.Image);
        paramDic.Add("@ReleaseDate", game.ReleaseDate);
        paramDic.Add("@ReviewSummary", game.ReviewSummary);
        paramDic.Add("@Price", game.Price);
        paramDic.Add("@Tags", tagsString);
        paramDic.Add("@Windows", game.Windows);
        paramDic.Add("@Mac", game.Mac);
        paramDic.Add("@Linux", game.Linux);


        cmd = CreateCommandWithStoredProcedureGeneral("SP_INSERT_GAME_2026", con, paramDic);          // create the command

        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }



    public int insertUserGame(int userId, int gameId)
    {
        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
       
        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@userId", userId);
        paramDic.Add("@gameId", gameId);

        cmd = CreateCommandWithStoredProcedureGeneral("userGameAdd", con, paramDic);          // create the command

        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }

    public int InsertUser(Users user)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        
        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Name", user.Name);
        paramDic.Add("@Email", user.Email);
        paramDic.Add("@Password", user.Password);
        paramDic.Add("@Active", user.Active);


        cmd = CreateCommandWithStoredProcedureGeneral("userInsertDaniel", con, paramDic);          // create the command

        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }



    //--------------------------------------------------------------------------------------------------
    // //This method Reads a user from the users table for login 
    //--------------------------------------------------------------------------------------------------
    public Users ReadLoginUser(string email)
    {

        SqlConnection con;
        SqlCommand cmd;
       


        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        Dictionary<string, object> parameters = new Dictionary<string, object>();
        parameters.Add("@Email", email); 

        cmd = CreateCommandWithStoredProcedureGeneral("SelectUserDaniel", con, parameters);          // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {
            Users user = null;

            if (dataReader.Read())
            {
                user = new Users();

               
                user.Id = Convert.ToInt32(dataReader["id"]);
                user.Name = dataReader["name"].ToString();
                user.Email = dataReader["email"].ToString();
                user.Password = dataReader["password"].ToString();
                user.Active = Convert.ToBoolean(dataReader["active"]);

            }
            return user;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }



    public Games readGame(string name)
    {
        SqlConnection con;
        SqlCommand cmd;



        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        Dictionary<string, object> parameters = new Dictionary<string, object>();
        parameters.Add("@Name", name);

        cmd = CreateCommandWithStoredProcedureGeneral("readGameDaniel", con, parameters);          // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {
            Games game = null;

            if (dataReader.Read())
            {
                game = new Games();


                game.Id = Convert.ToInt32(dataReader["id"]);
                game.Name = dataReader["name"].ToString();
                game.StreamUrl = dataReader["steamUrl"].ToString();
                game.Image = dataReader["image"].ToString();
                game.ReleaseDate = dataReader["releaseDate"].ToString();
                game.ReviewSummary = dataReader["reviewSummary"].ToString();
                game.Price = Convert.ToInt32(dataReader["price"]);
                game.Windows = Convert.ToBoolean(dataReader["windows"]);
                game.Mac = Convert.ToBoolean(dataReader["mac"]);
                game.Linux = Convert.ToBoolean(dataReader["linux"]);
            }
            return game;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }

    public Games readGame(int gameId)
    {
        SqlConnection con;
        SqlCommand cmd;



        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        Dictionary<string, object> parameters = new Dictionary<string, object>();
        parameters.Add("@Id", gameId);

        cmd = CreateCommandWithStoredProcedureGeneral("readGameByIdDaniel", con, parameters);          // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {
            Games game = null;

            if (dataReader.Read())
            {
                game = new Games();


                game.Id = Convert.ToInt32(dataReader["id"]);
                game.Name = dataReader["name"].ToString();
                game.StreamUrl = dataReader["steamUrl"].ToString();
                game.Image = dataReader["image"].ToString();
                game.ReleaseDate = dataReader["releaseDate"].ToString();
                game.ReviewSummary = dataReader["reviewSummary"].ToString();
                game.Price = Convert.ToInt32(dataReader["price"]);
                game.Windows = Convert.ToBoolean(dataReader["windows"]);
                game.Mac = Convert.ToBoolean(dataReader["mac"]);
                game.Linux = Convert.ToBoolean(dataReader["linux"]);
            }
            return game;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }

    public List<Games> readAllGames()
    {
        SqlConnection con;
        SqlCommand cmd;
        List<Games> games = new List<Games>();


        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
      
        

        cmd = CreateCommandWithStoredProcedureGeneral("readAllGamesDaniel", con, null);          // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {
            Games game = null;

            while (dataReader.Read())
            {
                game = new Games();


                game.Id = Convert.ToInt32(dataReader["id"]);
                game.Name = dataReader["name"].ToString();
                game.StreamUrl = dataReader["steamUrl"].ToString();
                game.Image = dataReader["image"].ToString();
                game.ReleaseDate = dataReader["releaseDate"].ToString();
                game.ReviewSummary = dataReader["reviewSummary"].ToString();
                game.Price = Convert.ToInt32(dataReader["price"]);
                game.Windows = Convert.ToBoolean(dataReader["windows"]);
                game.Mac = Convert.ToBoolean(dataReader["mac"]);
                game.Linux = Convert.ToBoolean(dataReader["linux"]);
                games.Add(game);
            }
            return games;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }

    public List<int> getUsersGamesId(int userId)
    {
        SqlConnection con;
        SqlCommand cmd;
        List<int> gamesId = new List<int>();


        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> parameters = new Dictionary<string, object>();
        parameters.Add("@UserId", userId);


        cmd = CreateCommandWithStoredProcedureGeneral("SelectGamesOfUserDaniel", con, parameters);          // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {
           

            while (dataReader.Read())
            {
                int gameId;


                gameId = Convert.ToInt32(dataReader["gameId"]);
                gamesId.Add(gameId);
            }
            return gamesId;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }


    //--------------------------------------------------------------------------------------------------
    // This method Edits user proflie
    // the model CCEC - Connect, Create Command, Execute, Close
    //--------------------------------------------------------------------------------------------------
    public int EditUser(EditFullUser user)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Id", user.Id);
        paramDic.Add("@UserName", user.UserName);
        paramDic.Add("@Password", user.Password);



        cmd = CreateCommandWithStoredProcedureGeneral("EditUserDaniel", con, paramDic);          // create the command

        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }



    //--------------------------------------------------------------------------------------------------
    // This method deletes a row from UsersGames table
    // the model CCEC - Connect, Create Command, Execute, Close
    //--------------------------------------------------------------------------------------------------
    public int DeleteUserGame(int userId, int gameId)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@UserId", userId);
        paramDic.Add("@GameId", gameId);


        cmd = CreateCommandWithStoredProcedureGeneral("DeleteUserGame", con, paramDic);          // create the command

        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }


    public int EditGame(Games game)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        string tagsString = string.Join(",", game.Tags);
        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Name", game.Name);
        paramDic.Add("@StreamUrl", game.StreamUrl);
        paramDic.Add("@Image", game.Image);
        paramDic.Add("@ReleaseDate", game.ReleaseDate);
        paramDic.Add("@ReviewSummary", game.ReviewSummary);
        paramDic.Add("@Price", game.Price);
        paramDic.Add("@Tags", tagsString);
        paramDic.Add("@Windows", game.Windows);
        paramDic.Add("@Mac", game.Mac);
        paramDic.Add("@Linux", game.Linux);



       

        cmd = CreateCommandWithStoredProcedureGeneral("UpdateGameDanielEli", con, paramDic);          // create the command

        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }

    public List<int> getGamesWithTag(string tag)
    {
        SqlConnection con;
        SqlCommand cmd;
        List<int> gamesId = new List<int>();


        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> parameters = new Dictionary<string, object>();
        parameters.Add("@Tag", tag);


        cmd = CreateCommandWithStoredProcedureGeneral("getGamesWithTagDaniel", con, parameters);          // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {


            while (dataReader.Read())
            {
                int gameId;


                gameId = Convert.ToInt32(dataReader["gameId"]);
                gamesId.Add(gameId);
            }
            return gamesId;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }


    public List<string> getAllTgs()
    {
        SqlConnection con;
        SqlCommand cmd;
        List<string> tags = new List<string>();


        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

      


        cmd = CreateCommandWithStoredProcedureGeneral("getAllTagsDaniel", con, null);          // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {


            while (dataReader.Read())
            {
                string tag;


                tag = dataReader["tag"].ToString();
                tags.Add(tag);
            }
            return tags;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }





    public List <string> getAllUserTags(int userId)
    {
        SqlConnection con;
        SqlCommand cmd;



        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        Dictionary<string, object> parameters = new Dictionary<string, object>();
        parameters.Add("@Id", userId);

        cmd = CreateCommandWithStoredProcedureGeneral("getAllUserTagsDaniel", con, parameters);          // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {
            List<string> userTags = new List<string>();

            while (dataReader.Read())
            {
                string tag;


                tag = dataReader["tag"].ToString();

                userTags.Add(tag);
            }
            return userTags;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }

    //---------------------------------------------------------------------------------
    // Create the SqlCommand
    //---------------------------------------------------------------------------------
    private SqlCommand CreateCommandWithStoredProcedureGeneral(String spName, SqlConnection con, Dictionary<string, object> paramDic)
    {

        SqlCommand cmd = new SqlCommand(); // create the command object

        cmd.Connection = con;              // assign the connection to the command object

        cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

        cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

        cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

        if (paramDic != null)
            foreach (KeyValuePair<string, object> param in paramDic)
            {
                cmd.Parameters.AddWithValue(param.Key, param.Value);

            }


        return cmd;
    }

    // TODO - ADD ReadFlights METHOD
    

    // TODO - ADD ReadFlightsFrom METHOD


}
