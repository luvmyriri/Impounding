using System;
using System.Drawing;
using System.Windows.Forms;

namespace Impounding.UI
{
    public partial class SidebarControl : UserControl
    {
        // Events for original full navigation set
        public event EventHandler DashboardClicked;
        public event EventHandler ViolationClicked;
        public event EventHandler TowingClicked;
        public event EventHandler SettlementClicked;
        public event EventHandler RetrievalClicked;
        public event EventHandler PostRetrievalClicked;
        public event EventHandler HistoryClicked;

        private Button[] _allButtons;

        public SidebarControl()
        {
            InitializeComponent();
            _allButtons = new[] { btnDashboard, btnViolation, btnTowing, btnSettlement, btnRetrieval, btnPostRetrieval, btnHistory };
            WireEvents();
            SetActive(btnDashboard);
        }

        private void WireEvents()
        {
            btnDashboard.Click += (s, e) => { SetActive(btnDashboard); DashboardClicked?.Invoke(this, EventArgs.Empty); };
            btnViolation.Click += (s, e) => { SetActive(btnViolation); ViolationClicked?.Invoke(this, EventArgs.Empty); };
            btnTowing.Click += (s, e) => { SetActive(btnTowing); TowingClicked?.Invoke(this, EventArgs.Empty); };
            btnSettlement.Click += (s, e) => { SetActive(btnSettlement); SettlementClicked?.Invoke(this, EventArgs.Empty); };
            btnRetrieval.Click += (s, e) => { SetActive(btnRetrieval); RetrievalClicked?.Invoke(this, EventArgs.Empty); };
            btnPostRetrieval.Click += (s, e) => { SetActive(btnPostRetrieval); PostRetrievalClicked?.Invoke(this, EventArgs.Empty); };
            btnHistory.Click += (s, e) => { SetActive(btnHistory); HistoryClicked?.Invoke(this, EventArgs.Empty); };

            foreach (var b in _allButtons)
            {
                if (b == null) continue;
                b.MouseEnter += (s, e) => { if (!IsActive((Button)s)) { ((Button)s).BackColor = HoverColor; } };
                b.MouseLeave += (s, e) => { if (!IsActive((Button)s)) { ((Button)s).BackColor = DefaultColor; } };
                b.MouseDown += (s, e) => { ((Button)s).BackColor = DownColor; };
                b.MouseUp += (s, e) =>
                {
                    var btn = (Button)s;
                    if (IsActive(btn)) btn.BackColor = ActiveColor;
                    else btn.BackColor = HoverColor;
                };
            }
        }

        private static readonly Color DefaultColor = Color.FromArgb(46, 121, 176);
        private static readonly Color HoverColor = Color.FromArgb(58, 136, 197);
        private static readonly Color DownColor = Color.FromArgb(39, 108, 159);
        private static readonly Color ActiveColor = Color.FromArgb(33, 150, 243);

        private void SetActive(Button active)
        {
            foreach (var b in _allButtons)
            {
                if (b == null) continue;
                bool isActive = (b == active);
                b.BackColor = isActive ? ActiveColor : DefaultColor;
                b.Font = new Font("Segoe UI", 10F, isActive ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void SyncIconBackColor(Button b)
        {
            if (b?.Controls.Count > 0)
            {
                foreach (Control c in b.Controls)
                {
                    if (c is Label)
                    {
                        c.BackColor = Color.Transparent;
                    }
                }
            }
        }

        private bool IsActive(Button b)
        {
            return b != null && b.BackColor.ToArgb() == ActiveColor.ToArgb();
        }
    }
}
