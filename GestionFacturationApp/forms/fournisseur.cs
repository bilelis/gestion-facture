using GestionFacturationApp.forms;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFacturationApp
{
    public partial class Fournisseur : Form
    {
        public Fournisseur()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();
            con.Open();
            string query = "SELECT * FROM Fournisseur";
            SqlDataAdapter cmd = new SqlDataAdapter(query, con);


            DataTable table = new DataTable();
            cmd.Fill(table);
            data.AutoGenerateColumns = true;
            data.DataSource = table;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            { 
                DbConnection db = new DbConnection();
                SqlConnection con = db.GetConnection();
                con.Open();
                MessageBox.Show("Connexion réussie ✅");
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        void LoadFournisseur()
        {
            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();

            string query = "SELECT * FROM Fournisseur";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            data.DataSource = dt;
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (txt_id.Text == "" || txt_nom.Text == "" || txt_adr.Text == "" || txt_telephone.Text == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs !");
                return;
            }

            if (!txt_telephone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Téléphone invalide");
                return;
            }
            DbConnection DB = new DbConnection();
            SqlConnection con = DB.GetConnection();

            string query = "INSERT INTO Fournisseur ( Nom, Adresse, Telephone, Email, MatriculeFiscal) " +
                   "VALUES (@IdFournisseur,@Nom,@Adresse,@Telephone,@Email,@Matricule)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Nom", txt_nom.Text);
            cmd.Parameters.AddWithValue("@Adresse", txt_telephone.Text);
            cmd.Parameters.AddWithValue("@Telephone", txt_adr.Text);
            cmd.Parameters.AddWithValue("@Email", txt_email.Text);
            cmd.Parameters.AddWithValue("@Matricule", txt_matricule.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Fournisseur ajouté");

            LoadFournisseur();
            con.Close();
        }


        int id;

        private void txt_mareicule_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Veuillez sélectionner un fournisseur !");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Tu veux vraiment supprimer ce fournisseur ?",
                "Confirmation",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                DbConnection db = new DbConnection();
                SqlConnection con = db.GetConnection();

                string query = "DELETE FROM Fournisseur WHERE IdFournisseur=@Id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Fournisseur supprimé ✔");

                LoadFournisseur();

                id = 0; // reset
            }
        }

        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(data.Rows[e.RowIndex].Cells[0].Value);


                txt_id.Text = data.Rows[e.RowIndex].Cells[0].Value.ToString();

            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (data.CurrentRow != null)
            {
                string id = Convert.ToString(data.CurrentRow.Cells[0].Value) ?? "";
                string nom = Convert.ToString(data.CurrentRow.Cells[1].Value) ?? "";
                string adresse = Convert.ToString(data.CurrentRow.Cells[2].Value) ?? "";
                string telephone = Convert.ToString(data.CurrentRow.Cells[3].Value) ?? "";
                string email = Convert.ToString(data.CurrentRow.Cells[4].Value) ?? "";
                string matricule = Convert.ToString(data.CurrentRow.Cells[5].Value) ?? "";

                Addfournisseur form = new Addfournisseur(id, nom, adresse, telephone, email, matricule);
                form.ShowDialog();
                LoadFournisseur();
            }

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // Event handler for groupBox1 Enter event
        }

        private void txt_email_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

