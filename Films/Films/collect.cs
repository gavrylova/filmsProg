using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Films
{
    public partial class collect : Form
    {
        public static string conect = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\\films\\Films\\Films\\bin\\Debug\\films.mdb";
        OleDbConnection myconect;
        public collect()
        {
            InitializeComponent();
            myconect = new OleDbConnection(conect);
            myconect.Open();
            pictureBox1.Image = Properties.Resources.bpqsdph6ij5fnclg7exp;
          
        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void collect_Load(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBoxYear_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM [table] Where Код = @cod";
            OleDbCommand command = new OleDbCommand(sql, myconect);
            command.Parameters.AddWithValue("@cod", textBox1.Text); 
            OleDbDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                reader.Read();
                textBoxName.Text = reader["Назва"].ToString();
                textBoxGanre.Text = reader["Категорія"].ToString();
                textBoxreit.Text = reader["Рейтинг"].ToString();
                textBoxDirect.Text = reader["Режисер"].ToString();
                textBoxYear.Text = reader["Рік"].ToString();
                textBox2.Text = reader["Опис"].ToString();
            }
            else
            {
                MessageBox.Show("Фільм з таким кодом не знайдено!");
            }
            reader.Close();

            string cod = textBox1.Text;
            string namePic = cod + ".jpg";
            int maxC = Convert.ToInt32(cod);
            if(maxC < 11)
            {
                string Path = "D:\\films\\Films\\Films\\bin\\Debug\\foto\\";
                string imagePath = Path + namePic;
                pictureBox1.Image = Image.FromFile(imagePath);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
