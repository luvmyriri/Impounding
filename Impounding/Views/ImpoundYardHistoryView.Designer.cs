namespace Impounding.Views
{
    partial class ImpoundYardHistoryView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel hostPanel;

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
            this.hostPanel = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // hostPanel
            // 
            this.hostPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostPanel.Location = new System.Drawing.Point(0, 0);
            this.hostPanel.Name = "hostPanel";
            this.hostPanel.Padding = new System.Windows.Forms.Padding(0);
            this.hostPanel.Size = new System.Drawing.Size(800, 600);
            this.hostPanel.TabIndex = 0;
            // 
            // ImpoundYardHistoryView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.hostPanel);
            this.Name = "ImpoundYardHistoryView";
            this.Size = new System.Drawing.Size(800, 600);
            this.ResumeLayout(false);
        }
    }
}
