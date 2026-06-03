namespace Firsthomework1.BL
{
    using BCrypt.Net;

    public class EditFullUser
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }


    }
    



    public class Users
    {
        int id;
        string name;
        string email;
        string password;
        bool active = true;
        static List<Users> usersList = new List<Users>();


        public Users()
        {

        }
        public Users(int id, string name, string email, string password, bool active)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
            Active = active;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public bool Active { get => active; set => active = value; }
    
     public static int insert(Users user)
        {
            foreach (Users u1 in usersList)
            {
                if ((u1.Id == user.Id) || (u1.Email.Equals(user.Email)))//checking if the user inserted is with the same email or id 
                {
                    return 0;
                }
            }
            string tempass = user.password;
            string hashpass = BCrypt.HashPassword(tempass);
            user.password = hashpass;
            usersList.Add(user);// adding if the user is not exist
            return 1;
        }

        public static List<Users> read()
        {
            return usersList;// returning the list of users 
        }



        public static int register(Users user)
        {
            return insert(user);
        }



        //public static Users login(Users user)
        //{
        //    foreach(Users userCheck in usersList)
        //    {
        //        if(string.Equals(userCheck.email, user.email, StringComparison.OrdinalIgnoreCase))
        //        {
        //            if (BCrypt.Verify(user.password, userCheck.password))
        //            {
        //                return userCheck;
        //            }
                 
        //        }
        //    }

        //    return null;
        //}

        public static Users login(Users user)
        {
            DBservices db = new DBservices();
            Users dbUser = db.ReadLoginUser(user.Email.ToLower());
            if (dbUser == null)
            {
                return null;
            }

            if (BCrypt.Verify(user.password, dbUser.password))
                {
                    return dbUser;
                }
            else
            {
                return null;
            }
        }


        public static int insertUserDB(Users user)
        {
            DBservices db = new DBservices();
            string lowerEmail = user.email.ToLower();
            Users dbUser = db.ReadLoginUser(lowerEmail);
            if (dbUser == null)
            {
                user.email = lowerEmail;
                string tempass = user.password;
                string hashpass = BCrypt.HashPassword(tempass);
                user.password = hashpass;
                db.InsertUser(user);
                return 1;
            }
            else
            {
                return 0;
            }
        }


        public static Users readLoginUser(Users user)
        {
            return login(user);
            
        }
        

        public static int editUser (EditFullUser user)
        {
            DBservices db = new DBservices();
            EditFullUser newUser = new EditFullUser();
            if(user.Password != "")
            {
                string newHashPassword = BCrypt.HashPassword(user.Password);
                newUser.Password = newHashPassword;
            }
            else
            {
                newUser.Password = user.Password;
            }

            
            newUser.Id = user.Id;
            newUser.UserName = user.UserName;
           
            return db.EditUser(newUser);
        }

       
    }


}

