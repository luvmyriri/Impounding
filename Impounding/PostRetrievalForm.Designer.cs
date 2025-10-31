// PostRetrievalForm.Designer.cs
// Designer for Post-Retrieval Compliance and Appeals form.
// Inputs: TVR ID, Fixes TextBox, Compliant Checkbox, Deadline DateTimePicker; Appeal Checkbox/Reason; preview RichTextBox.

namespace Impounding
{
    partial class PostRetrievalForm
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
            this.rtbAppealPreview = new System.Windows.Forms.RichTextBox();
            this.filterCard = new System.Windows.Forms.Panel();
            this.btnUpdateCompliance = new System.Windows.Forms.Button();
            this.lblAppealReason = new System.Windows.Forms.Label();
            this.txtAppealReason = new System.Windows.Forms.TextBox();
            this.cbAppeal = new System.Windows.Forms.CheckBox();
            this.lblDeadline = new System.Windows.Forms.Label();
            this.dtpDeadline = new System.Windows.Forms.DateTimePicker();
            this.cbCompliant = new System.Windows.Forms.CheckBox();
            this.lblFixes = new System.Windows.Forms.Label();
            this.txtFixes = new System.Windows.Forms.TextBox();
            this.lblTvrId = new System.Windows.Forms.Label();
            this.txtTvrId = new System.Windows.Forms.TextBox();
            this.infoCard = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.dgvCompliances = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.previewCard.SuspendLayout();
            this.filterCard.SuspendLayout();
            this.infoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompliances)).BeginInit();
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
            this.lblEntityTitle.Size = new System.Drawing.Size(250, 30);
            this.lblEntityTitle.TabIndex = 0;
            this.lblEntityTitle.Text = "Post-Retrieval Compliance";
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
            this.panelContent.Controls.Add(this.filterCard);
            this.panelContent.Controls.Add(this.infoCard);
            this.panelContent.Controls.Add(this.dgvCompliances);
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
            this.previewCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right))));
            this.previewCard.BackColor = System.Drawing.Color.White;
            this.previewCard.Controls.Add(this.lblPreviewTitle);
            this.previewCard.Controls.Add(this.rtbAppealPreview);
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
            this.lblPreviewTitle.Size = new System.Drawing.Size(128, 19);
            this.lblPreviewTitle.TabIndex = 1;
            this.lblPreviewTitle.Text = "Appeal/Receipt";
            // 
            // rtbAppealPreview
            // 
            this.rtbAppealPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbAppealPreview.BackColor = System.Drawing.Color.White;
            this.rtbAppealPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbAppealPreview.Location = new System.Drawing.Point(16, 40);
            this.rtbAppealPreview.Name = "rtbAppealPreview";
            this.rtbAppealPreview.ReadOnly = true;
            this.rtbAppealPreview.Size = new System.Drawing.Size(292, 164);
            this.rtbAppealPreview.TabIndex = 0;
            this.rtbAppealPreview.Text = "";
            // 
            // filterCard
            // 
            this.filterCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.filterCard.BackColor = System.Drawing.Color.White;
            this.filterCard.Controls.Add(this.btnUpdateCompliance);
            this.filterCard.Controls.Add(this.lblAppealReason);
            this.filterCard.Controls.Add(this.txtAppealReason);
            this.filterCard.Controls.Add(this.cbAppeal);
            this.filterCard.Controls.Add(this.lblDeadline);
            this.filterCard.Controls.Add(this.dtpDeadline);
            this.filterCard.Controls.Add(this.cbCompliant);
            this.filterCard.Controls.Add(this.lblFixes);
            this.filterCard.Controls.Add(this.txtFixes);
            this.filterCard.Controls.Add(this.lblTvrId);
            this.filterCard.Controls.Add(this.txtTvrId);
            this.filterCard.Location = new System.Drawing.Point(24, 100);
            this.filterCard.Name = "filterCard";
            this.filterCard.Padding = new System.Windows.Forms.Padding(12);
            this.filterCard.Size = new System.Drawing.Size(612, 220);
            this.filterCard.TabIndex = 3;
            // 
            // btnUpdateCompliance
            // 
            this.btnUpdateCompliance.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnUpdateCompliance.BackColor = System.Drawing.Color.Navy;
            this.btnUpdateCompliance.FlatAppearance.BorderSize = 0;
            this.btnUpdateCompliance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateCompliance.ForeColor = System.Drawing.Color.White;
            this.btnUpdateCompliance.Location = new System.Drawing.Point(16, 172);
            this.btnUpdateCompliance.Name = "btnUpdateCompliance";
            this.btnUpdateCompliance.Size = new System.Drawing.Size(170, 32);
            this.btnUpdateCompliance.TabIndex = 10;
            this.btnUpdateCompliance.Text = "Update Compliance";
            this.btnUpdateCompliance.UseVisualStyleBackColor = false;
            // 
            // lblAppealReason
            // 
            this.lblAppealReason.AutoSize = true;
            this.lblAppealReason.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAppealReason.Location = new System.Drawing.Point(320, 88);
            this.lblAppealReason.Name = "lblAppealReason";
            this.lblAppealReason.Size = new System.Drawing.Size(90, 15);
            this.lblAppealReason.TabIndex = 9;
            this.lblAppealReason.Text = "Appeal Reason:";
            // 
            // txtAppealReason
            // 
            this.txtAppealReason.Enabled = false;
            this.txtAppealReason.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAppealReason.Location = new System.Drawing.Point(320, 106);
            this.txtAppealReason.Name = "txtAppealReason";
            this.txtAppealReason.Size = new System.Drawing.Size(264, 23);
            this.txtAppealReason.TabIndex = 8;
            // 
            // cbAppeal
            // 
            this.cbAppeal.AutoSize = true;
            this.cbAppeal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbAppeal.Location = new System.Drawing.Point(320, 56);
            this.cbAppeal.Name = "cbAppeal";
            this.cbAppeal.Size = new System.Drawing.Size(183, 19);
            this.cbAppeal.TabIndex = 7;
            this.cbAppeal.Text = "File Appeal (within 15 days)";
            this.cbAppeal.UseVisualStyleBackColor = true;
            // 
            // lblDeadline
            // 
            this.lblDeadline.AutoSize = true;
            this.lblDeadline.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeadline.Location = new System.Drawing.Point(16, 124);
            this.lblDeadline.Name = "lblDeadline";
            this.lblDeadline.Size = new System.Drawing.Size(57, 15);
            this.lblDeadline.TabIndex = 6;
            this.lblDeadline.Text = "Deadline:";
            // 
            // dtpDeadline
            // 
            this.dtpDeadline.CalendarFont = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDeadline.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDeadline.Location = new System.Drawing.Point(16, 142);
            this.dtpDeadline.Name = "dtpDeadline";
            this.dtpDeadline.Size = new System.Drawing.Size(264, 23);
            this.dtpDeadline.TabIndex = 5;
            // 
            // cbCompliant
            // 
            this.cbCompliant.AutoSize = true;
            this.cbCompliant.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbCompliant.Location = new System.Drawing.Point(16, 88);
            this.cbCompliant.Name = "cbCompliant";
            this.cbCompliant.Size = new System.Drawing.Size(83, 19);
            this.cbCompliant.TabIndex = 4;
            this.cbCompliant.Text = "Compliant";
            this.cbCompliant.UseVisualStyleBackColor = true;
            // 
            // lblFixes
            // 
            this.lblFixes.AutoSize = true;
            this.lblFixes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFixes.Location = new System.Drawing.Point(16, 52);
            this.lblFixes.Name = "lblFixes";
            this.lblFixes.Size = new System.Drawing.Size(36, 15);
            this.lblFixes.TabIndex = 3;
            this.lblFixes.Text = "Fixes:";
            // 
            // txtFixes
            // 
            this.txtFixes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFixes.Location = new System.Drawing.Point(16, 70);
            this.txtFixes.Name = "txtFixes";
            this.txtFixes.Size = new System.Drawing.Size(264, 23);
            this.txtFixes.TabIndex = 2;
            // 
            // lblTvrId
            // 
            this.lblTvrId.AutoSize = true;
            this.lblTvrId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTvrId.Location = new System.Drawing.Point(16, 16);
            this.lblTvrId.Name = "lblTvrId";
            this.lblTvrId.Size = new System.Drawing.Size(48, 15);
            this.lblTvrId.TabIndex = 1;
            this.lblTvrId.Text = "TVR ID:";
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
            this.lblDescription.Text = "Owner must comply with fixes (e.g., register vehicle) within deadlines to avoid re-impoundment. Appeals can be filed at LTO within 15 days.";
            // 
            // dgvCompliances
            // 
            this.dgvCompliances.AllowUserToAddRows = false;
            this.dgvCompliances.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCompliances.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCompliances.BackgroundColor = System.Drawing.Color.White;
            this.dgvCompliances.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCompliances.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCompliances.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCompliances.ColumnHeadersHeight = 36;
            this.dgvCompliances.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCompliances.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCompliances.EnableHeadersVisualStyles = false;
            this.dgvCompliances.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(236)))), ((int)(((byte)(241)))));
            this.dgvCompliances.Location = new System.Drawing.Point(24, 340);
            this.dgvCompliances.Name = "dgvCompliances";
            this.dgvCompliances.ReadOnly = true;
            this.dgvCompliances.RowHeadersVisible = false;
            this.dgvCompliances.RowTemplate.Height = 28;
            this.dgvCompliances.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompliances.Size = new System.Drawing.Size(952, 260);
            this.dgvCompliances.TabIndex = 1;
            // 
            // PostRetrievalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "PostRetrievalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Post-Retrieval Compliance";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.previewCard.ResumeLayout(false);
            this.previewCard.PerformLayout();
            this.filterCard.ResumeLayout(false);
            this.filterCard.PerformLayout();
            this.infoCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompliances)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblEntityTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel infoCard;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel filterCard;
        private System.Windows.Forms.Button btnUpdateCompliance;
        private System.Windows.Forms.Label lblAppealReason;
        private System.Windows.Forms.TextBox txtAppealReason;
        private System.Windows.Forms.CheckBox cbAppeal;
        private System.Windows.Forms.Label lblDeadline;
        private System.Windows.Forms.DateTimePicker dtpDeadline;
        private System.Windows.Forms.CheckBox cbCompliant;
        private System.Windows.Forms.Label lblFixes;
        private System.Windows.Forms.TextBox txtFixes;
        private System.Windows.Forms.Label lblTvrId;
        private System.Windows.Forms.TextBox txtTvrId;
        private System.Windows.Forms.Panel previewCard;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.RichTextBox rtbAppealPreview;
        private System.Windows.Forms.DataGridView dgvCompliances;
        private System.Windows.Forms.Label lblSummary;
    }
}
