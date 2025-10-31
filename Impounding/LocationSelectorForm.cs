// LocationSelectorForm.cs
// New form for selecting Barangay locations in North Caloocan (Zones 12-15, Barangays 132-177).
// Launched from entity forms or dashboard for input during ticketing/towing.
// Uses ListBox for selection (scrollable); returns selected barangay via DialogResult.

using System;
using System.Drawing;
using System.Windows.Forms;

using Impounding.UI;

namespace Impounding
{
    public partial class LocationSelectorForm : Form
    {
        public string SelectedBarangay { get; private set; } = "";
        private string[] _allBarangays;

        public LocationSelectorForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this, fullScreen: false);
            PopulateBarangays();
            // Search handler
            if (txtSearch != null)
                txtSearch.TextChanged += (s, e) => FilterBarangays(txtSearch.Text);
        }

        // Public property for safe access from other forms (e.g., set title externally)
        public string TitleText
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value; }
        }

        private void PopulateBarangays()
        {
            // Full list: Barangays 132–177 (Zones 12-15, North Caloocan).
            // Named ones included; others as "Barangay XXX".
            _allBarangays = new string[] {
                "Barangay 132", "Barangay 133", "Barangay 134", "Barangay 135", "Barangay 136",
                "Barangay 137", "Barangay 138", "Barangay 139", "Barangay 140", "Barangay 141",
                "Barangay 142", "Barangay 143", "Barangay 144", "Barangay 145", "Barangay 146",
                "Barangay 147", "Barangay 148", "Barangay 149", "Barangay 150", "Barangay 151",
                "Barangay 152", "Barangay 153", "Barangay 154", "Barangay 155", "Barangay 156",
                "Barangay 157", "Barangay 158", "Barangay 159", "Barangay 160", "Barangay 161",
                "Barangay 162", "Barangay 163", "Barangay 164", "Bagbaguin (Barangay 165)", "Kaybiga (Barangay 166)",
                "Llano (Barangay 167)", "Deparo (Barangay 168)", "Barangay 169", "Deparo 2 (Barangay 170)",
                "Bagumbong (Barangay 171)", "Urduja Village (Barangay 172)", "Congress Village (Barangay 173)",
                "Barangay 174", "Barangay 175", "Barangay 176", "Barangay 177"
            };

            lstBarangays.Items.Clear();
            lstBarangays.Items.AddRange(_allBarangays);
        }

        private void FilterBarangays(string query)
        {
            if (_allBarangays == null) return;
            query = (query ?? "").Trim();
            lstBarangays.BeginUpdate();
            lstBarangays.Items.Clear();
            foreach (var b in _allBarangays)
            {
                if (query.Length == 0 || b.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                    lstBarangays.Items.Add(b);
            }
            lstBarangays.EndUpdate();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (lstBarangays.SelectedItem != null)
            {
                SelectedBarangay = lstBarangays.SelectedItem.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a barangay.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
