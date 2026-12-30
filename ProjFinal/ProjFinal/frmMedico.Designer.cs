namespace ProjFinal
{
    partial class frmMedico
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
            this.btnIncluirMed = new System.Windows.Forms.Button();
            this.btnExcluirMed = new System.Windows.Forms.Button();
            this.btnAlterar = new System.Windows.Forms.Button();
            this.btnGeralMed = new System.Windows.Forms.Button();
            this.txtCRM = new System.Windows.Forms.TextBox();
            this.txtNomeMed = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtCell = new System.Windows.Forms.TextBox();
            this.dtpNascMed = new System.Windows.Forms.DateTimePicker();
            this.cboEsp = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.gvMedico = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.medicoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.gvMedico)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnIncluirMed
            // 
            this.btnIncluirMed.Location = new System.Drawing.Point(16, 357);
            this.btnIncluirMed.Margin = new System.Windows.Forms.Padding(4);
            this.btnIncluirMed.Name = "btnIncluirMed";
            this.btnIncluirMed.Size = new System.Drawing.Size(126, 28);
            this.btnIncluirMed.TabIndex = 0;
            this.btnIncluirMed.Text = "Incluir";
            this.btnIncluirMed.UseVisualStyleBackColor = true;
            this.btnIncluirMed.Click += new System.EventHandler(this.btnIncluirMed_Click);
            // 
            // btnExcluirMed
            // 
            this.btnExcluirMed.Location = new System.Drawing.Point(144, 357);
            this.btnExcluirMed.Margin = new System.Windows.Forms.Padding(4);
            this.btnExcluirMed.Name = "btnExcluirMed";
            this.btnExcluirMed.Size = new System.Drawing.Size(132, 28);
            this.btnExcluirMed.TabIndex = 1;
            this.btnExcluirMed.Text = "Excluir";
            this.btnExcluirMed.UseVisualStyleBackColor = true;
            this.btnExcluirMed.Click += new System.EventHandler(this.btnExcluirMed_Click);
            // 
            // btnAlterar
            // 
            this.btnAlterar.Location = new System.Drawing.Point(16, 393);
            this.btnAlterar.Margin = new System.Windows.Forms.Padding(4);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new System.Drawing.Size(126, 28);
            this.btnAlterar.TabIndex = 2;
            this.btnAlterar.Text = "Alterar";
            this.btnAlterar.UseVisualStyleBackColor = true;
            this.btnAlterar.Click += new System.EventHandler(this.btnAlterar_Click);
            // 
            // btnGeralMed
            // 
            this.btnGeralMed.Location = new System.Drawing.Point(144, 393);
            this.btnGeralMed.Margin = new System.Windows.Forms.Padding(4);
            this.btnGeralMed.Name = "btnGeralMed";
            this.btnGeralMed.Size = new System.Drawing.Size(132, 28);
            this.btnGeralMed.TabIndex = 3;
            this.btnGeralMed.Text = "Pesquisa Geral";
            this.btnGeralMed.UseVisualStyleBackColor = true;
            this.btnGeralMed.Click += new System.EventHandler(this.btnGeralMed_Click);
            // 
            // txtCRM
            // 
            this.txtCRM.Location = new System.Drawing.Point(144, 73);
            this.txtCRM.Margin = new System.Windows.Forms.Padding(4);
            this.txtCRM.MaxLength = 6;
            this.txtCRM.Name = "txtCRM";
            this.txtCRM.Size = new System.Drawing.Size(132, 22);
            this.txtCRM.TabIndex = 4;
            // 
            // txtNomeMed
            // 
            this.txtNomeMed.Location = new System.Drawing.Point(144, 167);
            this.txtNomeMed.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomeMed.MaxLength = 45;
            this.txtNomeMed.Name = "txtNomeMed";
            this.txtNomeMed.Size = new System.Drawing.Size(132, 22);
            this.txtNomeMed.TabIndex = 5;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(67, 258);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.MaxLength = 60;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(209, 22);
            this.txtEmail.TabIndex = 6;
            // 
            // txtCell
            // 
            this.txtCell.Location = new System.Drawing.Point(144, 211);
            this.txtCell.Margin = new System.Windows.Forms.Padding(4);
            this.txtCell.MaxLength = 13;
            this.txtCell.Name = "txtCell";
            this.txtCell.Size = new System.Drawing.Size(132, 22);
            this.txtCell.TabIndex = 7;
            // 
            // dtpNascMed
            // 
            this.dtpNascMed.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNascMed.Location = new System.Drawing.Point(152, 310);
            this.dtpNascMed.Margin = new System.Windows.Forms.Padding(4);
            this.dtpNascMed.Name = "dtpNascMed";
            this.dtpNascMed.Size = new System.Drawing.Size(124, 22);
            this.dtpNascMed.TabIndex = 8;
            // 
            // cboEsp
            // 
            this.cboEsp.FormattingEnabled = true;
            this.cboEsp.Location = new System.Drawing.Point(116, 123);
            this.cboEsp.Margin = new System.Windows.Forms.Padding(4);
            this.cboEsp.Name = "cboEsp";
            this.cboEsp.Size = new System.Drawing.Size(160, 24);
            this.cboEsp.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 73);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "CRM";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 170);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 17);
            this.label2.TabIndex = 11;
            this.label2.Text = "Nome";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 126);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "Especialidade";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 214);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 16);
            this.label4.TabIndex = 13;
            this.label4.Text = "Celular";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 262);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 16);
            this.label5.TabIndex = 14;
            this.label5.Text = "E-mail";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 315);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "Nascimento";
            // 
            // gvMedico
            // 
            this.gvMedico.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvMedico.Location = new System.Drawing.Point(0, 453);
            this.gvMedico.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gvMedico.Name = "gvMedico";
            this.gvMedico.RowHeadersWidth = 51;
            this.gvMedico.RowTemplate.Height = 24;
            this.gvMedico.Size = new System.Drawing.Size(293, 150);
            this.gvMedico.TabIndex = 16;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.medicoToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(293, 28);
            this.menuStrip1.TabIndex = 17;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // medicoToolStripMenuItem
            // 
            this.medicoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.medicoToolStripMenuItem.Name = "medicoToolStripMenuItem";
            this.medicoToolStripMenuItem.Size = new System.Drawing.Size(73, 24);
            this.medicoToolStripMenuItem.Text = "Medico";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(129, 26);
            this.menuToolStripMenuItem.Text = "Menu";
            this.menuToolStripMenuItem.Click += new System.EventHandler(this.menuToolStripMenuItem_Click);
            // 
            // frmMedico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(293, 428);
            this.Controls.Add(this.gvMedico);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboEsp);
            this.Controls.Add(this.dtpNascMed);
            this.Controls.Add(this.txtCell);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtNomeMed);
            this.Controls.Add(this.txtCRM);
            this.Controls.Add(this.btnGeralMed);
            this.Controls.Add(this.btnAlterar);
            this.Controls.Add(this.btnExcluirMed);
            this.Controls.Add(this.btnIncluirMed);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMedico";
            this.Text = "frmMedico";
            this.Load += new System.EventHandler(this.frmMedico_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvMedico)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnIncluirMed;
        private System.Windows.Forms.Button btnExcluirMed;
        private System.Windows.Forms.Button btnAlterar;
        private System.Windows.Forms.Button btnGeralMed;
        private System.Windows.Forms.TextBox txtCRM;
        private System.Windows.Forms.TextBox txtNomeMed;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtCell;
        private System.Windows.Forms.DateTimePicker dtpNascMed;
        private System.Windows.Forms.ComboBox cboEsp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView gvMedico;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem medicoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
    }
}