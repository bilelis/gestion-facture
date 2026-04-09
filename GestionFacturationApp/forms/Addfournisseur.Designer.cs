namespace GestionFacturationApp.forms
{
    partial class Addfournisseur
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
            button1 = new Button();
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
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button1);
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
            groupBox2.Location = new Point(50, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(369, 495);
            groupBox2.TabIndex = 25;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ajouter un fournisseur :";
            // 
            // button1
            // 
            button1.Location = new Point(228, 441);
            button1.Name = "button1";
            button1.Size = new Size(104, 44);
            button1.TabIndex = 36;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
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
            // Addfournisseur
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 547);
            Controls.Add(groupBox2);
            Name = "Addfournisseur";
            Text = "Addfournisseur";
            Load += Addfournisseur_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private Button button1;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txt_email;
        private TextBox txt_nom;
        private TextBox txt_id;
        private TextBox txt_adr;
        private TextBox txt_telephone;
        private TextBox txt_matricule;
        private Button button2;
        private Label label2;
    }
}