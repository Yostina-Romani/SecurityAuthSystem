using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace SecurityAuthSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string Strconn = "server=localhost;port=3306;database=security_auth_db;uid=root;pwd=;";
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                string username = textBox1.Text;
                string password = textBox2.Text;
                string salt = SecurityHelper.Generatesalt();
                string hash = SecurityHelper.hash(password, salt);

                MySqlConnection conn = new MySqlConnection(Strconn);
                conn.Open();
                string query = "INSERT INTO users (username,passwordhash,salt)VALUES(@username,@hash,@salt)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@hash", hash);
                    cmd.Parameters.AddWithValue("@username", textBox1.Text);
                    cmd.Parameters.AddWithValue("@salt", salt);
                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("regitered successfully");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string pasword = textBox2.Text;
            string salt;
            string username2;
            using (MySqlConnection conn = new MySqlConnection(Strconn))
            {
                conn.Open();
                string query = "SELECT * FROM users WHERE username=@username";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    bool check = true;
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {

                        salt = reader["salt"].ToString();
                        string hash1 = reader["passwordhash"].ToString();


                        string hash = SecurityHelper.hash(pasword, salt);
                        if (hash == hash1)
                        {
                            MessageBox.Show("login successfully");
                        }
                        else
                        {
                            MessageBox.Show("invalid password");

                        }




                    }
                    else
                    {
                        MessageBox.Show("invalid username");
                    }

                }
            }
        }
    }
}