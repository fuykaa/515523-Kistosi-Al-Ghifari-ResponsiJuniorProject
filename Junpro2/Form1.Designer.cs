namespace Junpro2
{
    partial class Form1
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
            labelTitle = new Label();
            labelNama = new Label();
            labelAlamat = new Label();
            labelNoHandphone = new Label();
            txtName = new TextBox();
            txtAlamat = new TextBox();
            txtNo_handphone = new TextBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvData = new DataGridView();
            btnLoaddata = new Button();
            col_id = new DataGridViewTextBoxColumn();
            col_name = new DataGridViewTextBoxColumn();
            col_alamat = new DataGridViewTextBoxColumn();
            col_no_handphone = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Bold, GraphicsUnit.Point);
            labelTitle.Location = new Point(356, 23);
            labelTitle.Margin = new Padding(4, 0, 4, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(161, 31);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Data Users";
            // 
            // labelNama
            // 
            labelNama.AutoSize = true;
            labelNama.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            labelNama.Location = new Point(47, 105);
            labelNama.Margin = new Padding(4, 0, 4, 0);
            labelNama.Name = "labelNama";
            labelNama.Size = new Size(44, 16);
            labelNama.TabIndex = 1;
            labelNama.Text = "Nama";
            // 
            // labelAlamat
            // 
            labelAlamat.AutoSize = true;
            labelAlamat.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            labelAlamat.Location = new Point(47, 141);
            labelAlamat.Margin = new Padding(4, 0, 4, 0);
            labelAlamat.Name = "labelAlamat";
            labelAlamat.Size = new Size(49, 16);
            labelAlamat.TabIndex = 2;
            labelAlamat.Text = "Alamat";
            // 
            // labelNoHandphone
            // 
            labelNoHandphone.AutoSize = true;
            labelNoHandphone.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            labelNoHandphone.Location = new Point(47, 177);
            labelNoHandphone.Margin = new Padding(4, 0, 4, 0);
            labelNoHandphone.Name = "labelNoHandphone";
            labelNoHandphone.Size = new Size(99, 16);
            labelNoHandphone.TabIndex = 3;
            labelNoHandphone.Text = "No Handphone";
            // 
            // txtName
            // 
            txtName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtName.Location = new Point(175, 102);
            txtName.Margin = new Padding(4, 3, 4, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(233, 22);
            txtName.TabIndex = 4;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // txtAlamat
            // 
            txtAlamat.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtAlamat.Location = new Point(175, 137);
            txtAlamat.Margin = new Padding(4, 3, 4, 3);
            txtAlamat.Name = "txtAlamat";
            txtAlamat.Size = new Size(233, 22);
            txtAlamat.TabIndex = 5;
            txtAlamat.TextChanged += txtAlamat_TextChanged;
            // 
            // txtNo_handphone
            // 
            txtNo_handphone.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtNo_handphone.Location = new Point(175, 173);
            txtNo_handphone.Margin = new Padding(4, 3, 4, 3);
            txtNo_handphone.Name = "txtNo_handphone";
            txtNo_handphone.Size = new Size(233, 22);
            txtNo_handphone.TabIndex = 6;
            txtNo_handphone.TextChanged += txtNo_handphone_TextChanged;
            // 
            // btnInsert
            // 
            btnInsert.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnInsert.Location = new Point(467, 102);
            btnInsert.Margin = new Padding(4, 3, 4, 3);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(117, 97);
            btnInsert.TabIndex = 7;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnUpdate.Location = new Point(601, 102);
            btnUpdate.Margin = new Padding(4, 3, 4, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(117, 97);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnDelete.Location = new Point(735, 102);
            btnDelete.Margin = new Padding(4, 3, 4, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(117, 97);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Columns.AddRange(new DataGridViewColumn[] { col_id, col_name, col_alamat, col_no_handphone });
            dgvData.Location = new Point(50, 231);
            dgvData.Margin = new Padding(4, 3, 4, 3);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersVisible = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(802, 231);
            dgvData.TabIndex = 10;
            dgvData.CellContentClick += dgvData_CellContentClick;
            // 
            // btnLoaddata
            // 
            btnLoaddata.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnLoaddata.Location = new Point(758, 479);
            btnLoaddata.Margin = new Padding(4, 3, 4, 3);
            btnLoaddata.Name = "btnLoaddata";
            btnLoaddata.Size = new Size(93, 35);
            btnLoaddata.TabIndex = 11;
            btnLoaddata.Text = "LoadData";
            btnLoaddata.UseVisualStyleBackColor = true;
            btnLoaddata.Click += btnLoaddata_Click;
            // 
            // col_id
            // 
            col_id.DataPropertyName = "_id";
            col_id.HeaderText = "_id";
            col_id.Name = "col_id";
            col_id.ReadOnly = true;
            col_id.Width = 150;
            // 
            // col_name
            // 
            col_name.DataPropertyName = "_name";
            col_name.HeaderText = "_name";
            col_name.Name = "col_name";
            col_name.ReadOnly = true;
            col_name.Width = 150;
            // 
            // col_alamat
            // 
            col_alamat.DataPropertyName = "_alamat";
            col_alamat.HeaderText = "_alamat";
            col_alamat.Name = "col_alamat";
            col_alamat.ReadOnly = true;
            col_alamat.Width = 200;
            // 
            // col_no_handphone
            // 
            col_no_handphone.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            col_no_handphone.DataPropertyName = "_no_handphone";
            col_no_handphone.HeaderText = "_no_handphone";
            col_no_handphone.Name = "col_no_handphone";
            col_no_handphone.ReadOnly = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(908, 532);
            Controls.Add(btnLoaddata);
            Controls.Add(dgvData);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(txtNo_handphone);
            Controls.Add(txtAlamat);
            Controls.Add(txtName);
            Controls.Add(labelNoHandphone);
            Controls.Add(labelAlamat);
            Controls.Add(labelNama);
            Controls.Add(labelTitle);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelNama;
        private Label labelAlamat;
        private Label labelNoHandphone;
        private TextBox txtName;
        private TextBox txtAlamat;
        private TextBox txtNo_handphone;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvData;
        private Button btnLoaddata;
        private DataGridViewTextBoxColumn col_id;
        private DataGridViewTextBoxColumn col_name;
        private DataGridViewTextBoxColumn col_alamat;
        private DataGridViewTextBoxColumn col_no_handphone;
    }
}