using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Impounding.UI
{
    // Website-like palette: white, blue, gray
    public static class AppColors
    {
        // Blues
        public static Color PrimaryBlue = ColorTranslator.FromHtml("#1E88E5");   // main buttons, accents
        public static Color DarkBlue = ColorTranslator.FromHtml("#0D47A1");      // header, sidebar
        public static Color LightBlue = ColorTranslator.FromHtml("#64B5F6");     // hovers, subtle accents

        // Grays
        public static Color BackgroundLight = ColorTranslator.FromHtml("#F2F4F7"); // page background
        public static Color SurfaceWhite = Color.White;                            // cards, panels
        public static Color BorderGray = ColorTranslator.FromHtml("#E5E7EB");      // borders
        public static Color TextDark = ColorTranslator.FromHtml("#111827");        // headings
        public static Color TextMuted = ColorTranslator.FromHtml("#6B7280");       // captions

        // Card variations within blue/gray theme
        public static Color CardBlue = ColorTranslator.FromHtml("#2196F3");
        public static Color CardBlueDark = ColorTranslator.FromHtml("#1565C0");
        public static Color CardGray = ColorTranslator.FromHtml("#9CA3AF");
    }

    public static class AppFonts
    {
        public static readonly string Family = "Times New Roman";
        public static Font Title = new Font(Family, 16F, FontStyle.Bold);
        public static Font Heading = new Font(Family, 14F, FontStyle.Bold);
        public static Font Subheading = new Font(Family, 12F, FontStyle.Regular);
        public static Font Body = new Font(Family, 10F, FontStyle.Regular);
        public static Font Caption = new Font(Family, 9F, FontStyle.Regular);
        public static Font StatNumber = new Font(Family, 24F, FontStyle.Bold);
    }

    public class StatCard : Panel
    {
        private Label lblTitle;
        private Label lblValue;
        private Label lblSubtext;

        public string Title
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        public string Value
        {
            get => lblValue.Text;
            set => lblValue.Text = value;
        }

        public string Subtext
        {
            get => lblSubtext.Text;
            set => lblSubtext.Text = value;
        }

        public Color CardColor
        {
            get => BackColor;
            set => BackColor = value;
        }

        public StatCard()
        {
            Size = new Size(260, 140);
            BackColor = AppColors.CardBlue;
            Margin = new Padding(12);

            lblTitle = new Label
            {
                Location = new Point(15, 15),
                Size = new Size(190, 20),
                ForeColor = Color.White,
                Font = AppFonts.Body,
                Text = "Statistic"
            };

            lblValue = new Label
            {
                Location = new Point(15, 45),
                Size = new Size(190, 40),
                ForeColor = Color.White,
                Font = AppFonts.StatNumber,
                Text = "0"
            };

            lblSubtext = new Label
            {
                Location = new Point(15, 95),
                Size = new Size(190, 20),
                ForeColor = AppColors.TextMuted,
                Font = AppFonts.Caption,
                Text = "Updated now"
            };

            Controls.Add(lblTitle);
            Controls.Add(lblValue);
            Controls.Add(lblSubtext);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Rounded corners
            using (GraphicsPath path = new GraphicsPath())
            {
                int radius = 8;
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(Width - radius, Height - radius, radius, radius, 0, 90);
                path.AddArc(0, Height - radius, radius, radius, 90, 90);
                path.CloseFigure();
                Region = new Region(path);
            }
        }
    }

    public class ModernButton : Button
    {
        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = AppColors.PrimaryBlue;
            ForeColor = Color.White;
            Font = AppFonts.Body;
            Size = new Size(160, 40);
            Cursor = Cursors.Hand;
            Margin = new Padding(8);

            MouseEnter += (s, e) => { BackColor = AppColors.LightBlue; };
            MouseLeave += (s, e) => { BackColor = AppColors.PrimaryBlue; };
        }
    }

    public static class ThemeHelper
    {
        public static void ApplyFormTheme(Form form, bool fullScreen = true)
        {
            if (form == null) return;

            form.BackColor = AppColors.BackgroundLight;
            form.Font = AppFonts.Body;
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.DoubleBuffered(true);
            form.Padding = new Padding(16);
            form.AutoScroll = false;

            if (fullScreen)
            {
                form.WindowState = FormWindowState.Maximized;
                form.StartPosition = FormStartPosition.CenterScreen;
                form.MaximizeBox = false;
            }

            // Standardize buttons and fonts
            foreach (Control c in form.Controls)
            {
                ApplyControlTheme(c);
                ApplyFontFamilyRecursive(c, AppFonts.Family);
            }
        }

        private static void ApplyControlTheme(Control c)
        {
            if (c is Panel p)
            {
                if (p.Dock == DockStyle.Top)
                {
                    p.BackColor = AppColors.DarkBlue;
                }
                else
                {
                    p.BackColor = AppColors.SurfaceWhite;
                }
                foreach (Control child in p.Controls) ApplyControlTheme(child);
            }
            else if (c is Button b && !(b is ModernButton))
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = AppColors.PrimaryBlue;
                b.ForeColor = Color.White;
                b.Height = 40;
                b.Margin = new Padding(8);
            }
            else if (c is Label l)
            {
                l.ForeColor = AppColors.TextDark;
            }
            else if (c is DataGridView dgv)
            {
                dgv.BackgroundColor = AppColors.SurfaceWhite;
                dgv.BorderStyle = BorderStyle.None;
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = AppColors.DarkBlue;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font(AppFonts.Family, 10F, FontStyle.Bold);
                dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F9FAFB");
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.RowTemplate.Height = 28;
            }
        }

        private static void ApplyFontFamilyRecursive(Control control, string family)
        {
            try
            {
                if (control.Font != null)
                {
                    control.Font = new Font(family, control.Font.Size, control.Font.Style);
                }
                foreach (Control child in control.Controls)
                {
                    ApplyFontFamilyRecursive(child, family);
                }
            }
            catch { /* ignore font issues on special controls */ }
        }

        // Enable DoubleBuffered on controls via reflection when protected
        private static void DoubleBuffered(this Control control, bool enable)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            prop?.SetValue(control, enable, null);
        }
    }
}
