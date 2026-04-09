namespace GestionFacturationApp
{
    partial class Fournisseur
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            button1 = new Button();
            label3 = new Label();
            button4 = new Button();
            label4 = new Label();
            button5 = new Button();
            data = new DataGridView();
            dbConnectionBindingSource2 = new BindingSource(components);
            dbConnectionBindingSource1 = new BindingSource(components);
            dbConnectionBindingSource = new BindingSource(components);
            contextMenuStrip1 = new ContextMenuStrip(components);
            groupBox1 = new GroupBox();
            button3 = new Button();
            groupBox2 = new GroupBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txt_email = new TextBox();
            txt_nom = new TextBox();
            txt_id = new TextBox();
            txt_adr = new TextBox();
            txt_telephone = new TextBox();
            txt_matricule = new TextBox();
            button2 = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)data).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 9);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 0;
            label1.Text = "Test DB";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(12, 41);
            button1.Name = "button1";
            button1.Size = new Size(75, 35);
            button1.TabIndex = 1;
            button1.Text = "TEST";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(56, 36);
            label3.Name = "label3";
            label3.Size = new Size(169, 20);
            label3.TabIndex = 4;
            label3.Text = "Modifier un fournisseur :";
            label3.Click += label3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(307, 66);
            button4.Name = "button4";
            button4.Size = new Size(94, 38);
            button4.TabIndex = 7;
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(279, 36);
            label4.Name = "label4";
            label4.Size = new Size(156, 20);
            label4.TabIndex = 6;
            label4.Text = "Delete un fournisseur ;";
            // 
            // button5
            // 
            button5.Location = new Point(323, 188);
            button5.Name = "button5";
            button5.Size = new Size(232, 30);
            button5.TabIndex = 8;
            button5.Text = "Afficher tous les fournisseurs :";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // data
            // 
            data.AutoGenerateColumns = false;
            data.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            data.DataSource = dbConnectionBindingSource2;
            data.Location = new Point(323, 224);
            data.Name = "data";
            data.RowHeadersWidth = 51;
            data.Size = new Size(816, 374);
            data.TabIndex = 9;
            data.CellClick += data_CellContentClick;
            data.CellContentClick += data_CellContentClick;
            // 
            // dbConnectionBindingSource2
            // 
            dbConnectionBindingSource2.DataSource = typeof(DbConnection);
            // 
            // dbConnectionBindingSource1
            // 
            dbConnectionBindingSource1.DataSource = typeof(DbConnection);
            // 
            // dbConnectionBindingSource
            // 
            dbConnectionBindingSource.DataSource = typeof(DbConnection);
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(button4);
            groupBox1.Location = new Point(434, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(536, 125);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            groupBox1.Text = "outils CRUD :";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button3
            // 
            button3.Location = new Point(87, 66);
            button3.Name = "button3";
            button3.Size = new Size(94, 38);
            button3.TabIndex = 8;
            button3.Text = "Modifer";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click_1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(txt_email);
            groupBox2.Controls.Add(txt_nom);
            groupBox2.Controls.Add(txt_id);
            groupBox2.Controls.Add(txt_adr);
            groupBox2.Controls.Add(txt_telephone);
            groupBox2.Controls.Add(txt_matricule);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(18, 103);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(299, 495);
            groupBox2.TabIndex = 24;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ajouter un fournisseur :";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(10, 71);
            label10.Name = "label10";
            label10.Size = new Size(100, 20);
            label10.TabIndex = 35;
            label10.Text = "Id_fournisseur";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(27, 134);
            label9.Name = "label9";
            label9.Size = new Size(42, 20);
            label9.TabIndex = 34;
            label9.Text = "Nom";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 206);
            label8.Name = "label8";
            label8.Size = new Size(61, 20);
            label8.TabIndex = 33;
            label8.Text = "Adresse";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(10, 266);
            label7.Name = "label7";
            label7.Size = new Size(87, 20);
            label7.TabIndex = 32;
            label7.Text = "Telepohone";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 336);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 31;
            label6.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 388);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 30;
            label5.Text = "Matricul";
            // 
            // txt_email
            // 
            txt_email.Location = new Point(100, 329);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(156, 27);
            txt_email.TabIndex = 29;
            txt_email.TextChanged += txt_email_TextChanged;
            // 
            // txt_nom
            // 
            txt_nom.Location = new Point(100, 127);
            txt_nom.Name = "txt_nom";
            txt_nom.Size = new Size(162, 27);
            txt_nom.TabIndex = 26;
            // 
            // txt_id
            // 
            txt_id.Location = new Point(137, 68);
            txt_id.Name = "txt_id";
            txt_id.Size = new Size(125, 27);
            txt_id.TabIndex = 25;
            txt_id.TextChanged += txt_mareicule_TextChanged;
            // 
            // txt_adr
            // 
            txt_adr.Location = new Point(117, 199);
            txt_adr.Name = "txt_adr";
            txt_adr.Size = new Size(145, 27);
            txt_adr.TabIndex = 27;
            // 
            // txt_telephone
            // 
            txt_telephone.Location = new Point(131, 266);
            txt_telephone.Name = "txt_telephone";
            txt_telephone.Size = new Size(125, 27);
            txt_telephone.TabIndex = 28;
            // 
            // txt_matricule
            // 
            txt_matricule.Location = new Point(100, 388);
            txt_matricule.Name = "txt_matricule";
            txt_matricule.Size = new Size(156, 27);
            txt_matricule.TabIndex = 24;
            // 
            // button2
            // 
            button2.Location = new Point(46, 441);
            button2.Name = "button2";
            button2.Size = new Size(158, 44);
            button2.TabIndex = 23;
            button2.Text = "Ajouter ->DB";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 10);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 22;
            // 
            // Fournisseur
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1229, 626);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(data);
            Controls.Add(button5);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Fournisseur";
            Text = "Fournisseur";
            ((System.ComponentModel.ISupportInitialize)data).EndInit();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Label label3;
        private Button button4;
        private Label label4;
        private Button button5;
        private DataGridView data;
        private BindingSource dbConnectionBindingSource1;
        private BindingSource dbConnectionBindingSource;
        private BindingSource dbConnectionBindingSource2;
        private ContextMenuStrip contextMenuStrip1;
        private GroupBox groupBox1;
        private Button button3;
        private GroupBox groupBox2;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txt_email;
        private TextBox txt_telephone;
        private TextBox txt_adr;
        private TextBox txt_nom;
        private TextBox txt_id;
        private TextBox txt_matricule;
        private Button button2;
        private Label label2;
    }
}