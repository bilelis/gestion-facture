namespace GestionFacturationApp.forms
{
    partial class Modifierligne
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
            txt_tva = new TextBox();
            label3 = new Label();
            label1 = new Label();
            txt_prix = new TextBox();
            txt_quantites = new TextBox();
            ccc = new Label();
            button1 = new Button();
            txt_designation = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label6 = new Label();
            button2 = new Button();
            label2 = new Label();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_tva);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txt_prix);
            groupBox2.Controls.Add(txt_quantites);
            groupBox2.Controls.Add(ccc);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(txt_designation);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(181, 26);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(439, 362);
            groupBox2.TabIndex = 30;
            groupBox2.TabStop = false;
            groupBox2.Text = "Modifer un facture :";
            // 
            // txt_tva
            // 
            txt_tva.Location = new Point(148, 238);
            txt_tva.Name = "txt_tva";
            txt_tva.Size = new Size(162, 27);
            txt_tva.TabIndex = 52;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 238);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 51;
            label3.Text = "TVA :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(148, 46);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 50;
            label1.Text = "\"       \"";
            // 
            // txt_prix
            // 
            txt_prix.Location = new Point(148, 190);
            txt_prix.Name = "txt_prix";
            txt_prix.Size = new Size(162, 27);
            txt_prix.TabIndex = 49;
            // 
            // txt_quantites
            // 
            txt_quantites.Location = new Point(148, 147);
            txt_quantites.Name = "txt_quantites";
            txt_quantites.Size = new Size(162, 27);
            txt_quantites.TabIndex = 47;
            // 
            // ccc
            // 
            ccc.AutoSize = true;
            ccc.Location = new Point(11, 190);
            ccc.Name = "ccc";
            ccc.Size = new Size(40, 20);
            ccc.TabIndex = 46;
            ccc.Text = "Prix :";
            // 
            // button1
            // 
            button1.Location = new Point(233, 290);
            button1.Name = "button1";
            button1.Size = new Size(128, 44);
            button1.TabIndex = 44;
            button1.Text = "Annuler";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txt_designation
            // 
            txt_designation.Location = new Point(148, 99);
            txt_designation.Name = "txt_designation";
            txt_designation.Size = new Size(162, 27);
            txt_designation.TabIndex = 36;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(11, 102);
            label9.Name = "label9";
            label9.Size = new Size(89, 20);
            label9.TabIndex = 34;
            label9.Text = "Designation";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(11, 46);
            label10.Name = "label10";
            label10.Size = new Size(86, 20);
            label10.TabIndex = 35;
            label10.Text = " ID Facture :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(11, 147);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 31;
            label6.Text = "Quantites :";
            // 
            // button2
            // 
            button2.Location = new Point(39, 290);
            button2.Name = "button2";
            button2.Size = new Size(158, 44);
            button2.TabIndex = 23;
            button2.Text = "Enregistrer ->DB";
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
            // Modifierligne
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(728, 406);
            Controls.Add(groupBox2);
            Name = "Modifierligne";
            Text = "Modifierligne";
            Load += Modifierligne_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private Label label1;
        private TextBox txt_prix;
        private TextBox txt_quantites;
        private Label ccc;
        private Button button1;
        private TextBox txt_designation;
        private Label label9;
        private Label label10;
        private Label label6;
        private Button button2;
        private Label label2;
        private TextBox txt_tva;
        private Label label3;
    }
}