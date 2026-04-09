using Microsoft.Data.SqlClient;

namespace GestionFacturationApp.forms
{
    partial class factureligne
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
            groupBox2 = new GroupBox();
            text_quantites = new TextBox();
            label1 = new Label();
            txt_prix = new TextBox();
            label5 = new Label();
            txt_desgnation = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label6 = new Label();
            ajouter = new Button();
            label2 = new Label();
            grp = new GroupBox();
            modifier = new Button();
            label3 = new Label();
            label4 = new Label();
            delete = new Button();
            dataV = new DataGridView();
            afficher = new Button();
            groupBox1 = new GroupBox();
            txt_TTC = new Label();
            txt_TVA = new Label();
            label12 = new Label();
            label11 = new Label();
            label8 = new Label();
            txt_HT = new Label();
            txt_total = new Label();
            button1 = new Button();
            groupBox2.SuspendLayout();
            grp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataV).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(text_quantites);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txt_prix);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(txt_desgnation);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(ajouter);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(559, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(552, 217);
            groupBox2.TabIndex = 33;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ajouter un ligne :";
            // 
            // text_quantites
            // 
            text_quantites.Location = new Point(99, 92);
            text_quantites.Name = "text_quantites";
            text_quantites.Size = new Size(162, 27);
            text_quantites.TabIndex = 47;
            text_quantites.TextChanged += text_quantites_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(126, 46);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 46;
            label1.Text = "\"         \"";
            label1.Click += label1_Click;
            // 
            // txt_prix
            // 
            txt_prix.Location = new Point(355, 89);
            txt_prix.Name = "txt_prix";
            txt_prix.Size = new Size(162, 27);
            txt_prix.TabIndex = 45;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(315, 92);
            label5.Name = "label5";
            label5.Size = new Size(40, 20);
            label5.TabIndex = 44;
            label5.Text = "Prix :";
            // 
            // txt_desgnation
            // 
            txt_desgnation.Location = new Point(315, 46);
            txt_desgnation.Name = "txt_desgnation";
            txt_desgnation.Size = new Size(162, 27);
            txt_desgnation.TabIndex = 36;
            txt_desgnation.TextChanged += txt_desgnation_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(209, 49);
            label9.Name = "label9";
            label9.Size = new Size(96, 20);
            label9.TabIndex = 34;
            label9.Text = "Designation :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(11, 46);
            label10.Name = "label10";
            label10.Size = new Size(82, 20);
            label10.TabIndex = 35;
            label10.Text = "Facture ID ;";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 95);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 31;
            label6.Text = "Quantité :";
            // 
            // ajouter
            // 
            ajouter.Location = new Point(209, 151);
            ajouter.Name = "ajouter";
            ajouter.Size = new Size(158, 44);
            ajouter.TabIndex = 23;
            ajouter.Text = "Ajouter ->DB";
            ajouter.UseVisualStyleBackColor = true;
            ajouter.Click += button2_Click;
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
            grp.Controls.Add(modifier);
            grp.Controls.Add(label3);
            grp.Controls.Add(label4);
            grp.Controls.Add(delete);
            grp.Location = new Point(60, 35);
            grp.Name = "grp";
            grp.Size = new Size(405, 125);
            grp.TabIndex = 32;
            grp.TabStop = false;
            grp.Text = "outils CRUD :";
            // 
            // modifier
            // 
            modifier.Location = new Point(81, 70);
            modifier.Name = "modifier";
            modifier.Size = new Size(94, 38);
            modifier.TabIndex = 8;
            modifier.Text = "Modifer";
            modifier.UseVisualStyleBackColor = true;
            modifier.Click += modifier_Click;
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
            // delete
            // 
            delete.Location = new Point(288, 70);
            delete.Name = "delete";
            delete.Size = new Size(94, 38);
            delete.TabIndex = 7;
            delete.Text = "Delete";
            delete.UseVisualStyleBackColor = true;
            delete.Click += button4_Click;
            // 
            // dataV
            // 
            dataV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataV.Location = new Point(548, 271);
            dataV.Name = "dataV";
            dataV.RowHeadersWidth = 51;
            dataV.Size = new Size(626, 374);
            dataV.TabIndex = 31;
            dataV.CellContentClick += dataF_CellContentClick;
            // 
            // afficher
            // 
            afficher.Location = new Point(368, 299);
            afficher.Name = "afficher";
            afficher.Size = new Size(150, 61);
            afficher.TabIndex = 30;
            afficher.Text = "Afficher tous les ligne de facture :";
            afficher.UseVisualStyleBackColor = true;
            afficher.Click += afficher_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txt_TTC);
            groupBox1.Controls.Add(txt_TVA);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txt_HT);
            groupBox1.Location = new Point(64, 437);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(378, 125);
            groupBox1.TabIndex = 34;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txt_TTC
            // 
            txt_TTC.AutoSize = true;
            txt_TTC.Location = new Point(275, 94);
            txt_TTC.Name = "txt_TTC";
            txt_TTC.Size = new Size(57, 20);
            txt_TTC.TabIndex = 57;
            txt_TTC.Text = "\"         \"";
            txt_TTC.Click += txt_TTC_Click;
            // 
            // txt_TVA
            // 
            txt_TVA.AutoSize = true;
            txt_TVA.Location = new Point(174, 94);
            txt_TVA.Name = "txt_TVA";
            txt_TVA.Size = new Size(57, 20);
            txt_TVA.TabIndex = 56;
            txt_TVA.Text = "\"         \"";
            txt_TVA.Click += txt_TVA_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(52, 44);
            label12.Name = "label12";
            label12.Size = new Size(76, 20);
            label12.TabIndex = 55;
            label12.Text = "ToatalHT :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(163, 44);
            label11.Name = "label11";
            label11.Size = new Size(68, 20);
            label11.TabIndex = 54;
            label11.Text = "TotalTVA";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(266, 44);
            label8.Name = "label8";
            label8.Size = new Size(66, 20);
            label8.TabIndex = 53;
            label8.Text = "TotalTTC";
            // 
            // txt_HT
            // 
            txt_HT.AutoSize = true;
            txt_HT.Location = new Point(69, 94);
            txt_HT.Name = "txt_HT";
            txt_HT.Size = new Size(57, 20);
            txt_HT.TabIndex = 52;
            txt_HT.Text = "\"         \"";
            txt_HT.Click += txt_HT_Click;
            // 
            // txt_total
            // 
            txt_total.AutoSize = true;
            txt_total.Location = new Point(339, 611);
            txt_total.Name = "txt_total";
            txt_total.Size = new Size(57, 20);
            txt_total.TabIndex = 53;
            txt_total.Text = "\"         \"";
            // 
            // button1
            // 
            button1.Location = new Point(156, 217);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 54;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // factureligne
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1252, 675);
            Controls.Add(button1);
            Controls.Add(txt_total);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(grp);
            Controls.Add(dataV);
            Controls.Add(afficher);
            Name = "factureligne";
            Text = "factureligne";
            Load += factureligne_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            grp.ResumeLayout(false);
            grp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataV).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void afficher_Click(object sender, EventArgs e)
        {
            LoadLignes();
        }

        private void dataF_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
       
            if (e.RowIndex >= 0)
            {
                label1.Text = dataV.Rows[e.RowIndex].Cells[0].Value.ToString();
                txt_desgnation.Text = dataV.Rows[e.RowIndex].Cells[1].Value.ToString();
                text_quantites.Text = dataV.Rows[e.RowIndex].Cells[2].Value.ToString();
                txt_prix.Text = dataV.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }
        

  

      
     

        #endregion

        private GroupBox groupBox2;
        private TextBox txt_prix;
        private Label label5;
        private TextBox txt_desgnation;
        private Label label9;
        private Label label10;
        private Label label6;
        private Button ajouter;
        private Label label2;
        private GroupBox grp;
        private Button modifier;
        private Label label3;
        private Label label4;
        private Button delete;
        private DataGridView dataV;
        private Button afficher;
        private TextBox text_quantites;
        private GroupBox groupBox1;
        private Label txt_TTC;
        private Label txt_TVA;
        private Label label12;
        private Label label11;
        private Label label8;
        private Label txt_HT;
        private Label label1;
        private Label txt_total;
        private Button button1;
    }
}