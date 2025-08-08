
namespace Films
{
    partial class All
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.кодDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.назваDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.категоріяDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.режисерDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.рікDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.рейтингDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableBindingSource5 = new System.Windows.Forms.BindingSource(this.components);
            this.filmsDataSet3 = new Films.filmsDataSet3();
            this.tableBindingSource4 = new System.Windows.Forms.BindingSource(this.components);
            this.filmsDataSet2 = new Films.filmsDataSet2();
            this.tableBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.filmsDataSet1 = new Films.filmsDataSet();
            this.tableTableAdapter1 = new Films.filmsDataSetTableAdapters.tableTableAdapter();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.filmsDataSet1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tableBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.filmsDataSet11 = new Films.filmsDataSet1();
            this.tableBindingSource3 = new System.Windows.Forms.BindingSource(this.components);
            this.tableTableAdapter2 = new Films.filmsDataSet1TableAdapters.tableTableAdapter();
            this.tableTableAdapter3 = new Films.filmsDataSet2TableAdapters.tableTableAdapter();
            this.tableTableAdapter4 = new Films.filmsDataSet3TableAdapters.tableTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource3)).BeginInit();
            this.SuspendLayout();
            // 
            // tableBindingSource
            // 
            this.tableBindingSource.DataMember = "table";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.кодDataGridViewTextBoxColumn,
            this.назваDataGridViewTextBoxColumn,
            this.категоріяDataGridViewTextBoxColumn,
            this.режисерDataGridViewTextBoxColumn,
            this.рікDataGridViewTextBoxColumn,
            this.рейтингDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tableBindingSource5;
            this.dataGridView1.Location = new System.Drawing.Point(26, 154);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(803, 407);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // кодDataGridViewTextBoxColumn
            // 
            this.кодDataGridViewTextBoxColumn.DataPropertyName = "Код";
            this.кодDataGridViewTextBoxColumn.HeaderText = "Код";
            this.кодDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.кодDataGridViewTextBoxColumn.Name = "кодDataGridViewTextBoxColumn";
            this.кодDataGridViewTextBoxColumn.ReadOnly = true;
            this.кодDataGridViewTextBoxColumn.Width = 125;
            // 
            // назваDataGridViewTextBoxColumn
            // 
            this.назваDataGridViewTextBoxColumn.DataPropertyName = "Назва";
            this.назваDataGridViewTextBoxColumn.HeaderText = "Назва";
            this.назваDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.назваDataGridViewTextBoxColumn.Name = "назваDataGridViewTextBoxColumn";
            this.назваDataGridViewTextBoxColumn.ReadOnly = true;
            this.назваDataGridViewTextBoxColumn.Width = 125;
            // 
            // категоріяDataGridViewTextBoxColumn
            // 
            this.категоріяDataGridViewTextBoxColumn.DataPropertyName = "Категорія";
            this.категоріяDataGridViewTextBoxColumn.HeaderText = "Категорія";
            this.категоріяDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.категоріяDataGridViewTextBoxColumn.Name = "категоріяDataGridViewTextBoxColumn";
            this.категоріяDataGridViewTextBoxColumn.ReadOnly = true;
            this.категоріяDataGridViewTextBoxColumn.Width = 125;
            // 
            // режисерDataGridViewTextBoxColumn
            // 
            this.режисерDataGridViewTextBoxColumn.DataPropertyName = "Режисер";
            this.режисерDataGridViewTextBoxColumn.HeaderText = "Режисер";
            this.режисерDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.режисерDataGridViewTextBoxColumn.Name = "режисерDataGridViewTextBoxColumn";
            this.режисерDataGridViewTextBoxColumn.ReadOnly = true;
            this.режисерDataGridViewTextBoxColumn.Width = 125;
            // 
            // рікDataGridViewTextBoxColumn
            // 
            this.рікDataGridViewTextBoxColumn.DataPropertyName = "Рік";
            this.рікDataGridViewTextBoxColumn.HeaderText = "Рік";
            this.рікDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.рікDataGridViewTextBoxColumn.Name = "рікDataGridViewTextBoxColumn";
            this.рікDataGridViewTextBoxColumn.ReadOnly = true;
            this.рікDataGridViewTextBoxColumn.Width = 125;
            // 
            // рейтингDataGridViewTextBoxColumn
            // 
            this.рейтингDataGridViewTextBoxColumn.DataPropertyName = "Рейтинг";
            this.рейтингDataGridViewTextBoxColumn.HeaderText = "Рейтинг";
            this.рейтингDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.рейтингDataGridViewTextBoxColumn.Name = "рейтингDataGridViewTextBoxColumn";
            this.рейтингDataGridViewTextBoxColumn.ReadOnly = true;
            this.рейтингDataGridViewTextBoxColumn.Width = 125;
            // 
            // tableBindingSource5
            // 
            this.tableBindingSource5.DataMember = "table";
            this.tableBindingSource5.DataSource = this.filmsDataSet3;
            // 
            // filmsDataSet3
            // 
            this.filmsDataSet3.DataSetName = "filmsDataSet3";
            this.filmsDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tableBindingSource4
            // 
            this.tableBindingSource4.DataMember = "table";
            this.tableBindingSource4.DataSource = this.filmsDataSet2;
            this.tableBindingSource4.CurrentChanged += new System.EventHandler(this.tableBindingSource4_CurrentChanged);
            // 
            // filmsDataSet2
            // 
            this.filmsDataSet2.DataSetName = "filmsDataSet2";
            this.filmsDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tableBindingSource1
            // 
            this.tableBindingSource1.DataMember = "table";
            this.tableBindingSource1.DataSource = this.filmsDataSet1;
            // 
            // filmsDataSet1
            // 
            this.filmsDataSet1.DataSetName = "filmsDataSet";
            this.filmsDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tableTableAdapter1
            // 
            this.tableTableAdapter1.ClearBeforeFill = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(883, 114);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(217, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(337, 47);
            this.label1.TabIndex = 0;
            this.label1.Text = "Список фільмів";
            // 
            // filmsDataSet1BindingSource
            // 
            this.filmsDataSet1BindingSource.DataSource = this.filmsDataSet1;
            this.filmsDataSet1BindingSource.Position = 0;
            // 
            // tableBindingSource2
            // 
            this.tableBindingSource2.DataMember = "table";
            this.tableBindingSource2.DataSource = this.filmsDataSet1;
            // 
            // filmsDataSet11
            // 
            this.filmsDataSet11.DataSetName = "filmsDataSet1";
            this.filmsDataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tableBindingSource3
            // 
            this.tableBindingSource3.DataMember = "table";
            this.tableBindingSource3.DataSource = this.filmsDataSet11;
            // 
            // tableTableAdapter2
            // 
            this.tableTableAdapter2.ClearBeforeFill = true;
            // 
            // tableTableAdapter3
            // 
            this.tableTableAdapter3.ClearBeforeFill = true;
            // 
            // tableTableAdapter4
            // 
            this.tableTableAdapter4.ClearBeforeFill = true;
            // 
            // All
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(886, 757);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "All";
            this.Text = "All";
            this.Load += new System.EventHandler(this.All_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.filmsDataSet11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableBindingSource3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private filmsDataSet filmsDataSet;
        private System.Windows.Forms.BindingSource tableBindingSource;
        private filmsDataSetTableAdapters.tableTableAdapter tableTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private filmsDataSet filmsDataSet1;
        private System.Windows.Forms.BindingSource tableBindingSource1;
        private filmsDataSetTableAdapters.tableTableAdapter tableTableAdapter1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.BindingSource filmsDataSet1BindingSource;
        private System.Windows.Forms.BindingSource tableBindingSource2;
        private filmsDataSet1 filmsDataSet11;
        private System.Windows.Forms.BindingSource tableBindingSource3;
        private filmsDataSet1TableAdapters.tableTableAdapter tableTableAdapter2;
        private filmsDataSet2 filmsDataSet2;
        private System.Windows.Forms.BindingSource tableBindingSource4;
        private filmsDataSet2TableAdapters.tableTableAdapter tableTableAdapter3;
        private System.Windows.Forms.DataGridViewTextBoxColumn кодDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn назваDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn категоріяDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn режисерDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn рікDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn рейтингDataGridViewTextBoxColumn;
        private filmsDataSet3 filmsDataSet3;
        private System.Windows.Forms.BindingSource tableBindingSource5;
        private filmsDataSet3TableAdapters.tableTableAdapter tableTableAdapter4;
    }
}