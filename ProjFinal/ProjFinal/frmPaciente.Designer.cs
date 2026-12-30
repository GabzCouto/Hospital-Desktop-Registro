namespace ProjFinal
{
    partial class frmPaciente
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
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpNascPac = new System.Windows.Forms.DateTimePicker();
            this.txtNomePac = new System.Windows.Forms.TextBox();
            this.txtCPF = new System.Windows.Forms.TextBox();
            this.btnPesqGeralPac = new System.Windows.Forms.Button();
            this.btnPesqIndv = new System.Windows.Forms.Button();
            this.btnExcluirPac = new System.Windows.Forms.Button();
            this.btnIncluirPac = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.gpbGenero = new System.Windows.Forms.GroupBox();
            this.rdbFem = new System.Windows.Forms.RadioButton();
            this.rdbMasc = new System.Windows.Forms.RadioButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dgvPac = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.pacienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gpbGenero.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPac)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 164);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 16);
            this.label6.TabIndex = 25;
            this.label6.Text = "Nascimento";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 119);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 17);
            this.label2.TabIndex = 24;
            this.label2.Text = "Nome";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 74);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 16);
            this.label1.TabIndex = 23;
            this.label1.Text = "CPF";
            // 
            // dtpNascPac
            // 
            this.dtpNascPac.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNascPac.Location = new System.Drawing.Point(100, 164);
            this.dtpNascPac.Margin = new System.Windows.Forms.Padding(4);
            this.dtpNascPac.Name = "dtpNascPac";
            this.dtpNascPac.Size = new System.Drawing.Size(124, 22);
            this.dtpNascPac.TabIndex = 22;
            // 
            // txtNomePac
            // 
            this.txtNomePac.Location = new System.Drawing.Point(66, 117);
            this.txtNomePac.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomePac.MaxLength = 45;
            this.txtNomePac.Name = "txtNomePac";
            this.txtNomePac.Size = new System.Drawing.Size(158, 22);
            this.txtNomePac.TabIndex = 21;
            // 
            // txtCPF
            // 
            this.txtCPF.Location = new System.Drawing.Point(92, 71);
            this.txtCPF.Margin = new System.Windows.Forms.Padding(4);
            this.txtCPF.MaxLength = 14;
            this.txtCPF.Name = "txtCPF";
            this.txtCPF.Size = new System.Drawing.Size(132, 22);
            this.txtCPF.TabIndex = 20;
            // 
            // btnPesqGeralPac
            // 
            this.btnPesqGeralPac.Location = new System.Drawing.Point(223, 385);
            this.btnPesqGeralPac.Margin = new System.Windows.Forms.Padding(4);
            this.btnPesqGeralPac.Name = "btnPesqGeralPac";
            this.btnPesqGeralPac.Size = new System.Drawing.Size(206, 28);
            this.btnPesqGeralPac.TabIndex = 19;
            this.btnPesqGeralPac.Text = "Pesquisa Geral";
            this.btnPesqGeralPac.UseVisualStyleBackColor = true;
            this.btnPesqGeralPac.Click += new System.EventHandler(this.btnPesqGeralPac_Click);
            // 
            // btnPesqIndv
            // 
            this.btnPesqIndv.Location = new System.Drawing.Point(16, 385);
            this.btnPesqIndv.Margin = new System.Windows.Forms.Padding(4);
            this.btnPesqIndv.Name = "btnPesqIndv";
            this.btnPesqIndv.Size = new System.Drawing.Size(208, 28);
            this.btnPesqIndv.TabIndex = 18;
            this.btnPesqIndv.Text = "Pesquisa Individual";
            this.btnPesqIndv.UseVisualStyleBackColor = true;
            this.btnPesqIndv.Click += new System.EventHandler(this.btnPesqIndv_Click);
            // 
            // btnExcluirPac
            // 
            this.btnExcluirPac.Location = new System.Drawing.Point(223, 359);
            this.btnExcluirPac.Margin = new System.Windows.Forms.Padding(4);
            this.btnExcluirPac.Name = "btnExcluirPac";
            this.btnExcluirPac.Size = new System.Drawing.Size(206, 28);
            this.btnExcluirPac.TabIndex = 17;
            this.btnExcluirPac.Text = "Excluir";
            this.btnExcluirPac.UseVisualStyleBackColor = true;
            this.btnExcluirPac.Click += new System.EventHandler(this.btnExcluirPac_Click);
            // 
            // btnIncluirPac
            // 
            this.btnIncluirPac.Location = new System.Drawing.Point(16, 359);
            this.btnIncluirPac.Margin = new System.Windows.Forms.Padding(4);
            this.btnIncluirPac.Name = "btnIncluirPac";
            this.btnIncluirPac.Size = new System.Drawing.Size(208, 28);
            this.btnIncluirPac.TabIndex = 16;
            this.btnIncluirPac.Text = "Incluir";
            this.btnIncluirPac.UseVisualStyleBackColor = true;
            this.btnIncluirPac.Click += new System.EventHandler(this.btnIncluirPac_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(258, 74);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 16);
            this.label3.TabIndex = 26;
            this.label3.Text = "Foto";
            // 
            // gpbGenero
            // 
            this.gpbGenero.Controls.Add(this.rdbFem);
            this.gpbGenero.Controls.Add(this.rdbMasc);
            this.gpbGenero.Location = new System.Drawing.Point(92, 213);
            this.gpbGenero.Margin = new System.Windows.Forms.Padding(4);
            this.gpbGenero.Name = "gpbGenero";
            this.gpbGenero.Padding = new System.Windows.Forms.Padding(4);
            this.gpbGenero.Size = new System.Drawing.Size(267, 123);
            this.gpbGenero.TabIndex = 27;
            this.gpbGenero.TabStop = false;
            this.gpbGenero.Text = "Gênero";
            // 
            // rdbFem
            // 
            this.rdbFem.AutoSize = true;
            this.rdbFem.Location = new System.Drawing.Point(151, 53);
            this.rdbFem.Margin = new System.Windows.Forms.Padding(4);
            this.rdbFem.Name = "rdbFem";
            this.rdbFem.Size = new System.Drawing.Size(83, 20);
            this.rdbFem.TabIndex = 1;
            this.rdbFem.TabStop = true;
            this.rdbFem.Text = "Feminino";
            this.rdbFem.UseVisualStyleBackColor = true;
            // 
            // rdbMasc
            // 
            this.rdbMasc.AutoSize = true;
            this.rdbMasc.Location = new System.Drawing.Point(8, 53);
            this.rdbMasc.Margin = new System.Windows.Forms.Padding(4);
            this.rdbMasc.Name = "rdbMasc";
            this.rdbMasc.Size = new System.Drawing.Size(89, 20);
            this.rdbMasc.TabIndex = 0;
            this.rdbMasc.TabStop = true;
            this.rdbMasc.Text = "Masculino";
            this.rdbMasc.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(300, 74);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(133, 79);
            this.pictureBox1.TabIndex = 28;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // dgvPac
            // 
            this.dgvPac.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPac.Location = new System.Drawing.Point(16, 432);
            this.dgvPac.Name = "dgvPac";
            this.dgvPac.RowHeadersWidth = 51;
            this.dgvPac.RowTemplate.Height = 24;
            this.dgvPac.Size = new System.Drawing.Size(413, 150);
            this.dgvPac.TabIndex = 29;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pacienteToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(441, 28);
            this.menuStrip1.TabIndex = 30;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // pacienteToolStripMenuItem
            // 
            this.pacienteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.pacienteToolStripMenuItem.Name = "pacienteToolStripMenuItem";
            this.pacienteToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
            this.pacienteToolStripMenuItem.Text = "Paciente";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(129, 26);
            this.menuToolStripMenuItem.Text = "Menu";
            this.menuToolStripMenuItem.Click += new System.EventHandler(this.menuToolStripMenuItem_Click);
            // 
            // frmPaciente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(441, 427);
            this.Controls.Add(this.dgvPac);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.gpbGenero);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpNascPac);
            this.Controls.Add(this.txtNomePac);
            this.Controls.Add(this.txtCPF);
            this.Controls.Add(this.btnPesqGeralPac);
            this.Controls.Add(this.btnPesqIndv);
            this.Controls.Add(this.btnExcluirPac);
            this.Controls.Add(this.btnIncluirPac);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmPaciente";
            this.Text = "frmPaciente";
            this.Load += new System.EventHandler(this.frmPaciente_Load);
            this.gpbGenero.ResumeLayout(false);
            this.gpbGenero.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPac)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpNascPac;
        private System.Windows.Forms.TextBox txtNomePac;
        private System.Windows.Forms.TextBox txtCPF;
        private System.Windows.Forms.Button btnPesqGeralPac;
        private System.Windows.Forms.Button btnPesqIndv;
        private System.Windows.Forms.Button btnExcluirPac;
        private System.Windows.Forms.Button btnIncluirPac;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gpbGenero;
        private System.Windows.Forms.RadioButton rdbFem;
        private System.Windows.Forms.RadioButton rdbMasc;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dgvPac;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem pacienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
    }
}