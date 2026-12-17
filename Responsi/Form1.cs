using System.Data;

namespace Responsi
{
    public partial class Form1 : Form
    {
        private Database db = new Database();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cb_kontrak.SelectedIndex = 0;
            try
            {
                cb_project.DataSource = db.get_project();
                cb_project.DisplayMember = "nama_proyek";
                cb_project.ValueMember = "id_proyek";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            refresh_data();
        }

        private void refresh_data()
        {
            try
            {
                DataTable dt = db.get_developer();
                add_score_and_salary(dt);
                dg_display.DataSource = dt;
                if (dg_display.Columns.Contains("id_proyek"))
                    dg_display.Columns["id_proyek"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Adds "score" and "salary" columns, calculated with polymorphism:
        // Developer.Create() returns the right child class for each contract status,
        // and each child class has its own CalculateScore() and CalculateSalary().
        private void add_score_and_salary(DataTable dt)
        {
            dt.Columns.Add("score", typeof(string));
            dt.Columns.Add("salary", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                try
                {
                    Developer dev = Developer.Create(row["status_kontrak"].ToString() ?? "");
                    dev.FeaturesCompleted = Convert.ToInt32(row["fitur_selesai"]);
                    dev.BugsFound = Convert.ToInt32(row["jumlah_bug"]);

                    row["score"] = dev.CalculateScore().ToString();
                    row["salary"] = to_rupiah(dev.CalculateSalary());
                }
                catch (ArgumentException ex)
                {
                    row["score"] = "-";
                    row["salary"] = "Error: " + ex.Message;
                }
                catch (Exception)
                {
                    row["score"] = "-";
                    row["salary"] = "Error: invalid data";
                }
            }
        }

        private string to_rupiah(decimal value)
        {
            return "Rp " + value.ToString("N0", new System.Globalization.CultureInfo("id-ID"));
        }

        private void clear_form()
        {
            tb_name.Clear();
            tb_feature.Text = "0";
            tb_bugs.Text = "0";
            lbl_selected.Text = "";
            lbl_result.Text = "";
            cb_kontrak.SelectedIndex = 0;
        }

        // Reads the form into a Developer object, returns null if the input is invalid
        private Developer? read_form()
        {
            if (tb_name.Text.Trim() == "")
            {
                MessageBox.Show("Developer name cannot be empty.");
                return null;
            }
            if (cb_project.SelectedValue == null)
            {
                MessageBox.Show("Please choose a project.");
                return null;
            }
            if (!int.TryParse(tb_feature.Text, out int feature) || feature < 0 ||
                !int.TryParse(tb_bugs.Text, out int bugs) || bugs < 0)
            {
                MessageBox.Show("Features done and bugs found must be whole numbers (0 or more).");
                return null;
            }

            try
            {
                Developer dev = Developer.Create(cb_kontrak.Text);
                dev.Name = tb_name.Text;
                dev.FeaturesCompleted = feature;
                dev.BugsFound = bugs;
                dev.ProjectId = cb_project.SelectedValue.ToString() ?? "";
                return dev;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        private void bt_insert_Click(object sender, EventArgs e)
        {
            Developer? dev = read_form();
            if (dev == null) return;

            try
            {
                if (db.insert_developer(dev))
                {
                    MessageBox.Show("Data inserted!");
                    clear_form();
                    refresh_data();
                }
                else MessageBox.Show("Insert failed.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void bt_update_Click(object sender, EventArgs e)
        {
            if (lbl_selected.Text == "")
            {
                MessageBox.Show("Select a row first.");
                return;
            }
            Developer? dev = read_form();
            if (dev == null) return;
            dev.Id = lbl_selected.Text;

            try
            {
                if (db.update_developer(dev))
                {
                    MessageBox.Show("Data updated!");
                    clear_form();
                    refresh_data();
                }
                else MessageBox.Show("Update failed.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void bt_delete_Click(object sender, EventArgs e)
        {
            if (lbl_selected.Text == "")
            {
                MessageBox.Show("Select a row first.");
                return;
            }
            if (MessageBox.Show("Delete this developer?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                if (db.delete_developer(lbl_selected.Text))
                {
                    MessageBox.Show("Data deleted!");
                    clear_form();
                    refresh_data();
                }
                else MessageBox.Show("Delete failed.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void bt_clear_Click(object sender, EventArgs e)
        {
            clear_form();
        }

        private void dg_display_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dg_display.Rows[e.RowIndex];

            lbl_selected.Text = row.Cells["id"].Value.ToString();
            tb_name.Text = row.Cells["nama_dev"].Value.ToString();
            cb_kontrak.Text = row.Cells["status_kontrak"].Value.ToString();
            tb_feature.Text = row.Cells["fitur_selesai"].Value.ToString();
            tb_bugs.Text = row.Cells["jumlah_bug"].Value.ToString();
            cb_project.SelectedValue = row.Cells["id_proyek"].Value.ToString();

            // Show the calculated score and salary of the selected developer
            lbl_result.Text = "Score: " + row.Cells["score"].Value +
                              "   |   Salary: " + row.Cells["salary"].Value;
        }
    }
}
