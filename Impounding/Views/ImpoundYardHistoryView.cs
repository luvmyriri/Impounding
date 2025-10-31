using System;
using System.Windows.Forms;

namespace Impounding.Views
{
    public partial class ImpoundYardHistoryView : UserControl
    {
        public ImpoundYardHistoryView()
        {
            InitializeComponent();
            LoadForm();
        }

        private void LoadForm()
        {
            var form = new ImpoundYardHistoryForm();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            hostPanel.Controls.Clear();
            hostPanel.Controls.Add(form);
            form.Show();
        }
    }
}
