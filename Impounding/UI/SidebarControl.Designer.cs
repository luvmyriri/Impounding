namespace Impounding.UI
{
    partial class SidebarControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel stack;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnViolation;
        private System.Windows.Forms.Button btnTowing;
        private System.Windows.Forms.Button btnSettlement;
        private System.Windows.Forms.Button btnRetrieval;
        private System.Windows.Forms.Button btnPostRetrieval;
        private System.Windows.Forms.Button btnHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.stack = new System.Windows.Forms.FlowLayoutPanel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnViolation = new System.Windows.Forms.Button();
            this.btnTowing = new System.Windows.Forms.Button();
            this.btnSettlement = new System.Windows.Forms.Button();
            this.btnRetrieval = new System.Windows.Forms.Button();
            this.btnPostRetrieval = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // SidebarControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(47, 125, 181);
            this.Padding = new System.Windows.Forms.Padding(16, 18, 16, 16);
            this.Dock = System.Windows.Forms.DockStyle.Left;
            this.Width = 220;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Visible = false;
            // 
            // stack
            // 
            this.stack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stack.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.stack.WrapContents = false;
            this.stack.AutoScroll = false;
            this.stack.Padding = new System.Windows.Forms.Padding(0);
            this.stack.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.stack);
            // 
            // Buttons (style once, text differs)
            // 
            ConfigureButton(this.btnDashboard, "\uE9D2", "Dashboard");
            ConfigureButton(this.btnViolation, "\uE730", "Violation Detection");
            ConfigureButton(this.btnTowing, "\uE804", "Towing to Impound");
            ConfigureButton(this.btnSettlement, "\uE8C7", "Settlement");
            ConfigureButton(this.btnRetrieval, "\uE898", "Retrieval");
            ConfigureButton(this.btnPostRetrieval, "\uE8D2", "Post Retrieval");
            ConfigureButton(this.btnHistory, "\uE81C", "Impound Yard History");

            this.stack.Controls.Add(this.btnDashboard);
            this.stack.Controls.Add(this.btnViolation);
            this.stack.Controls.Add(this.btnTowing);
            this.stack.Controls.Add(this.btnSettlement);
            this.stack.Controls.Add(this.btnRetrieval);
            this.stack.Controls.Add(this.btnPostRetrieval);
            this.stack.Controls.Add(this.btnHistory);

            this.ResumeLayout(false);
        }

        private void ConfigureButton(System.Windows.Forms.Button b, string glyph, string text)
        {
            b.Text = "  " + text;
            b.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            b.BackColor = System.Drawing.Color.FromArgb(46, 121, 176);
            b.ForeColor = System.Drawing.Color.White;
            b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(58, 136, 197);
            b.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(39, 108, 159);
            b.UseVisualStyleBackColor = false;
            b.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            b.Size = new System.Drawing.Size(188, 44);
            b.Margin = new System.Windows.Forms.Padding(0, 10, 0, 10);
            b.Padding = new System.Windows.Forms.Padding(36, 0, 0, 0);
            b.TabStop = false;

            // icon label
            var icon = new System.Windows.Forms.Label();
            icon.Text = glyph;
            icon.Font = new System.Drawing.Font("Segoe MDL2 Assets", 13F);
            icon.ForeColor = System.Drawing.Color.White;
            icon.AutoSize = false;
            icon.Width = 24;
            icon.Height = 44;
            icon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            icon.Left = 8;
            icon.Top = 0;
            icon.BackColor = System.Drawing.Color.Transparent;
            b.Controls.Add(icon);
        }
    }
}
