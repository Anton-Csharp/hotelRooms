using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace project
{
    internal class BD
    {
        private static string server = "localhost";
        private static string database = "hotel";
        private static string username = "root";
        private static string password = "root";
        static MySqlConnection con;
        public static void Connection()
        {
            con = new MySqlConnection($"SERVER ={server};database ={database};username = {username};password={password};");
            SwitchCon();
            SwitchCon();
        }
        private static void SwitchCon()
        {
            if (con.State == System.Data.ConnectionState.Open)
            {
                con.Close();
            }
            else
            {
                con.Open();
            }
        }
        public static string RegisterUser(string login, string pass,string name,string num)
        {
            SwitchCon();
            var com = new MySqlCommand("Select id from user where login = @l", con);
            com.Parameters.AddWithValue("@l", login);
            var data = com.ExecuteScalar();
            SwitchCon();
            if (data != null)
            {
                return "Такой логин уже существует";
            }
            SwitchCon();
            com = new MySqlCommand("insert into user(login,password,Name,number) value (@l,@p,@Na,@n)", con);
            com.Parameters.AddWithValue("@l", login);
            com.Parameters.AddWithValue("@p", pass);
            com.Parameters.AddWithValue("@Na", name);
            com.Parameters.AddWithValue("@n", num);
            com.ExecuteNonQuery();
            SwitchCon();
            return "OK";
        }
        public static bool AuthUser(string login, string pass)
        {
            SwitchCon();
            var com = new MySqlCommand("Select id,login from user where login= @l and password = @p", con);
            com.Parameters.AddWithValue("@l", login);
            com.Parameters.AddWithValue("@p", pass);
            var reader = com.ExecuteReader();
            while (reader.Read())
            {
                User.Id = reader.GetInt32("id");
                User.Name = reader.GetString("login");
            }
            SwitchCon();
            return User.Id > 0;
        }
        public static void createOrder(int num,int count,string classroom,string date,int id)
        {
            SwitchCon();
            var com = new MySqlCommand("insert into room(number,countroom,classroom,date,userid) value (@n,@c,@cl,@d,@us)", con);
            com.Parameters.AddWithValue("@n", num);
            com.Parameters.AddWithValue("@c", count);
            com.Parameters.AddWithValue("@cl", classroom);
            com.Parameters.AddWithValue("@d", date);
            com.Parameters.AddWithValue("@us", id);
            com.ExecuteNonQuery();
            SwitchCon();
        }
        public static void AprovOrder()
        {
            SwitchCon();
            var com = new MySqlCommand("UPDATE users SET isApr= true WHERE userid = @id", con);
            com.Parameters.AddWithValue("@id", User.Id);
        }
        public static void deleteOrder()
        {
            SwitchCon();
            var com = new MySqlCommand("delete from room where userid = @id;", con);
            com.Parameters.AddWithValue("@id", User.Id);
            com.ExecuteNonQuery();
            SwitchCon();

        }
        public static bool updOrder()
        {
            SwitchCon();
            var com = new MySqlCommand("select isapr from room where userid = @id", con);
            com.Parameters.AddWithValue("@id", User.Id);
            var reader = com.ExecuteReader();
            while (reader.Read())
            {
                User.apr = reader.GetBoolean("isApr");
            }
            SwitchCon();
            return true;
        }
    }
}
