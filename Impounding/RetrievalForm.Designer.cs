// RetrievalForm.Designer.cs
// Designer code for Retrieval at Impound Yard form.
// Modernized UI: header, info card, form card with actions, preview card, modern grid, and summary label.

namespace Impounding
{
    partial class RetrievalForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RetrievalForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblEntityTitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblSummary = new System.Windows.Forms.Label();
            this.previewCard = new System.Windows.Forms.Panel();
            this.lblPreviewTitle = new System.Windows.Forms.Label();
            this.rtbReleasePreview = new System.Windows.Forms.RichTextBox();
            this.formCard = new System.Windows.Forms.Panel();
            this.btnSignInventory = new System.Windows.Forms.Button();
            this.lblTotalFee = new System.Windows.Forms.Label();
            this.lblStorageFee = new System.Windows.Forms.Label();
            this.lblTowingFee = new System.Windows.Forms.Label();
            this.btnCalculateFees = new System.Windows.Forms.Button();
            this.lblUploadedDocuments = new System.Windows.Forms.Label();
            this.btnUploadSPA = new System.Windows.Forms.Button();
            this.btnUploadORCR = new System.Windows.Forms.Button();
            this.btnUploadID = new System.Windows.Forms.Button();
            this.btnUploadReleaseOrder = new System.Windows.Forms.Button();
            this.lblFixes = new System.Windows.Forms.Label();
            this.lblTowDate = new System.Windows.Forms.Label();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.lblPlate = new System.Windows.Forms.Label();
            this.lblReleaseOrder = new System.Windows.Forms.Label();
            this.cbDefects = new System.Windows.Forms.CheckBox();
            this.txtFixes = new System.Windows.Forms.TextBox();
            this.txtTowDate = new System.Windows.Forms.TextBox();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.txtReleaseOrder = new System.Windows.Forms.TextBox();
            this.infoCard = new System.Windows.Forms.Panel();
            this.lblDocumentRequirements = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.dgvRetrievals = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.previewCard.SuspendLayout();
            this.formCard.SuspendLayout();
            this.infoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRetrievals)).BeginInit();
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
            this.lblEntityTitle.Size = new System.Drawing.Size(283, 30);
            this.lblEntityTitle.TabIndex = 0;
            this.lblEntityTitle.Text = "Retrieval at Impound Yard";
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
            this.panelContent.Controls.Add(this.dgvRetrievals);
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
            this.previewCard.Controls.Add(this.rtbReleasePreview);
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
            this.lblPreviewTitle.Size = new System.Drawing.Size(89, 19);
            this.lblPreviewTitle.TabIndex = 1;
            this.lblPreviewTitle.Text = "Release Slip";
            // 
            // rtbReleasePreview
            // 
            this.rtbReleasePreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbReleasePreview.BackColor = System.Drawing.Color.White;
            this.rtbReleasePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbReleasePreview.Location = new System.Drawing.Point(16, 40);
            this.rtbReleasePreview.Name = "rtbReleasePreview";
            this.rtbReleasePreview.ReadOnly = true;
            this.rtbReleasePreview.Size = new System.Drawing.Size(292, 164);
            this.rtbReleasePreview.TabIndex = 0;
            this.rtbReleasePreview.Text = "";
            // 
            // formCard
            // 
            this.formCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.formCard.BackColor = System.Drawing.Color.White;
            this.formCard.Controls.Add(this.btnSignInventory);
            this.formCard.Controls.Add(this.lblTotalFee);
            this.formCard.Controls.Add(this.lblStorageFee);
            this.formCard.Controls.Add(this.lblTowingFee);
            this.formCard.Controls.Add(this.btnCalculateFees);
            this.formCard.Controls.Add(this.lblUploadedDocuments);
            this.formCard.Controls.Add(this.btnUploadSPA);
            this.formCard.Controls.Add(this.btnUploadORCR);
            this.formCard.Controls.Add(this.btnUploadID);
            this.formCard.Controls.Add(this.btnUploadReleaseOrder);
            this.formCard.Controls.Add(this.lblFixes);
            this.formCard.Controls.Add(this.lblTowDate);
            this.formCard.Controls.Add(this.lblVehicleType);
            this.formCard.Controls.Add(this.lblPlate);
            this.formCard.Controls.Add(this.lblReleaseOrder);
            this.formCard.Controls.Add(this.cbDefects);
            this.formCard.Controls.Add(this.txtFixes);
            this.formCard.Controls.Add(this.txtTowDate);
            this.formCard.Controls.Add(this.cmbVehicleType);
            this.formCard.Controls.Add(this.txtPlate);
            this.formCard.Controls.Add(this.txtReleaseOrder);
            this.formCard.Location = new System.Drawing.Point(24, 100);
            this.formCard.Name = "formCard";
            this.formCard.Padding = new System.Windows.Forms.Padding(12);
            this.formCard.Size = new System.Drawing.Size(612, 280);
            this.formCard.TabIndex = 3;
            // 
            // btnSignInventory
            // 
            this.btnSignInventory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSignInventory.BackColor = System.Drawing.Color.SeaGreen;
            this.btnSignInventory.FlatAppearance.BorderSize = 0;
            this.btnSignInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignInventory.ForeColor = System.Drawing.Color.White;
            this.btnSignInventory.Location = new System.Drawing.Point(172, 244);
            this.btnSignInventory.Name = "btnSignInventory";
            this.btnSignInventory.Size = new System.Drawing.Size(180, 32);
            this.btnSignInventory.TabIndex = 21;
            this.btnSignInventory.Text = "Sign Inventory & Release";
            this.btnSignInventory.UseVisualStyleBackColor = false;
            // 
            // lblTotalFee
            // 
            this.lblTotalFee.AutoSize = true;
            this.lblTotalFee.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalFee.ForeColor = System.Drawing.Color.Red;
            this.lblTotalFee.Location = new System.Drawing.Point(221, 203);
            this.lblTotalFee.Name = "lblTotalFee";
            this.lblTotalFee.Size = new System.Drawing.Size(67, 19);
            this.lblTotalFee.TabIndex = 20;
            this.lblTotalFee.Text = "Total: ₱0";
            // 
            // lblStorageFee
            // 
            this.lblStorageFee.AutoSize = true;
            this.lblStorageFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStorageFee.Location = new System.Drawing.Point(12, 206);
            this.lblStorageFee.Name = "lblStorageFee";
            this.lblStorageFee.Size = new System.Drawing.Size(66, 15);
            this.lblStorageFee.TabIndex = 19;
            this.lblStorageFee.Text = "Storage: ₱0";
            // 
            // lblTowingFee
            // 
            this.lblTowingFee.AutoSize = true;
            this.lblTowingFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTowingFee.Location = new System.Drawing.Point(95, 205);
            this.lblTowingFee.Name = "lblTowingFee";
            this.lblTowingFee.Size = new System.Drawing.Size(65, 15);
            this.lblTowingFee.TabIndex = 18;
            this.lblTowingFee.Text = "Towing: ₱0";
            // 
            // btnCalculateFees
            // 
            this.btnCalculateFees.BackColor = System.Drawing.Color.Navy;
            this.btnCalculateFees.FlatAppearance.BorderSize = 0;
            this.btnCalculateFees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateFees.ForeColor = System.Drawing.Color.White;
            this.btnCalculateFees.Location = new System.Drawing.Point(16, 244);
            this.btnCalculateFees.Name = "btnCalculateFees";
            this.btnCalculateFees.Size = new System.Drawing.Size(140, 32);
            this.btnCalculateFees.TabIndex = 17;
            this.btnCalculateFees.Text = "Calculate Fees";
            this.btnCalculateFees.UseVisualStyleBackColor = false;
            // 
            // lblUploadedDocuments
            // 
            this.lblUploadedDocuments.AutoSize = true;
            this.lblUploadedDocuments.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUploadedDocuments.Location = new System.Drawing.Point(16, 108);
            this.lblUploadedDocuments.Name = "lblUploadedDocuments";
            this.lblUploadedDocuments.Size = new System.Drawing.Size(64, 15);
            this.lblUploadedDocuments.TabIndex = 16;
            this.lblUploadedDocuments.Text = "Uploaded: ";
            // 
            // btnUploadSPA
            // 
            this.btnUploadSPA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.btnUploadSPA.FlatAppearance.BorderSize = 0;
            this.btnUploadSPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadSPA.ForeColor = System.Drawing.Color.Black;
            this.btnUploadSPA.Location = new System.Drawing.Point(458, 146);
            this.btnUploadSPA.Name = "btnUploadSPA";
            this.btnUploadSPA.Size = new System.Drawing.Size(130, 26);
            this.btnUploadSPA.TabIndex = 15;
            this.btnUploadSPA.Text = "Upload SPA";
            this.btnUploadSPA.UseVisualStyleBackColor = false;
            // 
            // btnUploadORCR
            // 
            this.btnUploadORCR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.btnUploadORCR.FlatAppearance.BorderSize = 0;
            this.btnUploadORCR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadORCR.ForeColor = System.Drawing.Color.Black;
            this.btnUploadORCR.Location = new System.Drawing.Point(310, 146);
            this.btnUploadORCR.Name = "btnUploadORCR";
            this.btnUploadORCR.Size = new System.Drawing.Size(130, 26);
            this.btnUploadORCR.TabIndex = 14;
            this.btnUploadORCR.Text = "Upload OR/CR";
            this.btnUploadORCR.UseVisualStyleBackColor = false;
            // 
            // btnUploadID
            // 
            this.btnUploadID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.btnUploadID.FlatAppearance.BorderSize = 0;
            this.btnUploadID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadID.ForeColor = System.Drawing.Color.Black;
            this.btnUploadID.Location = new System.Drawing.Point(162, 146);
            this.btnUploadID.Name = "btnUploadID";
            this.btnUploadID.Size = new System.Drawing.Size(130, 26);
            this.btnUploadID.TabIndex = 13;
            this.btnUploadID.Text = "Upload ID";
            this.btnUploadID.UseVisualStyleBackColor = false;
            // 
            // btnUploadReleaseOrder
            // 
            this.btnUploadReleaseOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.btnUploadReleaseOrder.FlatAppearance.BorderSize = 0;
            this.btnUploadReleaseOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadReleaseOrder.ForeColor = System.Drawing.Color.Black;
            this.btnUploadReleaseOrder.Location = new System.Drawing.Point(16, 146);
            this.btnUploadReleaseOrder.Name = "btnUploadReleaseOrder";
            this.btnUploadReleaseOrder.Size = new System.Drawing.Size(130, 26);
            this.btnUploadReleaseOrder.TabIndex = 12;
            this.btnUploadReleaseOrder.Text = "Upload Release Order";
            this.btnUploadReleaseOrder.UseVisualStyleBackColor = false;
            // 
            // lblFixes
            // 
            this.lblFixes.AutoSize = true;
            this.lblFixes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFixes.Location = new System.Drawing.Point(200, 88);
            this.lblFixes.Name = "lblFixes";
            this.lblFixes.Size = new System.Drawing.Size(35, 15);
            this.lblFixes.TabIndex = 11;
            this.lblFixes.Text = "Fixes:";
            // 
            // lblTowDate
            // 
            this.lblTowDate.AutoSize = true;
            this.lblTowDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTowDate.Location = new System.Drawing.Point(320, 16);
            this.lblTowDate.Name = "lblTowDate";
            this.lblTowDate.Size = new System.Drawing.Size(59, 15);
            this.lblTowDate.TabIndex = 10;
            this.lblTowDate.Text = "Tow Date:";
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.AutoSize = true;
            this.lblVehicleType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicleType.Location = new System.Drawing.Point(16, 16);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(75, 15);
            this.lblVehicleType.TabIndex = 9;
            this.lblVehicleType.Text = "Vehicle Type:";
            // 
            // lblPlate
            // 
            this.lblPlate.AutoSize = true;
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlate.Location = new System.Drawing.Point(320, 52);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(76, 15);
            this.lblPlate.TabIndex = 8;
            this.lblPlate.Text = "Vehicle Plate:";
            // 
            // lblReleaseOrder
            // 
            this.lblReleaseOrder.AutoSize = true;
            this.lblReleaseOrder.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReleaseOrder.Location = new System.Drawing.Point(16, 52);
            this.lblReleaseOrder.Name = "lblReleaseOrder";
            this.lblReleaseOrder.Size = new System.Drawing.Size(82, 15);
            this.lblReleaseOrder.TabIndex = 7;
            this.lblReleaseOrder.Text = "Release Order:";
            // 
            // cbDefects
            // 
            this.cbDefects.AutoSize = true;
            this.cbDefects.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbDefects.Location = new System.Drawing.Point(16, 88);
            this.cbDefects.Name = "cbDefects";
            this.cbDefects.Size = new System.Drawing.Size(177, 19);
            this.cbDefects.TabIndex = 6;
            this.cbDefects.Text = "Defects Found - Fix Required";
            this.cbDefects.UseVisualStyleBackColor = true;
            // 
            // txtFixes
            // 
            this.txtFixes.Enabled = false;
            this.txtFixes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFixes.Location = new System.Drawing.Point(248, 86);
            this.txtFixes.Name = "txtFixes";
            this.txtFixes.Size = new System.Drawing.Size(336, 23);
            this.txtFixes.TabIndex = 5;
            // 
            // txtTowDate
            // 
            this.txtTowDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTowDate.Location = new System.Drawing.Point(392, 14);
            this.txtTowDate.Name = "txtTowDate";
            this.txtTowDate.Size = new System.Drawing.Size(192, 23);
            this.txtTowDate.TabIndex = 4;
            // 
            // cmbVehicleType
            // 
            this.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbVehicleType.FormattingEnabled = true;
            this.cmbVehicleType.Items.AddRange(new object[] {
            "Light",
            "Medium",
            "Heavy"});
            this.cmbVehicleType.Location = new System.Drawing.Point(104, 14);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(184, 23);
            this.cmbVehicleType.TabIndex = 3;
            // 
            // txtPlate
            // 
            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPlate.Location = new System.Drawing.Point(392, 50);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(192, 23);
            this.txtPlate.TabIndex = 2;
            // 
            // txtReleaseOrder
            // 
            this.txtReleaseOrder.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtReleaseOrder.Location = new System.Drawing.Point(104, 50);
            this.txtReleaseOrder.Name = "txtReleaseOrder";
            this.txtReleaseOrder.Size = new System.Drawing.Size(184, 23);
            this.txtReleaseOrder.TabIndex = 1;
            // 
            // infoCard
            // 
            this.infoCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoCard.BackColor = System.Drawing.Color.White;
            this.infoCard.Controls.Add(this.lblDocumentRequirements);
            this.infoCard.Controls.Add(this.lblDescription);
            this.infoCard.Location = new System.Drawing.Point(24, 24);
            this.infoCard.Name = "infoCard";
            this.infoCard.Padding = new System.Windows.Forms.Padding(12);
            this.infoCard.Size = new System.Drawing.Size(952, 60);
            this.infoCard.TabIndex = 2;
            // 
            // lblDocumentRequirements
            // 
            this.lblDocumentRequirements.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblDocumentRequirements.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDocumentRequirements.Location = new System.Drawing.Point(548, 12);
            this.lblDocumentRequirements.Name = "lblDocumentRequirements";
            this.lblDocumentRequirements.Size = new System.Drawing.Size(392, 36);
            this.lblDocumentRequirements.TabIndex = 1;
            this.lblDocumentRequirements.Text = resources.GetString("lblDocumentRequirements.Text");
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
            this.lblDescription.Text = resources.GetString("lblDescription.Text");
            // 
            // dgvRetrievals
            // 
            this.dgvRetrievals.AllowUserToAddRows = false;
            this.dgvRetrievals.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRetrievals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRetrievals.BackgroundColor = System.Drawing.Color.White;
            this.dgvRetrievals.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRetrievals.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRetrievals.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRetrievals.ColumnHeadersHeight = 36;
            this.dgvRetrievals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRetrievals.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRetrievals.EnableHeadersVisualStyles = false;
            this.dgvRetrievals.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(236)))), ((int)(((byte)(241)))));
            this.dgvRetrievals.Location = new System.Drawing.Point(24, 382);
            this.dgvRetrievals.Name = "dgvRetrievals";
            this.dgvRetrievals.ReadOnly = true;
            this.dgvRetrievals.RowHeadersVisible = false;
            this.dgvRetrievals.RowTemplate.Height = 28;
            this.dgvRetrievals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRetrievals.Size = new System.Drawing.Size(952, 218);
            this.dgvRetrievals.TabIndex = 1;
            // 
            // RetrievalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "RetrievalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Retrieval at Impound Yard";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.previewCard.ResumeLayout(false);
            this.previewCard.PerformLayout();
            this.formCard.ResumeLayout(false);
            this.formCard.PerformLayout();
            this.infoCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRetrievals)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblEntityTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel infoCard;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDocumentRequirements;
        private System.Windows.Forms.Panel formCard;
        private System.Windows.Forms.Label lblReleaseOrder;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.Label lblVehicleType;
        private System.Windows.Forms.Label lblTowDate;
        private System.Windows.Forms.Label lblFixes;
        private System.Windows.Forms.TextBox txtReleaseOrder;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.ComboBox cmbVehicleType;
        private System.Windows.Forms.TextBox txtTowDate;
        private System.Windows.Forms.CheckBox cbDefects;
        private System.Windows.Forms.TextBox txtFixes;
        private System.Windows.Forms.Button btnUploadReleaseOrder;
        private System.Windows.Forms.Button btnUploadID;
        private System.Windows.Forms.Button btnUploadORCR;
        private System.Windows.Forms.Button btnUploadSPA;
        private System.Windows.Forms.Label lblUploadedDocuments;
        private System.Windows.Forms.Button btnCalculateFees;
        private System.Windows.Forms.Label lblTowingFee;
        private System.Windows.Forms.Label lblStorageFee;
        private System.Windows.Forms.Label lblTotalFee;
        private System.Windows.Forms.Button btnSignInventory;
        private System.Windows.Forms.Panel previewCard;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.RichTextBox rtbReleasePreview;
        private System.Windows.Forms.DataGridView dgvRetrievals;
        private System.Windows.Forms.Label lblSummary;
    }
}
