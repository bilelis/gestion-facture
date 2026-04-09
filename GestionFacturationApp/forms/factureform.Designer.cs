namespace GestionFacturationApp.forms
{
    partial class fournisseur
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
            groupBox2 = new GroupBox();
            txt_montant = new TextBox();
            label5 = new Label();
            radio_traite = new RadioButton();
            radio_annuler = new RadioButton();
            radio_payée = new RadioButton();
            label7 = new Label();
            date_facture = new DateTimePicker();
            txt_numero = new TextBox();
            cb = new ComboBox();
            dbConnectionBindingSource1 = new BindingSource(components);
            label9 = new Label();
            label10 = new Label();
            label6 = new Label();
            button2 = new Button();
            label2 = new Label();
            grp = new GroupBox();
            button3 = new Button();
            label3 = new Label();
            label4 = new Label();
            button4 = new Button();
            dataF = new DataGridView();
            button5 = new Button();
            groupBox3 = new GroupBox();
            button1 = new Button();
            label1 = new Label();
            dbConnectionBindingSource = new BindingSource(components);
            dbConnectionBindingSource2 = new BindingSource(components);
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource1).BeginInit();
            grp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataF).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource2).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_montant);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(radio_traite);
            groupBox2.Controls.Add(radio_annuler);
            groupBox2.Controls.Add(radio_payée);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(date_facture);
            groupBox2.Controls.Add(txt_numero);
            groupBox2.Controls.Add(cb);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(23, 229);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(439, 399);
            groupBox2.TabIndex = 28;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ajouter un facture :";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // txt_montant
            // 
            txt_montant.Location = new Point(143, 213);
            txt_montant.Name = "txt_montant";
            txt_montant.Size = new Size(162, 27);
            txt_montant.TabIndex = 45;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 216);
            label5.Name = "label5";
            label5.Size = new Size(91, 20);
            label5.TabIndex = 44;
            label5.Text = "MontantHT :";
            // 
            // radio_traite
            // 
            radio_traite.AutoSize = true;
            radio_traite.Location = new Point(170, 262);
            radio_traite.Name = "radio_traite";
            radio_traite.Size = new Size(67, 24);
            radio_traite.TabIndex = 43;
            radio_traite.TabStop = true;
            radio_traite.Text = "Traite";
            radio_traite.UseVisualStyleBackColor = true;
            radio_traite.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radio_annuler
            // 
            radio_annuler.AutoSize = true;
            radio_annuler.Location = new Point(259, 262);
            radio_annuler.Name = "radio_annuler";
            radio_annuler.Size = new Size(79, 24);
            radio_annuler.TabIndex = 42;
            radio_annuler.TabStop = true;
            radio_annuler.Text = "annuler";
            radio_annuler.UseVisualStyleBackColor = true;
            radio_annuler.CheckedChanged += radio_annuler_CheckedChanged;
            // 
            // radio_payée
            // 
            radio_payée.AutoSize = true;
            radio_payée.Location = new Point(73, 262);
            radio_payée.Name = "radio_payée";
            radio_payée.Size = new Size(70, 24);
            radio_payée.TabIndex = 41;
            radio_payée.TabStop = true;
            radio_payée.Text = "payée";
            radio_payée.UseVisualStyleBackColor = true;
            radio_payée.CheckedChanged += radio_payée_CheckedChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(11, 262);
            label7.Name = "label7";
            label7.Size = new Size(56, 20);
            label7.TabIndex = 40;
            label7.Text = "Status :";
            // 
            // date_facture
            // 
            date_facture.Location = new Point(126, 164);
            date_facture.Name = "date_facture";
            date_facture.Size = new Size(250, 27);
            date_facture.TabIndex = 37;
            date_facture.ValueChanged += date_ValueChanged;
            // 
            // txt_numero
            // 
            txt_numero.Location = new Point(148, 99);
            txt_numero.Name = "txt_numero";
            txt_numero.Size = new Size(162, 27);
            txt_numero.TabIndex = 36;
            // 
            // cb
            // 
            cb.DataSource = dbConnectionBindingSource1;
            cb.FormattingEnabled = true;
            cb.Location = new Point(207, 43);
            cb.Name = "cb";
            cb.Size = new Size(199, 28);
            cb.TabIndex = 9;
            cb.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // dbConnectionBindingSource1
            // 
            dbConnectionBindingSource1.DataSource = typeof(DbConnection);
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(11, 102);
            label9.Name = "label9";
            label9.Size = new Size(121, 20);
            label9.TabIndex = 34;
            label9.Text = "Numero Facture :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(11, 46);
            label10.Name = "label10";
            label10.Size = new Size(190, 20);
            label10.TabIndex = 35;
            label10.Text = "Selectionner unfournisseur :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(11, 171);
            label6.Name = "label6";
            label6.Size = new Size(99, 20);
            label6.TabIndex = 31;
            label6.Text = "Date Facture :";
            // 
            // button2
            // 
            button2.Location = new Point(106, 338);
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
            // grp
            // 
            grp.Controls.Add(button3);
            grp.Controls.Add(label3);
            grp.Controls.Add(label4);
            grp.Controls.Add(button4);
            grp.Location = new Point(481, 42);
            grp.Name = "grp";
            grp.Size = new Size(623, 125);
            grp.TabIndex = 27;
            grp.TabStop = false;
            grp.Text = "outils CRUD :";
            // 
            // button3
            // 
            button3.Location = new Point(81, 70);
            button3.Name = "button3";
            button3.Size = new Size(94, 38);
            button3.TabIndex = 8;
            button3.Text = "Modifer";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(49, 40);
            label3.Name = "label3";
            label3.Size = new Size(143, 20);
            label3.TabIndex = 4;
            label3.Text = "Modifier un facture :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(260, 40);
            label4.Name = "label4";
            label4.Size = new Size(130, 20);
            label4.TabIndex = 6;
            label4.Text = "Delete un facture ;";
            // 
            // button4
            // 
            button4.Location = new Point(288, 70);
            button4.Name = "button4";
            button4.Size = new Size(94, 38);
            button4.TabIndex = 7;
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // dataF
            // 
            dataF.AutoGenerateColumns = false;
            dataF.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataF.DataSource = dbConnectionBindingSource1;
            dataF.Location = new Point(481, 254);
            dataF.Name = "dataF";
            dataF.RowHeadersWidth = 51;
            dataF.Size = new Size(663, 374);
            dataF.TabIndex = 26;
            dataF.CellContentClick += dataF_CellContentClick;
            // 
            // button5
            // 
            button5.Location = new Point(481, 202);
            button5.Name = "button5";
            button5.Size = new Size(232, 30);
            button5.TabIndex = 25;
            button5.Text = "Afficher tous les factures :";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button1);
            groupBox3.Controls.Add(label1);
            groupBox3.Location = new Point(112, 42);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(237, 125);
            groupBox3.TabIndex = 29;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ligne Facture :";
            // 
            // button1
            // 
            button1.Location = new Point(81, 70);
            button1.Name = "button1";
            button1.Size = new Size(94, 38);
            button1.TabIndex = 8;
            button1.Text = "vooir plus";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 40);
            label1.Name = "label1";
            label1.Size = new Size(152, 20);
            label1.TabIndex = 4;
            label1.Text = "Ajouter ligne facture :";
            // 
            // dbConnectionBindingSource
            // 
            dbConnectionBindingSource.DataSource = typeof(DbConnection);
            // 
            // dbConnectionBindingSource2
            // 
            dbConnectionBindingSource2.DataSource = typeof(DbConnection);
            // 
            // factureform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1167, 670);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(grp);
            Controls.Add(dataF);
            Controls.Add(button5);
            Name = "factureform";
            Text = "factureform";
            Load += factureform_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource1).EndInit();
            grp.ResumeLayout(false);
            grp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataF).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dbConnectionBindingSource2).EndInit();
            ResumeLayout(false);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           

        }

        #endregion

        private GroupBox groupBox2;
        private Label label10;
        private Label label9;
        private Label label6;
        private Button button2;
        private Label label2;
        private GroupBox grp;
        private Button button3;
        private Label label3;
        private Label label4;
        private Button button4;
        private DataGridView dataF;
        private Button button5;
        private ComboBox cb;
        private DateTimePicker date_facture;
        private TextBox txt_numero;
        private GroupBox groupBox3;
        private Button button1;
        private Label label1;
        private BindingSource dbConnectionBindingSource1;
        private BindingSource dbConnectionBindingSource;
        private BindingSource dbConnectionBindingSource2;
        private RadioButton radio_traite;
        private RadioButton radio_annuler;
        private RadioButton radio_payée;
        private Label label7;
        private TextBox txt_montant;
        private Label label5;
    }
}