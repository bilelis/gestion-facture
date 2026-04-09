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

    public partial class Modifierligne : Form
    {
        int idLigne = 0;
        public Modifierligne(string id, string des, string qte, string prix)
        {
            InitializeComponent();
            label1.Text = id;
            txt_designation.Text = des;
            txt_quantites.Text = qte;
            txt_prix.Text = prix;
            txt_tva.Text = "19";
            idLigne = Convert.ToInt32(id);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string designation = txt_designation.Text;
            int quantite = int.Parse(txt_quantites.Text);
            decimal prix = decimal.Parse(txt_prix.Text);
            decimal tva = decimal.Parse(txt_tva.Text);

            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();

            con.Open();

            SqlCommand cmd = new SqlCommand(
            @"UPDATE LigneFacture 
          SET Designation=@des, Quantite=@q, PrixUnitaire=@p, TauxTVA=@tva
          WHERE IdLigne=@id", con);

            cmd.Parameters.AddWithValue("@des", designation);
            cmd.Parameters.AddWithValue("@q", quantite);
            cmd.Parameters.AddWithValue("@p", prix);
            cmd.Parameters.AddWithValue("@tva", tva);
            cmd.Parameters.AddWithValue("@id", idLigne);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Modification réussie ✔");

            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Modifierligne_Load(object sender, EventArgs e)
        {

        }
    }
}
