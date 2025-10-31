// TowingToImpoundForm.Designer.cs
// Designer for Towing to Impound Yard form.
// Modernized UI: header, info card, form card with tow inputs, preview card, modern grid, and summary label.

using System.Drawing;
using System.Windows.Forms;

namespace Impounding
{
    partial class TowingToImpoundForm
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
            this.rtbTowPreview = new System.Windows.Forms.RichTextBox();
            this.formCard = new System.Windows.Forms.Panel();
            this.btnInitiateTow = new System.Windows.Forms.Button();
            this.lblTowingFee = new System.Windows.Forms.Label();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.lblPlate = new System.Windows.Forms.Label();
            this.lblTvrId = new System.Windows.Forms.Label();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.txtTvrId = new System.Windows.Forms.TextBox();
            this.infoCard = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.dgvTows = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.previewCard.SuspendLayout();
            this.formCard.SuspendLayout();
            this.infoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTows)).BeginInit();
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
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);
            // 
            // lblEntityTitle
            // 
            this.lblEntityTitle.AutoSize = true;
            this.lblEntityTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblEntityTitle.ForeColor = System.Drawing.Color.White;
            this.lblEntityTitle.Location = new System.Drawing.Point(12, 15);
            this.lblEntityTitle.Name = "lblEntityTitle";
            this.lblEntityTitle.Size = new System.Drawing.Size(268, 30);
            this.lblEntityTitle.TabIndex = 0;
            this.lblEntityTitle.Text = "Towing to Impound Yard";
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
            this.panelContent.Controls.Add(this.dgvTows);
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
            this.lblSummary.Size = new System.Drawing.Size(77, 15);
            this.lblSummary.TabIndex = 100;
            this.lblSummary.Text = "Total Items: 0";
            // 
            // previewCard
            // 
            this.previewCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.previewCard.BackColor = System.Drawing.Color.White;
            this.previewCard.Controls.Add(this.lblPreviewTitle);
            this.previewCard.Controls.Add(this.rtbTowPreview);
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
            this.lblPreviewTitle.Size = new System.Drawing.Size(65, 19);
            this.lblPreviewTitle.TabIndex = 1;
            this.lblPreviewTitle.Text = "Tow Slip";
            // 
            // rtbTowPreview
            // 
            this.rtbTowPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbTowPreview.BackColor = System.Drawing.Color.White;
            this.rtbTowPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbTowPreview.Location = new System.Drawing.Point(16, 40);
            this.rtbTowPreview.Name = "rtbTowPreview";
            this.rtbTowPreview.ReadOnly = true;
            this.rtbTowPreview.Size = new System.Drawing.Size(292, 164);
            this.rtbTowPreview.TabIndex = 0;
            this.rtbTowPreview.Text = "";
            // 
            // formCard
            // 
            this.formCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.formCard.BackColor = System.Drawing.Color.White;
            this.formCard.Controls.Add(this.btnInitiateTow);
            this.formCard.Controls.Add(this.lblTowingFee);
            this.formCard.Controls.Add(this.lblVehicleType);
            this.formCard.Controls.Add(this.lblPlate);
            this.formCard.Controls.Add(this.lblTvrId);
            this.formCard.Controls.Add(this.cmbVehicleType);
            this.formCard.Controls.Add(this.txtPlate);
            this.formCard.Controls.Add(this.txtTvrId);
            this.formCard.Location = new System.Drawing.Point(24, 100);
            this.formCard.Name = "formCard";
            this.formCard.Padding = new System.Windows.Forms.Padding(12);
            this.formCard.Size = new System.Drawing.Size(612, 220);
            this.formCard.TabIndex = 3;
            // 
            // btnInitiateTow
            // 
            this.btnInitiateTow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnInitiateTow.BackColor = System.Drawing.Color.Navy;
            this.btnInitiateTow.FlatAppearance.BorderSize = 0;
            this.btnInitiateTow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInitiateTow.ForeColor = System.Drawing.Color.White;
            this.btnInitiateTow.Location = new System.Drawing.Point(16, 172);
            this.btnInitiateTow.Name = "btnInitiateTow";
            this.btnInitiateTow.Size = new System.Drawing.Size(140, 32);
            this.btnInitiateTow.TabIndex = 10;
            this.btnInitiateTow.Text = "Initiate Tow";
            this.btnInitiateTow.UseVisualStyleBackColor = false;
            // 
            // lblTowingFee
            // 
            this.lblTowingFee.AutoSize = true;
            this.lblTowingFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTowingFee.ForeColor = System.Drawing.Color.Black;
            this.lblTowingFee.Location = new System.Drawing.Point(16, 144);
            this.lblTowingFee.Name = "lblTowingFee";
            this.lblTowingFee.Size = new System.Drawing.Size(149, 15);
            this.lblTowingFee.TabIndex = 9;
            this.lblTowingFee.Text = "Estimated Towing Fee: ₱0";
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.AutoSize = true;
            this.lblVehicleType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicleType.Location = new System.Drawing.Point(320, 16);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(75, 15);
            this.lblVehicleType.TabIndex = 8;
            this.lblVehicleType.Text = "Vehicle Type:";
            // 
            // lblPlate
            // 
            this.lblPlate.AutoSize = true;
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlate.Location = new System.Drawing.Point(16, 52);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(76, 15);
            this.lblPlate.TabIndex = 7;
            this.lblPlate.Text = "Vehicle Plate:";
            // 
            // lblTvrId
            // 
            this.lblTvrId.AutoSize = true;
            this.lblTvrId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTvrId.Location = new System.Drawing.Point(16, 16);
            this.lblTvrId.Name = "lblTvrId";
            this.lblTvrId.Size = new System.Drawing.Size(45, 15);
            this.lblTvrId.TabIndex = 6;
            this.lblTvrId.Text = "TVR ID:";
            // 
            // cmbVehicleType
            // 
            this.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbVehicleType.FormattingEnabled = true;
            this.cmbVehicleType.Items.AddRange(new object[] {
            "Light Vehicle (Car/Motorcycle)",
            "Medium Vehicle (Jeep/Van)",
            "Heavy Vehicle (Truck/Bus)"});
            this.cmbVehicleType.Location = new System.Drawing.Point(400, 14);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(192, 23);
            this.cmbVehicleType.TabIndex = 5;
            // 
            // txtPlate
            // 
            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPlate.Location = new System.Drawing.Point(104, 50);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(224, 23);
            this.txtPlate.TabIndex = 4;
            // 
            // txtTvrId
            // 
            this.txtTvrId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTvrId.Location = new System.Drawing.Point(104, 14);
            this.txtTvrId.Name = "txtTvrId";
            this.txtTvrId.Size = new System.Drawing.Size(224, 23);
            this.txtTvrId.TabIndex = 3;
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
            this.lblDescription.Text = "For impoundable offenses, vehicle is towed to an LTO-designated yard (or MMDA/LGU" +
    " facility). Towing fee applies immediately. Owner receives copy of tow slip with" +
    " yard location.";
            // 
            // dgvTows
            // 
            this.dgvTows.AllowUserToAddRows = false;
            this.dgvTows.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTows.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTows.BackgroundColor = System.Drawing.Color.White;
            this.dgvTows.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTows.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTows.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTows.ColumnHeadersHeight = 36;
            this.dgvTows.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTows.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTows.EnableHeadersVisualStyles = false;
            this.dgvTows.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(236)))), ((int)(((byte)(241)))));
            this.dgvTows.Location = new System.Drawing.Point(24, 340);
            this.dgvTows.Name = "dgvTows";
            this.dgvTows.ReadOnly = true;
            this.dgvTows.RowHeadersVisible = false;
            this.dgvTows.RowTemplate.Height = 28;
            this.dgvTows.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTows.Size = new System.Drawing.Size(952, 260);
            this.dgvTows.TabIndex = 1;
            // 
            // TowingToImpoundForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "TowingToImpoundForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Towing to Impound Yard";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.previewCard.ResumeLayout(false);
            this.previewCard.PerformLayout();
            this.formCard.ResumeLayout(false);
            this.formCard.PerformLayout();
            this.infoCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTows)).EndInit();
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
        private System.Windows.Forms.Label lblTowingFee;
        private System.Windows.Forms.Label lblVehicleType;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.Label lblTvrId;
        private System.Windows.Forms.ComboBox cmbVehicleType;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.TextBox txtTvrId;
        private System.Windows.Forms.Button btnInitiateTow;
        private System.Windows.Forms.Panel previewCard;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.RichTextBox rtbTowPreview;
        private System.Windows.Forms.DataGridView dgvTows;
        private System.Windows.Forms.Label lblSummary;
    }
}
