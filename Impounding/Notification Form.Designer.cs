// NotificationForm.Designer.cs
// Designer for Notification form.
// Inputs: TVR ID, Contact, Violation, Fines NumericUpDown, Deadline DateTimePicker; preview RichTextBox.

namespace Impounding
{
    partial class NotificationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblEntityTitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblDeadline = new System.Windows.Forms.Label();
            this.lblFines = new System.Windows.Forms.Label();
            this.lblViolation = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.lblTvrId = new System.Windows.Forms.Label();
            this.dtpDeadline = new System.Windows.Forms.DateTimePicker();
            this.nudFines = new System.Windows.Forms.NumericUpDown();
            this.txtViolation = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.txtTvrId = new System.Windows.Forms.TextBox();
            this.dgvNotifications = new System.Windows.Forms.DataGridView();
            this.lblDescription = new System.Windows.Forms.Label();
            this.btnSendNotification = new System.Windows.Forms.Button();
            this.rtbNoticePreview = new System.Windows.Forms.RichTextBox();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFines)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotifications)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.Navy;
            this.panelHeader.Controls.Add(this.lblEntityTitle);
            this.panelHeader.Controls.Add(this.btnBack);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(763, 60);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);
            // 
            // lblEntityTitle
            // 
            this.lblEntityTitle.AutoSize = true;
            this.lblEntityTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblEntityTitle.ForeColor = System.Drawing.Color.White;
            this.lblEntityTitle.Location = new System.Drawing.Point(12, 15);
            this.lblEntityTitle.Name = "lblEntityTitle";
            this.lblEntityTitle.Size = new System.Drawing.Size(211, 30);
            this.lblEntityTitle.TabIndex = 0;
            this.lblEntityTitle.Text = "Owner Notification";
            this.lblEntityTitle.Click += new System.EventHandler(this.lblEntityTitle_Click);
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.Navy;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(612, 15);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 30);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click_1);
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.LightGray;
            this.panelContent.Controls.Add(this.lblDeadline);
            this.panelContent.Controls.Add(this.lblFines);
            this.panelContent.Controls.Add(this.lblViolation);
            this.panelContent.Controls.Add(this.lblContact);
            this.panelContent.Controls.Add(this.lblTvrId);
            this.panelContent.Controls.Add(this.dtpDeadline);
            this.panelContent.Controls.Add(this.nudFines);
            this.panelContent.Controls.Add(this.txtViolation);
            this.panelContent.Controls.Add(this.txtContact);
            this.panelContent.Controls.Add(this.txtTvrId);
            this.panelContent.Controls.Add(this.dgvNotifications);
            this.panelContent.Controls.Add(this.lblDescription);
            this.panelContent.Controls.Add(this.btnSendNotification);
            this.panelContent.Controls.Add(this.rtbNoticePreview);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 60);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(763, 489);
            this.panelContent.TabIndex = 1;
            this.panelContent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelContent_Paint);
            // 
            // lblDeadline
            // 
            this.lblDeadline.AutoSize = true;
            this.lblDeadline.Location = new System.Drawing.Point(20, 227);
            this.lblDeadline.Name = "lblDeadline";
            this.lblDeadline.Size = new System.Drawing.Size(52, 13);
            this.lblDeadline.TabIndex = 12;
            this.lblDeadline.Text = "Deadline:";
            this.lblDeadline.Click += new System.EventHandler(this.lblDeadline_Click);
            // 
            // lblFines
            // 
            this.lblFines.AutoSize = true;
            this.lblFines.Location = new System.Drawing.Point(20, 183);
            this.lblFines.Name = "lblFines";
            this.lblFines.Size = new System.Drawing.Size(35, 13);
            this.lblFines.TabIndex = 11;
            this.lblFines.Text = "Fines:";
            this.lblFines.Click += new System.EventHandler(this.lblFines_Click);
            // 
            // lblViolation
            // 
            this.lblViolation.AutoSize = true;
            this.lblViolation.Location = new System.Drawing.Point(20, 144);
            this.lblViolation.Name = "lblViolation";
            this.lblViolation.Size = new System.Drawing.Size(50, 13);
            this.lblViolation.TabIndex = 10;
            this.lblViolation.Text = "Violation:";
            this.lblViolation.Click += new System.EventHandler(this.lblViolation_Click);
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new System.Drawing.Point(20, 110);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(47, 13);
            this.lblContact.TabIndex = 9;
            this.lblContact.Text = "Contact:";
            this.lblContact.Click += new System.EventHandler(this.lblContact_Click);
            // 
            // lblTvrId
            // 
            this.lblTvrId.AutoSize = true;
            this.lblTvrId.Location = new System.Drawing.Point(17, 71);
            this.lblTvrId.Name = "lblTvrId";
            this.lblTvrId.Size = new System.Drawing.Size(46, 13);
            this.lblTvrId.TabIndex = 8;
            this.lblTvrId.Text = "TVR ID:";
            this.lblTvrId.Click += new System.EventHandler(this.lblTvrId_Click);
            // 
            // dtpDeadline
            // 
            this.dtpDeadline.Location = new System.Drawing.Point(20, 243);
            this.dtpDeadline.Name = "dtpDeadline";
            this.dtpDeadline.Size = new System.Drawing.Size(200, 20);
            this.dtpDeadline.TabIndex = 7;
            this.dtpDeadline.ValueChanged += new System.EventHandler(this.dtpDeadline_ValueChanged_1);
            // 
            // nudFines
            // 
            this.nudFines.Location = new System.Drawing.Point(20, 204);
            this.nudFines.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudFines.Name = "nudFines";
            this.nudFines.Size = new System.Drawing.Size(200, 20);
            this.nudFines.TabIndex = 6;
            this.nudFines.ValueChanged += new System.EventHandler(this.nudFines_ValueChanged);
            // 
            // txtViolation
            // 
            this.txtViolation.Location = new System.Drawing.Point(20, 160);
            this.txtViolation.Name = "txtViolation";
            this.txtViolation.Size = new System.Drawing.Size(200, 20);
            this.txtViolation.TabIndex = 5;
            this.txtViolation.TextChanged += new System.EventHandler(this.txtViolation_TextChanged);
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(17, 126);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(200, 20);
            this.txtContact.TabIndex = 4;
            this.txtContact.TextChanged += new System.EventHandler(this.txtContact_TextChanged);
            // 
            // txtTvrId
            // 
            this.txtTvrId.Location = new System.Drawing.Point(17, 87);
            this.txtTvrId.Name = "txtTvrId";
            this.txtTvrId.Size = new System.Drawing.Size(200, 20);
            this.txtTvrId.TabIndex = 3;
            this.txtTvrId.TextChanged += new System.EventHandler(this.txtTvrId_TextChanged);
            // 
            // dgvNotifications
            // 
            this.dgvNotifications.AllowUserToAddRows = false;
            this.dgvNotifications.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvNotifications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotifications.BackgroundColor = System.Drawing.Color.White;
            this.dgvNotifications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotifications.Location = new System.Drawing.Point(7, 306);
            this.dgvNotifications.Name = "dgvNotifications";
            this.dgvNotifications.ReadOnly = true;
            this.dgvNotifications.RowHeadersWidth = 62;
            this.dgvNotifications.RowTemplate.Height = 24;
            this.dgvNotifications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotifications.Size = new System.Drawing.Size(672, 160);
            this.dgvNotifications.TabIndex = 2;
            this.dgvNotifications.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotifications_CellContentClick);
            // 
            // lblDescription
            // 
            this.lblDescription.BackColor = System.Drawing.Color.White;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.Black;
            this.lblDescription.Location = new System.Drawing.Point(3, 10);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Padding = new System.Windows.Forms.Padding(10);
            this.lblDescription.Size = new System.Drawing.Size(754, 50);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "LTO notifies owner via registered contact info (from Official Receipt/Certificate" +
    " of Registration or OR/CR). Notice includes violation, fines, and retrieval dead" +
    "line (e.g., 15-30 days).";
            this.lblDescription.Click += new System.EventHandler(this.lblDescription_Click);
            // 
            // btnSendNotification
            // 
            this.btnSendNotification.BackColor = System.Drawing.Color.Navy;
            this.btnSendNotification.FlatAppearance.BorderSize = 0;
            this.btnSendNotification.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendNotification.ForeColor = System.Drawing.Color.White;
            this.btnSendNotification.Location = new System.Drawing.Point(23, 269);
            this.btnSendNotification.Name = "btnSendNotification";
            this.btnSendNotification.Size = new System.Drawing.Size(150, 30);
            this.btnSendNotification.TabIndex = 0;
            this.btnSendNotification.Text = "Send Notification";
            this.btnSendNotification.UseVisualStyleBackColor = false;
            this.btnSendNotification.Click += new System.EventHandler(this.btnSendNotification_Click_1);
            // 
            // rtbNoticePreview
            // 
            this.rtbNoticePreview.Location = new System.Drawing.Point(240, 80);
            this.rtbNoticePreview.Name = "rtbNoticePreview";
            this.rtbNoticePreview.ReadOnly = true;
            this.rtbNoticePreview.Size = new System.Drawing.Size(517, 170);
            this.rtbNoticePreview.TabIndex = 13;
            this.rtbNoticePreview.Text = "";
            this.rtbNoticePreview.TextChanged += new System.EventHandler(this.rtbNoticePreview_TextChanged);
            // 
            // NotificationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(763, 549);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "NotificationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Owner Notification - LTO System";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFines)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotifications)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblEntityTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button btnSendNotification;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.DataGridView dgvNotifications;
        private System.Windows.Forms.TextBox txtTvrId;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.TextBox txtViolation;
        private System.Windows.Forms.NumericUpDown nudFines;
        private System.Windows.Forms.DateTimePicker dtpDeadline;
        private System.Windows.Forms.RichTextBox rtbNoticePreview;
        private System.Windows.Forms.Label lblTvrId;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.Label lblViolation;
        private System.Windows.Forms.Label lblFines;
        private System.Windows.Forms.Label lblDeadline;
    }
}