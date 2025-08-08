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
    public partial class FilmAdd : Form
    {
        public static string conect = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\\films\\Films\\Films\\bin\\Debug\\films.mdb";
        private OleDbConnection myconect;
        public FilmAdd()
        {
            InitializeComponent();
            myconect = new OleDbConnection(conect);
            myconect.Open();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void FilmAdd_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "filmsDataSet.table". При необходимости она может быть перемещена или удалена.
            this.tableTableAdapter.Fill(this.filmsDataSet.table);

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
             string Aname = textBox1.Text;
             int Ayear = Convert.ToInt32(textBox2.Text);
             string Adirector = textBox3.Text;
             int Areiting = Convert.ToInt32(textBox4.Text);
             string Acategory = comboBox1.Text;
             string query = "INSERT INTO [table] (Назва, Категорія, Режисер, Рейтинг, Рік) VALUES('" + Aname + "','" + Acategory + "','" + Adirector + "',"+ Areiting + "," + Ayear + ")";
             OleDbCommand comnn = new OleDbCommand(query, myconect);
             comnn.ExecuteNonQuery();
             MessageBox.Show("Great");
        
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Открываем диалоговое окно выбора файла
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.bmp;*.jpg;*.jpeg,*.png)|*.BMP;*.JPG;*.JPEG;*.PNG";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Загружаем выбранную фотографию в PictureBox
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
