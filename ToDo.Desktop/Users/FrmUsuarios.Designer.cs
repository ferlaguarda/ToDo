namespace ToDo.Desktop.Users
{
    partial class FrmUsuarios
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
            components = new System.ComponentModel.Container();
            ttHelp = new ToolTip(components);
            btnSearch = new Button();
            btnRemove = new Button();
            btnEdit = new Button();
            btnInfo = new Button();
            gbTaskActions = new GroupBox();
            splitContainer1 = new SplitContainer();
            btnAdd = new Button();
            dgvListaUsuarios = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nombreDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            emailDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            usuarioBindingSource = new BindingSource(components);
            gbTaskActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListaUsuarios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)usuarioBindingSource).BeginInit();
            SuspendLayout();
            // 
            // ttHelp
            // 
            ttHelp.IsBalloon = true;
            // 
            // btnSearch
            // 
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Image = Properties.Resources.Binoculars__Streamline_Plump;
            btnSearch.Location = new Point(656, 26);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(68, 49);
            btnSearch.TabIndex = 2;
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRemove
            // 
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Image = Properties.Resources.Block_1__Streamline_Plump;
            btnRemove.Location = new Point(154, 22);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(68, 49);
            btnRemove.TabIndex = 4;
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnEdit
            // 
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Image = Properties.Resources.Pen_Tool__Streamline_Plump;
            btnEdit.Location = new Point(80, 22);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(68, 49);
            btnEdit.TabIndex = 1;
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnInfo
            // 
            btnInfo.FlatStyle = FlatStyle.Flat;
            btnInfo.Image = Properties.Resources.Information_Circle__Streamline_Plump;
            btnInfo.Location = new Point(6, 22);
            btnInfo.Name = "btnInfo";
            btnInfo.Size = new Size(68, 49);
            btnInfo.TabIndex = 0;
            btnInfo.UseVisualStyleBackColor = true;
            btnInfo.Click += btnInfo_Click;
            // 
            // gbTaskActions
            // 
            gbTaskActions.Controls.Add(btnRemove);
            gbTaskActions.Controls.Add(btnEdit);
            gbTaskActions.Controls.Add(btnInfo);
            gbTaskActions.Enabled = false;
            gbTaskActions.Location = new Point(764, 4);
            gbTaskActions.Name = "gbTaskActions";
            gbTaskActions.Size = new Size(256, 77);
            gbTaskActions.TabIndex = 3;
            gbTaskActions.TabStop = false;
            gbTaskActions.Text = "Acciones sobre usuarios";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(gbTaskActions);
            splitContainer1.Panel1.Controls.Add(btnSearch);
            splitContainer1.Panel1.Controls.Add(btnAdd);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvListaUsuarios);
            splitContainer1.Size = new Size(1095, 602);
            splitContainer1.SplitterDistance = 84;
            splitContainer1.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Image = Properties.Resources.Application_Add__Streamline_Plump;
            btnAdd.Location = new Point(582, 26);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(68, 49);
            btnAdd.TabIndex = 1;
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvListaUsuarios
            // 
            dgvListaUsuarios.AllowUserToAddRows = false;
            dgvListaUsuarios.AllowUserToDeleteRows = false;
            dgvListaUsuarios.AllowUserToResizeColumns = false;
            dgvListaUsuarios.AutoGenerateColumns = false;
            dgvListaUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListaUsuarios.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, nombreDataGridViewTextBoxColumn, emailDataGridViewTextBoxColumn });
            dgvListaUsuarios.DataSource = usuarioBindingSource;
            dgvListaUsuarios.Dock = DockStyle.Fill;
            dgvListaUsuarios.Location = new Point(0, 0);
            dgvListaUsuarios.Name = "dgvListaUsuarios";
            dgvListaUsuarios.ReadOnly = true;
            dgvListaUsuarios.RowHeadersWidth = 51;
            dgvListaUsuarios.Size = new Size(1095, 514);
            dgvListaUsuarios.TabIndex = 0;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.FillWeight = 20F;
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.MinimumWidth = 6;
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.ReadOnly = true;
            idDataGridViewTextBoxColumn.Width = 40;
            // 
            // nombreDataGridViewTextBoxColumn
            // 
            nombreDataGridViewTextBoxColumn.DataPropertyName = "Nombre";
            nombreDataGridViewTextBoxColumn.HeaderText = "Nombre";
            nombreDataGridViewTextBoxColumn.MinimumWidth = 6;
            nombreDataGridViewTextBoxColumn.Name = "nombreDataGridViewTextBoxColumn";
            nombreDataGridViewTextBoxColumn.ReadOnly = true;
            nombreDataGridViewTextBoxColumn.Width = 500;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            emailDataGridViewTextBoxColumn.HeaderText = "Email";
            emailDataGridViewTextBoxColumn.MinimumWidth = 6;
            emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            emailDataGridViewTextBoxColumn.ReadOnly = true;
            emailDataGridViewTextBoxColumn.Width = 500;
            // 
            // usuarioBindingSource
            // 
            usuarioBindingSource.DataSource = typeof(Entities.Usuario);
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1095, 602);
            Controls.Add(splitContainer1);
            Name = "FrmUsuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mis usuarios";
            gbTaskActions.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvListaUsuarios).EndInit();
            ((System.ComponentModel.ISupportInitialize)usuarioBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip ttHelp;
        private Button btnSearch;
        private Button btnRemove;
        private Button btnEdit;
        private Button btnInfo;
        private GroupBox gbTaskActions;
        private SplitContainer splitContainer1;
        private Button btnAdd;
        private DataGridView dgvListaUsuarios;
        private BindingSource usuarioBindingSource;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nombreDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
    }
}