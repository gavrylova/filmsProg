using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Films
{
    public partial class Diag : Form
    {
        public Diag()
        {
            InitializeComponent();
        }

        private void chart1_Click(object sender, EventArgs e)
        {
            
        }

        private void Diag_Load(object sender, EventArgs e)
        {
           
        }

        private void ganre_Click(object sender, EventArgs e)
        {
            string[] filmD = { "Мультфільм", "Комедія", "Спорт", "Історичний", "Фентезі", "Документальний", "Анитиутопія", "Біографія", "Мюзикл" };
            short[] arD = { 2, 1, 1, 1, 1, 1, 1, 1, 1 };
            for(int i = 0; i < 9; i++)
            {
                this.chart1.Series["Ganre"].Points.AddXY(filmD[i], arD[i]);
            }
            this.chart1.Series["year"].Points.Clear();
            this.chart1.Series["reit"].Points.Clear();
        }

        private void reit_Click(object sender, EventArgs e)
        {
            string[] nameD = { "Мавка", "Кіт у чоботях", "Захар Беркут", "Тільки Диво", "Маріуполь", "Брама", "Пульс", "Гуцулка Ксеня", "Заборонений", "Номери" };
            short[] arDr = { 8, 7, 4, 5, 9, 2, 3, 3, 4, 6 };
            for(int i = 0; i < 9; i++)
            {
                this.chart1.Series["reit"].Points.AddXY(nameD[i], arDr[i]);
            }
            this.chart1.Series["Ganre"].Points.Clear();
            this.chart1.Series["year"].Points.Clear();
        }

        private void year_Click(object sender, EventArgs e)
        {
            string[] yearD = { "2022", "2021", "2019", "2017", "2012"};
            short[] arDy = { 3, 1, 4, 1, 1 };
            for(int i = 0; i < 5; i++)
            {
                this.chart1.Series["year"].Points.AddXY(yearD[i], arDy[i]);
            }
            this.chart1.Series["Ganre"].Points.Clear();
            this.chart1.Series["reit"].Points.Clear();
        }
    }
}
