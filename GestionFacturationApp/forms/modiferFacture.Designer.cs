namespace GestionFacturationApp.forms
{
    partial class modiferFacture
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
            txt_id = new TextBox();
            txt_montant = new TextBox();
            label5 = new Label();
            button1 = new Button();
            radio_traite = new RadioButton();
            radio_annuler = new RadioButton();
            radio_payée = new RadioButton();
            label7 = new Label();
            date_facture = new DateTimePicker();
            txt_numero = new TextBox();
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
            groupBox2.Controls.Add(txt_id);
            groupBox2.Controls.Add(txt_montant);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(radio_traite);
            groupBox2.Controls.Add(radio_annuler);
            groupBox2.Controls.Add(radio_payée);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(date_facture);
            groupBox2.Controls.Add(txt_numero);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(111, 28);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(439, 399);
            groupBox2.TabIndex = 29;
            groupBox2.TabStop = false;
            groupBox2.Text = "Modifer un facture :";
            // 
            // txt_id
            // 
            txt_id.Location = new Point(148, 46);
            txt_id.Name = "txt_id";
            txt_id.Size = new Size(162, 27);
            txt_id.TabIndex = 48;
            txt_id.TextChanged += txt_id_TextChanged;
            // 
            // txt_montant
            // 
            txt_montant.Location = new Point(148, 210);
            txt_montant.Name = "txt_montant";
            txt_montant.Size = new Size(162, 27);
            txt_montant.TabIndex = 47;
            txt_montant.TextChanged += txt_montant_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 213);
            label5.Name = "label5";
            label5.Size = new Size(91, 20);
            label5.TabIndex = 46;
            label5.Text = "MontantHT :";
            // 
            // button1
            // 
            button1.Location = new Point(248, 329);
            button1.Name = "button1";
            button1.Size = new Size(128, 44);
            button1.TabIndex = 44;
            button1.Text = "Annuler";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // radio_traite
            // 
            radio_traite.AutoSize = true;
            radio_traite.Location = new Point(170, 257);
            radio_traite.Name = "radio_traite";
            radio_traite.Size = new Size(67, 24);
            radio_traite.TabIndex = 43;
            radio_traite.TabStop = true;
            radio_traite.Text = "Traite";
            radio_traite.UseVisualStyleBackColor = true;
            // 
            // radio_annuler
            // 
            radio_annuler.AutoSize = true;
            radio_annuler.Location = new Point(259, 257);
            radio_annuler.Name = "radio_annuler";
            radio_annuler.Size = new Size(79, 24);
            radio_annuler.TabIndex = 42;
            radio_annuler.TabStop = true;
            radio_annuler.Text = "annuler";
            radio_annuler.UseVisualStyleBackColor = true;
            // 
            // radio_payée
            // 
            radio_payée.AutoSize = true;
            radio_payée.Location = new Point(73, 257);
            radio_payée.Name = "radio_payée";
            radio_payée.Size = new Size(70, 24);
            radio_payée.TabIndex = 41;
            radio_payée.TabStop = true;
            radio_payée.Text = "payée";
            radio_payée.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(11, 257);
            label7.Name = "label7";
            label7.Size = new Size(56, 20);
            label7.TabIndex = 40;
            label7.Text = "Status :";
            // 
            // date_facture
            // 
            date_facture.Location = new Point(126, 164);
            date_facture.Name = "date_facture";
            date_facture.Size = new Size(264, 27);
            date_facture.TabIndex = 37;
            // 
            // txt_numero
            // 
            txt_numero.Location = new Point(148, 99);
            txt_numero.Name = "txt_numero";
            txt_numero.Size = new Size(162, 27);
            txt_numero.TabIndex = 36;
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
            label10.Size = new Size(86, 20);
            label10.TabIndex = 35;
            label10.Text = " ID Facture :";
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
            button2.Location = new Point(54, 329);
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
            // modiferFacture
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(672, 450);
            Controls.Add(groupBox2);
            Name = "modiferFacture";
            Text = "modiferFacture";
            Load += modiferFacture_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private RadioButton radio_traite;
        private RadioButton radio_annuler;
        private RadioButton radio_payée;
        private Label label7;
        private DateTimePicker date_facture;
        private TextBox txt_numero;
        private Label label9;
        private Label label10;
        private Label label6;
        private Button button2;
        private Label label2;
        private Button button1;
        private TextBox txt_montant;
        private Label label5;
        private TextBox txt_id;
    }
}