using System;
using System.Windows.Forms;

namespace Impounding.Views
{
    public partial class TowingToImpoundView : UserControl
    {
        public TowingToImpoundView()
        {
            InitializeComponent();
            LoadForm();
        }

        private void LoadForm()
        {
            var form = new TowingToImpoundForm();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            hostPanel.Controls.Clear();
            hostPanel.Controls.Add(form);
            form.Show();
        }
    }
}
