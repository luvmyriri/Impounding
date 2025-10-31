// SettlementForm.Designer.cs
// Designer for Settlement of Fines form.
// Modernized UI: header, info card, form card with payments, preview card, modern grid, and summary label.

namespace Impounding
{
    partial class SettlementForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblEntityTitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblSummary = new System.Windows.Forms.Label();
            this.previewCard = new System.Windows.Forms.Panel();
            this.lblPreviewTitle = new System.Windows.Forms.Label();
            this.rtbReceiptPreview = new System.Windows.Forms.RichTextBox();
            this.formCard = new System.Windows.Forms.Panel();
            this.btnProcessPayment = new System.Windows.Forms.Button();
            this.lblPayment = new System.Windows.Forms.Label();
            this.lblFines = new System.Windows.Forms.Label();
            this.lblViolation = new System.Windows.Forms.Label();
            this.lblTvrId = new System.Windows.Forms.Label();
            this.nudPayment = new System.Windows.Forms.NumericUpDown();
            this.nudFines = new System.Windows.Forms.NumericUpDown();
            this.txtViolation = new System.Windows.Forms.TextBox();
            this.txtTvrId = new System.Windows.Forms.TextBox();
            this.infoCard = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.dgvSettlements = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.previewCard.SuspendLayout();
            this.formCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFines)).BeginInit();
            this.infoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSettlements)).BeginInit();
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
            this.panelHeader.Size = new System.Drawing.Size(1000, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // lblEntityTitle
            // 
            this.lblEntityTitle.AutoSize = true;
            this.lblEntityTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblEntityTitle.ForeColor = System.Drawing.Color.White;
            this.lblEntityTitle.Location = new System.Drawing.Point(12, 15);
            this.lblEntityTitle.Name = "lblEntityTitle";
            this.lblEntityTitle.Size = new System.Drawing.Size(212, 30);
            this.lblEntityTitle.TabIndex = 0;
            this.lblEntityTitle.Text = "Settlement of Fines";
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.Navy;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(880, 15);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 30);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelContent.Controls.Add(this.lblSummary);
            this.panelContent.Controls.Add(this.previewCard);
            this.panelContent.Controls.Add(this.formCard);
            this.panelContent.Controls.Add(this.infoCard);
            this.panelContent.Controls.Add(this.dgvSettlements);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 60);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(24);
            this.panelContent.Size = new System.Drawing.Size(1000, 640);
            this.panelContent.TabIndex = 1;
            // 
            // lblSummary
            // 
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummary.ForeColor = System.Drawing.Color.Navy;
            this.lblSummary.Location = new System.Drawing.Point(27, 612);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(84, 15);
            this.lblSummary.TabIndex = 100;
            this.lblSummary.Text = "Total Items: 0";
            // 
            // previewCard
            // 
            this.previewCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.previewCard.BackColor = System.Drawing.Color.White;
            this.previewCard.Controls.Add(this.lblPreviewTitle);
            this.previewCard.Controls.Add(this.rtbReceiptPreview);
            this.previewCard.Location = new System.Drawing.Point(652, 100);
            this.previewCard.Name = "previewCard";
            this.previewCard.Padding = new System.Windows.Forms.Padding(12);
            this.previewCard.Size = new System.Drawing.Size(324, 220);
            this.previewCard.TabIndex = 4;
            // 
            // lblPreviewTitle
            // 
            this.lblPreviewTitle.AutoSize = true;
            this.lblPreviewTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPreviewTitle.Location = new System.Drawing.Point(12, 12);
            this.lblPreviewTitle.Name = "lblPreviewTitle";
            this.lblPreviewTitle.Size = new System.Drawing.Size(59, 19);
            this.lblPreviewTitle.TabIndex = 1;
            this.lblPreviewTitle.Text = "Receipt";
            // 
            // rtbReceiptPreview
            // 
            this.rtbReceiptPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbReceiptPreview.BackColor = System.Drawing.Color.White;
            this.rtbReceiptPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbReceiptPreview.Location = new System.Drawing.Point(16, 40);
            this.rtbReceiptPreview.Name = "rtbReceiptPreview";
            this.rtbReceiptPreview.ReadOnly = true;
            this.rtbReceiptPreview.Size = new System.Drawing.Size(292, 164);
            this.rtbReceiptPreview.TabIndex = 0;
            this.rtbReceiptPreview.Text = "";
            // 
            // formCard
            // 
            this.formCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.formCard.BackColor = System.Drawing.Color.White;
            this.formCard.Controls.Add(this.btnProcessPayment);
            this.formCard.Controls.Add(this.lblPayment);
            this.formCard.Controls.Add(this.lblFines);
            this.formCard.Controls.Add(this.lblViolation);
            this.formCard.Controls.Add(this.lblTvrId);
            this.formCard.Controls.Add(this.nudPayment);
            this.formCard.Controls.Add(this.nudFines);
            this.formCard.Controls.Add(this.txtViolation);
            this.formCard.Controls.Add(this.txtTvrId);
            this.formCard.Location = new System.Drawing.Point(24, 100);
            this.formCard.Name = "formCard";
            this.formCard.Padding = new System.Windows.Forms.Padding(12);
            this.formCard.Size = new System.Drawing.Size(612, 220);
            this.formCard.TabIndex = 3;
            // 
            // btnProcessPayment
            // 
            this.btnProcessPayment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnProcessPayment.BackColor = System.Drawing.Color.Navy;
            this.btnProcessPayment.FlatAppearance.BorderSize = 0;
            this.btnProcessPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcessPayment.ForeColor = System.Drawing.Color.White;
            this.btnProcessPayment.Location = new System.Drawing.Point(16, 172);
            this.btnProcessPayment.Name = "btnProcessPayment";
            this.btnProcessPayment.Size = new System.Drawing.Size(150, 32);
            this.btnProcessPayment.TabIndex = 8;
            this.btnProcessPayment.Text = "Process Payment";
            this.btnProcessPayment.UseVisualStyleBackColor = false;
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPayment.Location = new System.Drawing.Point(320, 88);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(57, 15);
            this.lblPayment.TabIndex = 7;
            this.lblPayment.Text = "Payment:";
            // 
            // lblFines
            // 
            this.lblFines.AutoSize = true;
            this.lblFines.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFines.Location = new System.Drawing.Point(16, 88);
            this.lblFines.Name = "lblFines";
            this.lblFines.Size = new System.Drawing.Size(34, 15);
            this.lblFines.TabIndex = 6;
            this.lblFines.Text = "Fine:";
            // 
            // lblViolation
            // 
            this.lblViolation.AutoSize = true;
            this.lblViolation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblViolation.Location = new System.Drawing.Point(320, 16);
            this.lblViolation.Name = "lblViolation";
            this.lblViolation.Size = new System.Drawing.Size(56, 15);
            this.lblViolation.TabIndex = 5;
            this.lblViolation.Text = "Violation:";
            // 
            // lblTvrId
            // 
            this.lblTvrId.AutoSize = true;
            this.lblTvrId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTvrId.Location = new System.Drawing.Point(16, 16);
            this.lblTvrId.Name = "lblTvrId";
            this.lblTvrId.Size = new System.Drawing.Size(48, 15);
            this.lblTvrId.TabIndex = 4;
            this.lblTvrId.Text = "TVR ID:";
            // 
            // nudPayment
            // 
            this.nudPayment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudPayment.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudPayment.Location = new System.Drawing.Point(320, 106);
            this.nudPayment.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPayment.Name = "nudPayment";
            this.nudPayment.Size = new System.Drawing.Size(264, 23);
            this.nudPayment.TabIndex = 3;
            // 
            // nudFines
            // 
            this.nudFines.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudFines.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFines.Location = new System.Drawing.Point(16, 106);
            this.nudFines.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudFines.Name = "nudFines";
            this.nudFines.Size = new System.Drawing.Size(264, 23);
            this.nudFines.TabIndex = 2;
            // 
            // txtViolation
            // 
            this.txtViolation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtViolation.Location = new System.Drawing.Point(320, 34);
            this.txtViolation.Name = "txtViolation";
            this.txtViolation.Size = new System.Drawing.Size(264, 23);
            this.txtViolation.TabIndex = 1;
            // 
            // txtTvrId
            // 
            this.txtTvrId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTvrId.Location = new System.Drawing.Point(16, 34);
            this.txtTvrId.Name = "txtTvrId";
            this.txtTvrId.Size = new System.Drawing.Size(264, 23);
            this.txtTvrId.TabIndex = 0;
            // 
            // infoCard
            // 
            this.infoCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoCard.BackColor = System.Drawing.Color.White;
            this.infoCard.Controls.Add(this.lblDescription);
            this.infoCard.Location = new System.Drawing.Point(24, 24);
            this.infoCard.Name = "infoCard";
            this.infoCard.Padding = new System.Windows.Forms.Padding(12);
            this.infoCard.Size = new System.Drawing.Size(952, 60);
            this.infoCard.TabIndex = 2;
            // 
            // lblDescription
            // 
            this.lblDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.Black;
            this.lblDescription.Location = new System.Drawing.Point(12, 12);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(928, 36);
            this.lblDescription.TabIndex = 0;
            this.lblDescription.Text = "Owner pays violation fine at the issuing office (e.g., LTO regional office or LGU traffic desk). Receives Payment Receipt and Release Order/Clearance.";
            // 
            // dgvSettlements
            // 
            this.dgvSettlements.AllowUserToAddRows = false;
            this.dgvSettlements.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSettlements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSettlements.BackgroundColor = System.Drawing.Color.White;
            this.dgvSettlements.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSettlements.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSettlements.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSettlements.ColumnHeadersHeight = 36;
            this.dgvSettlements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSettlements.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSettlements.EnableHeadersVisualStyles = false;
            this.dgvSettlements.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(236)))), ((int)(((byte)(241)))));
            this.dgvSettlements.Location = new System.Drawing.Point(24, 340);
            this.dgvSettlements.Name = "dgvSettlements";
            this.dgvSettlements.ReadOnly = true;
            this.dgvSettlements.RowHeadersVisible = false;
            this.dgvSettlements.RowTemplate.Height = 28;
            this.dgvSettlements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSettlements.Size = new System.Drawing.Size(952, 260);
            this.dgvSettlements.TabIndex = 1;
            // 
            // SettlementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "SettlementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settlement of Fines";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.previewCard.ResumeLayout(false);
            this.previewCard.PerformLayout();
            this.formCard.ResumeLayout(false);
            this.formCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFines)).EndInit();
            this.infoCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSettlements)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblEntityTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel infoCard;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel formCard;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label lblFines;
        private System.Windows.Forms.Label lblViolation;
        private System.Windows.Forms.Label lblTvrId;
        private System.Windows.Forms.NumericUpDown nudPayment;
        private System.Windows.Forms.NumericUpDown nudFines;
        private System.Windows.Forms.TextBox txtViolation;
        private System.Windows.Forms.TextBox txtTvrId;
        private System.Windows.Forms.Button btnProcessPayment;
        private System.Windows.Forms.Panel previewCard;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.RichTextBox rtbReceiptPreview;
        private System.Windows.Forms.DataGridView dgvSettlements;
        private System.Windows.Forms.Label lblSummary;
    }
}
