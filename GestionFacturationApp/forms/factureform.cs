using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestionFacturationApp.forms
{
#pragma warning disable CS8981 // The type name only contains lower-cased ascii characters. Such names may become reserved for the language.
    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    public partial class fournisseur : Form
#pragma warning restore CS8981 // The type name only contains lower-cased ascii characters. Such names may become reserved for the language.
    {
        public fournisseur()
        {
            InitializeComponent();
            this.Load += new EventHandler(factureform_Load); // ✅ Wire up the Load event
        }
      
        void LoadFacture()
        {
            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();
            try
            {
                con.Open(); // ✅ Always open explicitly
                string query = "SELECT * FROM Facture";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable table = new DataTable();
                da.Fill(table);
                dataF.AutoGenerateColumns = true;
                dataF.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement factures: " + ex.Message);
            }
            finally
            {
                con.Close(); // ✅ Always close the connection
            }

        }
        void LoadFournisseur()
        {
            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();

            try
            {
                con.Open(); // ✅ Always open explicitly
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdFournisseur, Nom FROM Fournisseur", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cb.DataSource = dt;
                cb.DisplayMember = "Nom";
                cb.ValueMember = "IdFournisseur";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement fournisseurs: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

       
        private void factureform_Load(object? sender, EventArgs e)
        {
            LoadFournisseur(); // ✅ Called on form load
            dataF.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // ✅ Select whole row
            dataF.MultiSelect = false; // ✅ Only one row at a time
        }

        private void button5_Click(object? sender, EventArgs e)
        {
            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();

            try
            {
                con.Open(); // ✅ Open before use
                string query = "SELECT * FROM Facture";
                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable table = new DataTable();
                da.Fill(table);

                dataF.AutoGenerateColumns = true;
                dataF.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement factures: " + ex.Message);
            }
            finally
            {
                con.Close(); // ✅ Always close
            }
        }

        private void cb_SelectedIndexChanged(object? sender, EventArgs e)
        {
        }
        int id = 0;
        int idf = 0;
        
        private void dataF_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dataF.Rows[e.RowIndex].Cells[0].Value);
                
            }
       
        }
       
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            string status = "";

            if (radio_payée.Checked)
                status = "Payée";
            else if (radio_traite.Checked)
                status = "Traite";
            else if (radio_annuler.Checked)
                status = "Annulée";
            else
            {
                MessageBox.Show("Choisir status !");
                return;
            }

            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
 "INSERT INTO Facture (NumeroFacture, DateFacture, IdFournisseur, Statut, MontantHT, MontantTVA, MontantTTC) " +
 "VALUES (@num,@date,@idf,@st,0,0,0)", con);

            cmd.Parameters.AddWithValue("@num", txt_numero.Text);
            cmd.Parameters.AddWithValue("@date", date_facture.Value);
            cmd.Parameters.AddWithValue("@idf", cb.SelectedValue);
            cmd.Parameters.AddWithValue("@st", status);
          
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Facture ajoutée avec montant = 0 ✅");

            LoadFacture();
        }

        private void date_ValueChanged(object sender, EventArgs e)
        {

        }

        private void radio_payée_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radio_annuler_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Veuillez sélectionner une facture !");
                return;
            }

            // Ask confirmation
            DialogResult result = MessageBox.Show(
                "Tu veux vraiment supprimer cette facture ?",
                "Confirmation",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                DbConnection db = new DbConnection();
                SqlConnection con = db.GetConnection();

                // Correct table and column
                string query = "DELETE FROM Facture WHERE IdFacture = @Id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Facture supprimée ✔");

                LoadFacture(); // Make sure you have this method to reload your Factures

                id = 0; // reset selected id
            }
        }

        private string GetDebuggerDisplay()
        {
            return ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataF.SelectedRows.Count == 0)
            {
                MessageBox.Show("Choisir une facture !");
                return;
            }
            idf = Convert.ToInt32(dataF.SelectedRows[0].Cells[0].Value);
            factureligne f = new factureligne(idf);
            f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataF.CurrentRow == null)
            {
                MessageBox.Show("Sélectionner une facture !");
                return;
            }

            string id = Convert.ToString(dataF.CurrentRow.Cells[0].Value) ?? ""; // ✅ IdFacture
            string numero = Convert.ToString(dataF.CurrentRow.Cells[1].Value) ?? "";
            string date = Convert.ToString(dataF.CurrentRow.Cells[2].Value) ?? "";
            string statut = Convert.ToString(dataF.CurrentRow.Cells[3].Value) ?? "";
            string montantHT = Convert.ToString(dataF.CurrentRow.Cells[4].Value) ?? "";
            string tva = Convert.ToString(dataF.CurrentRow.Cells[5].Value) ?? "";
            string montantTTC = Convert.ToString(dataF.CurrentRow.Cells[6].Value) ?? "";

            modiferFacture form = new modiferFacture(id, numero, date, statut, montantHT, tva, montantTTC);
            form.ShowDialog();
            LoadFacture(); // ✅ Refresh après modification
        }
    }
    }
