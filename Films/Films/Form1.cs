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
    public partial class Form1 : Form
    {
        public static string conect = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\\films\\Films\\Films\\bin\\Debug\\films.mdb";
        private OleDbConnection myconect;
        public Form1()
        {
            InitializeComponent();

        }

        private void addNew_Click(object sender, EventArgs e)
        {
            FilmAdd f = new FilmAdd();
            f.TopLevel = false;
            panelContent.Controls.Add(f);
            f.BringToFront();
            f.Show();
        }

        private void allFilms_Click(object sender, EventArgs e)
        {
            All a = new All();
            a.TopLevel = false;
            panelContent.Controls.Add(a);
            a.BringToFront();
            a.Show();
        }

        private void planFilm_Click(object sender, EventArgs e)
        {
            Diag d = new Diag();
            d.TopLevel = false;
            panelContent.Controls.Add(d);
            d.BringToFront();
            d.Show();
        }

        private void collect_Click(object sender, EventArgs e)
        {
            collect c = new collect();
            c.TopLevel = false;
            panelContent.Controls.Add(c);
            c.BringToFront();
            c.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            video v = new video();
            v.TopLevel = false;
            panelContent.Controls.Add(v);
            v.BringToFront();
            v.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
