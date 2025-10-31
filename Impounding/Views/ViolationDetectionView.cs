using System;
using System.Windows.Forms;

namespace Impounding.Views
{
    public partial class ViolationDetectionView : UserControl
    {
        public ViolationDetectionView()
        {
            InitializeComponent();
            LoadForm();
        }

        private void LoadForm()
        {
            var form = new ViolationDetectionForm();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            hostPanel.Controls.Clear();
            hostPanel.Controls.Add(form);
            form.Show();
        }
    }
}
