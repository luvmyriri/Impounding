// ViolationDetectionForm.Designer.cs
// Designer for Violation Detection and Ticketing form.
// Includes ComboBoxes (added in code), grid, buttons.

using System.Drawing;
using System.Windows.Forms;

namespace Impounding
{
    partial class ViolationDetectionForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblEntityTitle;
        private Button btnBack;
        private Panel panelContent;
        private DataGridView dgvTvrs;
        private Label lblDescription;
        private Button btnIssueTVR;
        private Button btnImmobilize;
        private Button btnTowVehicle;
        // Violation inputs
        private Label lblEnforcer; private ComboBox cmbEnforcer;
        private Label lblViolation; private ComboBox cmbViolation;
        private Label lblDriverName; private TextBox txtDriverName;
        private Label lblPlateNumber; private TextBox txtPlateNumber;
        private Label lblLicenseNumber; private TextBox txtLicenseNumber;
        private Label lblViolationLocation; private ComboBox cmbViolationLocation;
        // Owner group
        private GroupBox grpOwner;
        private Label lblOwnerName; private TextBox txtOwnerName;
        private Label lblOwnerStreet; private TextBox txtOwnerStreet;
        private Label lblOwnerCity; private TextBox txtOwnerCity;
        private Label lblOwnerContact; private TextBox txtOwnerContact;
        private Label lblOwnerEmail; private TextBox txtOwnerEmail;
        private Label lblOwnerIDType; private ComboBox cmbOwnerIDType;
        private Label lblOwnerIDNumber; private TextBox txtOwnerIDNumber;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblEntityTitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblSummary = new System.Windows.Forms.Label();
            this.dgvTvrs = new System.Windows.Forms.DataGridView();
            this.lblDescription = new System.Windows.Forms.Label();
            this.btnImmobilize = new System.Windows.Forms.Button();
            this.btnTowVehicle = new System.Windows.Forms.Button();
            this.btnIssueTVR = new System.Windows.Forms.Button();
            this.lblEnforcer = new System.Windows.Forms.Label();
            this.cmbEnforcer = new System.Windows.Forms.ComboBox();
            this.lblViolation = new System.Windows.Forms.Label();
            this.cmbViolation = new System.Windows.Forms.ComboBox();
            this.lblDriverName = new System.Windows.Forms.Label();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.lblPlateNumber = new System.Windows.Forms.Label();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.lblLicenseNumber = new System.Windows.Forms.Label();
            this.txtLicenseNumber = new System.Windows.Forms.TextBox();
            this.grpOwner = new System.Windows.Forms.GroupBox();
            this.lblOwnerName = new System.Windows.Forms.Label();
            this.txtOwnerName = new System.Windows.Forms.TextBox();
            this.lblOwnerStreet = new System.Windows.Forms.Label();
            this.txtOwnerStreet = new System.Windows.Forms.TextBox();
            this.lblOwnerCity = new System.Windows.Forms.Label();
            this.txtOwnerCity = new System.Windows.Forms.TextBox();
            this.lblOwnerContact = new System.Windows.Forms.Label();
            this.txtOwnerContact = new System.Windows.Forms.TextBox();
            this.lblOwnerEmail = new System.Windows.Forms.Label();
            this.txtOwnerEmail = new System.Windows.Forms.TextBox();
            this.lblOwnerIDType = new System.Windows.Forms.Label();
            this.cmbOwnerIDType = new System.Windows.Forms.ComboBox();
            this.lblOwnerIDNumber = new System.Windows.Forms.Label();
            this.txtOwnerIDNumber = new System.Windows.Forms.TextBox();
            this.lblViolationLocation = new System.Windows.Forms.Label();
            this.cmbViolationLocation = new System.Windows.Forms.ComboBox();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTvrs)).BeginInit();
            this.grpOwner.SuspendLayout();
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
            this.lblEntityTitle.Size = new System.Drawing.Size(321, 30);
            this.lblEntityTitle.TabIndex = 0;
            this.lblEntityTitle.Text = "Violation Detection & Ticketing";
            this.lblEntityTitle.Click += new System.EventHandler(this.lblEntityTitle_Click);
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.Navy;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(850, 15);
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
            this.panelContent.Controls.Add(this.dgvTvrs);
            this.panelContent.Controls.Add(this.lblDescription);
            this.panelContent.Controls.Add(this.btnImmobilize);
            this.panelContent.Controls.Add(this.btnTowVehicle);
            this.panelContent.Controls.Add(this.btnIssueTVR);
            this.panelContent.Controls.Add(this.lblEnforcer);
            this.panelContent.Controls.Add(this.cmbEnforcer);
            this.panelContent.Controls.Add(this.lblViolation);
            this.panelContent.Controls.Add(this.cmbViolation);
            this.panelContent.Controls.Add(this.lblDriverName);
            this.panelContent.Controls.Add(this.txtDriverName);
            this.panelContent.Controls.Add(this.lblPlateNumber);
            this.panelContent.Controls.Add(this.txtPlateNumber);
            this.panelContent.Controls.Add(this.lblLicenseNumber);
            this.panelContent.Controls.Add(this.txtLicenseNumber);
            this.panelContent.Controls.Add(this.grpOwner);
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
            // dgvTvrs
            // 
            this.dgvTvrs.AllowUserToAddRows = false;
            this.dgvTvrs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTvrs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTvrs.BackgroundColor = System.Drawing.Color.White;
            this.dgvTvrs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTvrs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTvrs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTvrs.ColumnHeadersHeight = 36;
            this.dgvTvrs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTvrs.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTvrs.EnableHeadersVisualStyles = false;
            this.dgvTvrs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(236)))), ((int)(((byte)(241)))));
            this.dgvTvrs.Location = new System.Drawing.Point(24, 360);
            this.dgvTvrs.Name = "dgvTvrs";
            this.dgvTvrs.ReadOnly = true;
            this.dgvTvrs.RowHeadersVisible = false;
            this.dgvTvrs.RowTemplate.Height = 28;
            this.dgvTvrs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTvrs.Size = new System.Drawing.Size(952, 260);
            this.dgvTvrs.TabIndex = 5;
            // 
            // lblDescription
            // 
            this.lblDescription.BackColor = System.Drawing.Color.White;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.Black;
            this.lblDescription.Location = new System.Drawing.Point(24, 24);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Padding = new System.Windows.Forms.Padding(12);
            this.lblDescription.Size = new System.Drawing.Size(952, 60);
            this.lblDescription.TabIndex = 0;
            this.lblDescription.Text = "Enforcer observes violation (e.g., unregistered vehicle). Issues TVR with details" +
    ", fine, and impound notice. Immobilize if needed.";
            // 
            // btnImmobilize
            // 
            this.btnImmobilize.BackColor = System.Drawing.Color.Navy;
            this.btnImmobilize.FlatAppearance.BorderSize = 0;
            this.btnImmobilize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImmobilize.ForeColor = System.Drawing.Color.White;
            this.btnImmobilize.Location = new System.Drawing.Point(186, 268);
            this.btnImmobilize.Name = "btnImmobilize";
            this.btnImmobilize.Size = new System.Drawing.Size(150, 30);
            this.btnImmobilize.TabIndex = 4;
            this.btnImmobilize.Text = "Immobilize Vehicle";
            this.btnImmobilize.UseVisualStyleBackColor = false;
            // 
            // btnTowVehicle
            // 
            this.btnTowVehicle.BackColor = System.Drawing.Color.DarkRed;
            this.btnTowVehicle.FlatAppearance.BorderSize = 0;
            this.btnTowVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTowVehicle.ForeColor = System.Drawing.Color.White;
            this.btnTowVehicle.Location = new System.Drawing.Point(354, 268);
            this.btnTowVehicle.Name = "btnTowVehicle";
            this.btnTowVehicle.Size = new System.Drawing.Size(140, 30);
            this.btnTowVehicle.TabIndex = 25;
            this.btnTowVehicle.Text = "Tow to Impound";
            this.btnTowVehicle.UseVisualStyleBackColor = false;
            this.btnTowVehicle.Visible = false;
            this.btnTowVehicle.Click += new System.EventHandler(this.BtnTowVehicle_Click);
            // 
            // btnIssueTVR
            // 
            this.btnIssueTVR.BackColor = System.Drawing.Color.Navy;
            this.btnIssueTVR.FlatAppearance.BorderSize = 0;
            this.btnIssueTVR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssueTVR.ForeColor = System.Drawing.Color.White;
            this.btnIssueTVR.Location = new System.Drawing.Point(24, 268);
            this.btnIssueTVR.Name = "btnIssueTVR";
            this.btnIssueTVR.Size = new System.Drawing.Size(120, 30);
            this.btnIssueTVR.TabIndex = 3;
            this.btnIssueTVR.Text = "Issue TVR";
            this.btnIssueTVR.UseVisualStyleBackColor = false;
            // 
            // lblEnforcer
            // 
            this.lblEnforcer.Location = new System.Drawing.Point(24, 100);
            this.lblEnforcer.Name = "lblEnforcer";
            this.lblEnforcer.Size = new System.Drawing.Size(120, 20);
            this.lblEnforcer.TabIndex = 26;
            this.lblEnforcer.Text = "Enforcer Entity:";
            // 
            // cmbEnforcer
            // 
            this.cmbEnforcer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEnforcer.Items.AddRange(new object[] {
            "LTO",
            "PNP",
            "LGU",
            "MMDA",
            "LTFRB"});
            this.cmbEnforcer.Location = new System.Drawing.Point(24, 120);
            this.cmbEnforcer.Name = "cmbEnforcer";
            this.cmbEnforcer.Size = new System.Drawing.Size(140, 21);
            this.cmbEnforcer.TabIndex = 27;
            // 
            // lblViolation
            // 
            this.lblViolation.Location = new System.Drawing.Point(174, 100);
            this.lblViolation.Name = "lblViolation";
            this.lblViolation.Size = new System.Drawing.Size(120, 20);
            this.lblViolation.TabIndex = 28;
            this.lblViolation.Text = "Violation Type:";
            // 
            // cmbViolation
            // 
            this.cmbViolation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbViolation.Location = new System.Drawing.Point(174, 120);
            this.cmbViolation.Name = "cmbViolation";
            this.cmbViolation.Size = new System.Drawing.Size(330, 21);
            this.cmbViolation.TabIndex = 29;
            // 
            // lblDriverName
            // 
            this.lblDriverName.Location = new System.Drawing.Point(24, 149);
            this.lblDriverName.Name = "lblDriverName";
            this.lblDriverName.Size = new System.Drawing.Size(120, 20);
            this.lblDriverName.TabIndex = 30;
            this.lblDriverName.Text = "Driver Name:";
            // 
            // txtDriverName
            // 
            this.txtDriverName.Location = new System.Drawing.Point(24, 169);
            this.txtDriverName.Name = "txtDriverName";
            this.txtDriverName.Size = new System.Drawing.Size(200, 20);
            this.txtDriverName.TabIndex = 31;
            // 
            // lblPlateNumber
            // 
            this.lblPlateNumber.Location = new System.Drawing.Point(234, 149);
            this.lblPlateNumber.Name = "lblPlateNumber";
            this.lblPlateNumber.Size = new System.Drawing.Size(120, 20);
            this.lblPlateNumber.TabIndex = 32;
            this.lblPlateNumber.Text = "Plate Number:";
            // 
            // txtPlateNumber
            // 
            this.txtPlateNumber.Location = new System.Drawing.Point(234, 169);
            this.txtPlateNumber.Name = "txtPlateNumber";
            this.txtPlateNumber.Size = new System.Drawing.Size(150, 20);
            this.txtPlateNumber.TabIndex = 33;
            // 
            // lblLicenseNumber
            // 
            this.lblLicenseNumber.Location = new System.Drawing.Point(394, 149);
            this.lblLicenseNumber.Name = "lblLicenseNumber";
            this.lblLicenseNumber.Size = new System.Drawing.Size(120, 20);
            this.lblLicenseNumber.TabIndex = 34;
            this.lblLicenseNumber.Text = "License # (opt):";
            // 
            // txtLicenseNumber
            // 
            this.txtLicenseNumber.Location = new System.Drawing.Point(394, 169);
            this.txtLicenseNumber.Name = "txtLicenseNumber";
            this.txtLicenseNumber.Size = new System.Drawing.Size(160, 20);
            this.txtLicenseNumber.TabIndex = 35;
            // 
            // grpOwner
            // 
            this.grpOwner.Controls.Add(this.lblOwnerName);
            this.grpOwner.Controls.Add(this.txtOwnerName);
            this.grpOwner.Controls.Add(this.lblOwnerStreet);
            this.grpOwner.Controls.Add(this.txtOwnerStreet);
            this.grpOwner.Controls.Add(this.lblOwnerCity);
            this.grpOwner.Controls.Add(this.txtOwnerCity);
            this.grpOwner.Controls.Add(this.lblOwnerContact);
            this.grpOwner.Controls.Add(this.txtOwnerContact);
            this.grpOwner.Controls.Add(this.lblOwnerEmail);
            this.grpOwner.Controls.Add(this.txtOwnerEmail);
            this.grpOwner.Controls.Add(this.lblOwnerIDType);
            this.grpOwner.Controls.Add(this.cmbOwnerIDType);
            this.grpOwner.Controls.Add(this.lblOwnerIDNumber);
            this.grpOwner.Controls.Add(this.txtOwnerIDNumber);
            this.grpOwner.Controls.Add(this.lblViolationLocation);
            this.grpOwner.Controls.Add(this.cmbViolationLocation);
            this.grpOwner.Location = new System.Drawing.Point(560, 100);
            this.grpOwner.Name = "grpOwner";
            this.grpOwner.Size = new System.Drawing.Size(416, 240);
            this.grpOwner.TabIndex = 26;
            this.grpOwner.TabStop = false;
            this.grpOwner.Text = "Owner Information";
            // 
            // lblOwnerName
            // 
            this.lblOwnerName.Location = new System.Drawing.Point(15, 28);
            this.lblOwnerName.Name = "lblOwnerName";
            this.lblOwnerName.Size = new System.Drawing.Size(99, 18);
            this.lblOwnerName.TabIndex = 7;
            this.lblOwnerName.Text = "Full Name:";
            // 
            // txtOwnerName
            // 
            this.txtOwnerName.Location = new System.Drawing.Point(120, 26);
            this.txtOwnerName.Name = "txtOwnerName";
            this.txtOwnerName.Size = new System.Drawing.Size(280, 20);
            this.txtOwnerName.TabIndex = 8;
            // 
            // lblOwnerStreet
            // 
            this.lblOwnerStreet.Location = new System.Drawing.Point(15, 56);
            this.lblOwnerStreet.Name = "lblOwnerStreet";
            this.lblOwnerStreet.Size = new System.Drawing.Size(99, 18);
            this.lblOwnerStreet.TabIndex = 9;
            this.lblOwnerStreet.Text = "Street:";
            // 
            // txtOwnerStreet
            // 
            this.txtOwnerStreet.Location = new System.Drawing.Point(120, 54);
            this.txtOwnerStreet.Name = "txtOwnerStreet";
            this.txtOwnerStreet.Size = new System.Drawing.Size(280, 20);
            this.txtOwnerStreet.TabIndex = 10;
            // 
            // lblOwnerCity
            // 
            this.lblOwnerCity.Location = new System.Drawing.Point(15, 84);
            this.lblOwnerCity.Name = "lblOwnerCity";
            this.lblOwnerCity.Size = new System.Drawing.Size(99, 18);
            this.lblOwnerCity.TabIndex = 13;
            this.lblOwnerCity.Text = "City/Municipality:";
            // 
            // txtOwnerCity
            // 
            this.txtOwnerCity.Location = new System.Drawing.Point(120, 82);
            this.txtOwnerCity.Name = "txtOwnerCity";
            this.txtOwnerCity.Size = new System.Drawing.Size(280, 20);
            this.txtOwnerCity.TabIndex = 14;
            this.txtOwnerCity.Text = "Caloocan - North";
            // 
            // lblOwnerContact
            // 
            this.lblOwnerContact.Location = new System.Drawing.Point(15, 135);
            this.lblOwnerContact.Name = "lblOwnerContact";
            this.lblOwnerContact.Size = new System.Drawing.Size(99, 18);
            this.lblOwnerContact.TabIndex = 15;
            this.lblOwnerContact.Text = "Contact #:";
            // 
            // txtOwnerContact
            // 
            this.txtOwnerContact.Location = new System.Drawing.Point(120, 133);
            this.txtOwnerContact.Name = "txtOwnerContact";
            this.txtOwnerContact.Size = new System.Drawing.Size(280, 20);
            this.txtOwnerContact.TabIndex = 16;
            // 
            // lblOwnerEmail
            // 
            this.lblOwnerEmail.Location = new System.Drawing.Point(15, 163);
            this.lblOwnerEmail.Name = "lblOwnerEmail";
            this.lblOwnerEmail.Size = new System.Drawing.Size(99, 18);
            this.lblOwnerEmail.TabIndex = 17;
            this.lblOwnerEmail.Text = "Email:";
            // 
            // txtOwnerEmail
            // 
            this.txtOwnerEmail.Location = new System.Drawing.Point(120, 161);
            this.txtOwnerEmail.Name = "txtOwnerEmail";
            this.txtOwnerEmail.Size = new System.Drawing.Size(280, 20);
            this.txtOwnerEmail.TabIndex = 18;
            // 
            // lblOwnerIDType
            // 
            this.lblOwnerIDType.Location = new System.Drawing.Point(15, 186);
            this.lblOwnerIDType.Name = "lblOwnerIDType";
            this.lblOwnerIDType.Size = new System.Drawing.Size(99, 19);
            this.lblOwnerIDType.TabIndex = 19;
            this.lblOwnerIDType.Text = "ID Type:";
            // 
            // cmbOwnerIDType
            // 
            this.cmbOwnerIDType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOwnerIDType.Items.AddRange(new object[] {
            "Government ID",
            "Driver\'s License",
            "Passport",
            "SSS/UMID",
            "TIN",
            "Company ID"});
            this.cmbOwnerIDType.Location = new System.Drawing.Point(120, 184);
            this.cmbOwnerIDType.Name = "cmbOwnerIDType";
            this.cmbOwnerIDType.Size = new System.Drawing.Size(180, 21);
            this.cmbOwnerIDType.TabIndex = 20;
            // 
            // lblOwnerIDNumber
            // 
            this.lblOwnerIDNumber.Location = new System.Drawing.Point(15, 214);
            this.lblOwnerIDNumber.Name = "lblOwnerIDNumber";
            this.lblOwnerIDNumber.Size = new System.Drawing.Size(99, 18);
            this.lblOwnerIDNumber.TabIndex = 21;
            this.lblOwnerIDNumber.Text = "ID Number:";
            // 
            // txtOwnerIDNumber
            // 
            this.txtOwnerIDNumber.Location = new System.Drawing.Point(120, 212);
            this.txtOwnerIDNumber.Name = "txtOwnerIDNumber";
            this.txtOwnerIDNumber.Size = new System.Drawing.Size(280, 20);
            this.txtOwnerIDNumber.TabIndex = 22;
            // 
            // lblViolationLocation
            // 
            this.lblViolationLocation.Location = new System.Drawing.Point(5, 111);
            this.lblViolationLocation.Name = "lblViolationLocation";
            this.lblViolationLocation.Size = new System.Drawing.Size(109, 20);
            this.lblViolationLocation.TabIndex = 36;
            this.lblViolationLocation.Text = "Location (Barangay):";
            // 
            // cmbViolationLocation
            // 
            this.cmbViolationLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbViolationLocation.FormattingEnabled = true;
            this.cmbViolationLocation.Items.AddRange(new object[] {
            "Barangay 165",
            "Barangay 166",
            "Barangay 167",
            "Barangay 168",
            "Barangay 169",
            "Barangay 170",
            "Barangay 171",
            "Barangay 172",
            "Barangay 173",
            "Barangay 174",
            "Barangay 175",
            "Barangay 177"});
            this.cmbViolationLocation.Location = new System.Drawing.Point(120, 108);
            this.cmbViolationLocation.Name = "cmbViolationLocation";
            this.cmbViolationLocation.Size = new System.Drawing.Size(180, 21);
            this.cmbViolationLocation.TabIndex = 37;
            // 
            // ViolationDetectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "ViolationDetectionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Violation Detection & Ticketing";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTvrs)).EndInit();
            this.grpOwner.ResumeLayout(false);
            this.grpOwner.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblSummary;
    }
}
