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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestionFacturationApp.forms
{
    public partial class modiferFacture : Form
    {
        public modiferFacture(string id, string numero, string dateFacture, string statut, string montantHT, string tva, string montantTTC)
        {
            InitializeComponent();

            txt_id.Text = id;
            txt_numero.Text = numero;
            if (DateTime.TryParse(dateFacture, out DateTime dt))
                date_facture.Value = dt;
            txt_montant.Text = montantHT.ToString();
            if (statut == "Payée") radio_payée.Checked = true;
            else if (statut == "En attente") radio_traite.Checked = true;
            else if (statut == "Annulée") radio_annuler.Checked = true;
        }






        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            double montantHT = Convert.ToDouble(txt_montant.Text);
            double tva = montantHT * 0.19;
            double montantTTC = montantHT + tva;

            string statut = radio_payée.Checked ? "Payée" :
                            radio_traite.Checked ? "En attente" : "Annulée";

            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Facture SET " +
                "NumeroFacture=@Num, " +
                "DateFacture=@Date, " +
                "Statut=@Statut, " +
                "MontantHT=@HT, " +
                "MontantTVA=@TVA, " +
                "MontantTTC=@TTC " +
                "WHERE IdFacture=@Id", con);

            cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txt_id.Text));
            cmd.Parameters.AddWithValue("@Num", txt_numero.Text);
            cmd.Parameters.AddWithValue("@Date", date_facture.Value);
            cmd.Parameters.AddWithValue("@Statut", statut);
            cmd.Parameters.AddWithValue("@HT", montantHT);
            cmd.Parameters.AddWithValue("@TVA", tva);
            cmd.Parameters.AddWithValue("@TTC", montantTTC);

            con.Open();
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            if (rows > 0)
                MessageBox.Show("Facture mise à jour ✅");
            else
                MessageBox.Show("Aucune modification ");

            this.Close();
        }


        private void cb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_montant_TextChanged(object sender, EventArgs e)
        {

        }

        private void modiferFacture_Load(object sender, EventArgs e)
        {

        }

        private void txt_id_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
