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
    public partial class All : Form
    {
        public static string conect = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\\films\\Films\\Films\\bin\\Debug\\films.mdb";
        private OleDbConnection myconect;
        public All()
        {
            InitializeComponent();
            myconect = new OleDbConnection(conect);
            myconect.Open();
        }

        private void All_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "filmsDataSet3.table". При необходимости она может быть перемещена или удалена.
            this.tableTableAdapter4.Fill(this.filmsDataSet3.table);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tableBindingSource4_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}
