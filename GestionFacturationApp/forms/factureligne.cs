using iText.IO.Image;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
// ✅ FIX CS1061 — SetBold / SetItalic viennent de ce namespace
using iText.Layout.Element;   // nécessaire pour les extensions sur Cell/Paragraph
using iText.Layout.Properties;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.Metadata;
using ImageDataFactory = iText.IO.Image.ImageDataFactory;
using iTextCell = iText.Layout.Element.Cell;
using iTextDocument = iText.Layout.Document;                      // ← "Document" renommé
using iTextHAlign = iText.Layout.Properties.HorizontalAlignment;// ← "HorizontalAlignment" renommé
using iTextImage = iText.Layout.Element.Image;                 // ← "Image" renommée
using iTextParagraph = iText.Layout.Element.Paragraph;
using iTextTable = iText.Layout.Element.Table;
using PdfDocument = iText.Kernel.Pdf.PdfDocument;
using PdfWriter = iText.Kernel.Pdf.PdfWriter;
using TextAlignment = iText.Layout.Properties.TextAlignment;
using UnitValue = iText.Layout.Properties.UnitValue;
namespace GestionFacturationApp.forms
{
    public partial class factureligne : Form
    {
        int factureId;

        public factureligne(int id)
        {
            InitializeComponent();
            factureId = id;

            LoadLignes();
            CalculateAndUpdateFacture();
        }
        private void CalculerLigne()
        {
            try
            {
                int qte = int.Parse(text_quantites.Text);
                decimal prix = decimal.Parse(txt_prix.Text);

                decimal total = qte * prix;

                txt_total.Text = total.ToString("0.00");
            }
            catch
            {
                txt_total.Text = "0.00";
            }
        }

        private void text_quantites_TextChanged(object sender, EventArgs e)
        {
            CalculerLigne();
        }

        private void txt_prix_TextChanged(object sender, EventArgs e)
        {
            CalculerLigne();
        }
        // 🔹 LOAD LIGNES
        void LoadLignes()
        {
            DbConnection db = new DbConnection();
            SqlConnection con = db.GetConnection();

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT IdLigne, Designation, Quantite, PrixUnitaire, TauxTVA FROM LigneFacture WHERE IdFacture = @id",
                con);

            da.SelectCommand.Parameters.AddWithValue("@id", factureId);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataV.DataSource = dt;

            con.Close();
        }

        // 🔹 AJOUT LIGNE
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_desgnation.Text == "" || text_quantites.Text == "" || txt_prix.Text == "")
                {
                    MessageBox.Show("Remplir les champs !");
                    return;
                }

                string designation = txt_desgnation.Text;
                int quantite = int.Parse(text_quantites.Text);
                decimal prix = decimal.Parse(txt_prix.Text);
                decimal tauxTVA = 19;

                DbConnection db = new DbConnection();
                SqlConnection con = db.GetConnection();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO LigneFacture(IdFacture,Designation,Quantite,PrixUnitaire,TauxTVA) " +
                    "VALUES(@id,@des,@q,@p,@tva)", con);

                cmd.Parameters.AddWithValue("@id", factureId);
                cmd.Parameters.AddWithValue("@des", designation);
                cmd.Parameters.AddWithValue("@q", quantite);
                cmd.Parameters.AddWithValue("@p", prix);
                cmd.Parameters.AddWithValue("@tva", tauxTVA);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Ligne ajoutée ✔");

                LoadLignes();
                CalculateAndUpdateFacture();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }
        }

        // 🔹 CALCUL + UPDATE FACTURE
        private void CalculateAndUpdateFacture()
        {
            decimal totalHT = 0;
            decimal totalTVA = 0;
            decimal totalTTC = 0;

            foreach (DataGridViewRow row in dataV.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    int qte = Convert.ToInt32(row.Cells[2].Value);
                    decimal prix = Convert.ToDecimal(row.Cells[3].Value);
                    decimal tva = Convert.ToDecimal(row.Cells[4].Value);

                    decimal ht = qte * prix;
                    decimal mtva = ht * tva / 100;
                    decimal ttc = ht + mtva;

                    totalHT += ht;
                    totalTVA += mtva;
                    totalTTC += ttc;
                }
            }

            txt_HT.Text = totalHT.ToString("0.00");
            txt_TVA.Text = totalTVA.ToString("0.00");
            txt_TTC.Text = totalTTC.ToString("0.00");

            DbConnection db = new DbConnection();
            SqlConnection cn = db.GetConnection();

            cn.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Facture SET MontantHT=@ht, MontantTVA=@tva, MontantTTC=@ttc WHERE IdFacture=@id", cn);

            cmd.Parameters.AddWithValue("@ht", totalHT);
            cmd.Parameters.AddWithValue("@tva", totalTVA);
            cmd.Parameters.AddWithValue("@ttc", totalTTC);
            cmd.Parameters.AddWithValue("@id", factureId);

            cmd.ExecuteNonQuery();
            cn.Close();
        }

        // 🔹 DELETE LIGNE
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataV.CurrentRow == null)
                {
                    MessageBox.Show("Sélectionner une ligne !");
                    return;
                }

                int idLigne = Convert.ToInt32(dataV.CurrentRow.Cells[0].Value);

                DialogResult result = MessageBox.Show(
                    "Supprimer cette ligne ?",
                    "Confirmation",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    DbConnection db = new DbConnection();
                    SqlConnection cn = db.GetConnection();

                    cn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM LigneFacture WHERE IdLigne=@id", cn);

                    cmd.Parameters.AddWithValue("@id", idLigne);

                    cmd.ExecuteNonQuery();
                    cn.Close();

                    MessageBox.Show("Ligne supprimée ✔");

                    LoadLignes();
                    CalculateAndUpdateFacture();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }
        }

        // 🔹 LOAD FORM
        private void factureligne_Load(object sender, EventArgs e)
        {
            LoadLignes();
        }
        private void modifier_Click(object sender, EventArgs e)
        {
            if (dataV.CurrentRow == null)
            {
                MessageBox.Show("Sélectionner une ligne !");
                return;
            }

            string id = dataV.CurrentRow.Cells[0].Value?.ToString() ?? string.Empty;
            string des = dataV.CurrentRow.Cells[1].Value?.ToString() ?? string.Empty;
            string qte = dataV.CurrentRow.Cells[2].Value?.ToString() ?? string.Empty;
            string prix = dataV.CurrentRow.Cells[3].Value?.ToString() ?? string.Empty;

            Modifierligne f = new Modifierligne(id, des, qte, prix);
            f.ShowDialog();

            LoadLignes(); // 🔄 refresh
            CalculateAndUpdateFacture();
        }
        private void label1_Click(object sender, EventArgs e)
        {
            label1.Text = factureId.ToString();

        }

        private void txt_HT_Click(object sender, EventArgs e)
        {

        }

        private void txt_TVA_Click(object sender, EventArgs e)
        {

        }

        private void txt_TTC_Click(object sender, EventArgs e)
        {

        }

        private void txt_desgnation_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_total_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }


}