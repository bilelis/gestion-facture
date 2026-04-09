using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFacturationApp.forms
{
    public partial class Addfournisseur : Form
    {
        public Addfournisseur(string id, string nom, string adresse, string telephone, string email, string matricule) { InitializeComponent(); txt_id.Text = id; txt_nom.Text = nom; txt_adr.Text = adresse; txt_telephone.Text = telephone; txt_email.Text = email; txt_matricule.Text = matricule; }

        private void Addfournisseur_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Fournisseur SET Nom=@Nom, Adresse=@Adresse, Telephone=@Telephone, Email=@Email, MatriculeFiscal=@Matricule WHERE IdFournisseur=@Id",
                con);

            cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txt_id.Text));
            cmd.Parameters.AddWithValue("@Nom", txt_nom.Text);
            cmd.Parameters.AddWithValue("@Adresse", txt_adr.Text);
            cmd.Parameters.AddWithValue("@Telephone", txt_telephone.Text);
            cmd.Parameters.AddWithValue("@Email", txt_email.Text);
            cmd.Parameters.AddWithValue("@Matricule", txt_matricule.Text);

            con.Open();

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            if (rows > 0)
                MessageBox.Show("Modification réussie ✅");
            else
                MessageBox.Show("Aucune modification !");
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
