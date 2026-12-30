namespace ProjFinal
{
    partial class frmAgendamento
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCodAgend = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnPesqGeralAgn = new System.Windows.Forms.Button();
            this.btnPesqIndvAgn = new System.Windows.Forms.Button();
            this.btnExcluirAgn = new System.Windows.Forms.Button();
            this.btnIncluirAgn = new System.Windows.Forms.Button();
            this.lblEsp = new System.Windows.Forms.Label();
            this.lblNomeAgend = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCRMAgend = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.agendamentoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtCPFAgend = new System.Windows.Forms.TextBox();
            this.txtStatusAgend = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dtpAgend = new System.Windows.Forms.DateTimePicker();
            this.gvAgend = new System.Windows.Forms.DataGridView();
            this.txtCodAgend = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAgend)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCodAgend
            // 
            this.lblCodAgend.AutoSize = true;
            this.lblCodAgend.Location = new System.Drawing.Point(69, 75);
            this.lblCodAgend.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCodAgend.Name = "lblCodAgend";
            this.lblCodAgend.Size = new System.Drawing.Size(81, 16);
            this.lblCodAgend.TabIndex = 0;
            this.lblCodAgend.Text = "Cód. Agend:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 142);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "CRM";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 182);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "CPF";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 226);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Data";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 270);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Status";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(215, 142);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Especialidade";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(215, 202);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "Nome";
            // 
            // btnPesqGeralAgn
            // 
            this.btnPesqGeralAgn.Location = new System.Drawing.Point(199, 404);
            this.btnPesqGeralAgn.Margin = new System.Windows.Forms.Padding(4);
            this.btnPesqGeralAgn.Name = "btnPesqGeralAgn";
            this.btnPesqGeralAgn.Size = new System.Drawing.Size(141, 28);
            this.btnPesqGeralAgn.TabIndex = 23;
            this.btnPesqGeralAgn.Text = "Pesquisa Geral";
            this.btnPesqGeralAgn.UseVisualStyleBackColor = true;
            this.btnPesqGeralAgn.Click += new System.EventHandler(this.btnPesqGeralAgn_Click);
            // 
            // btnPesqIndvAgn
            // 
            this.btnPesqIndvAgn.Location = new System.Drawing.Point(50, 404);
            this.btnPesqIndvAgn.Margin = new System.Windows.Forms.Padding(4);
            this.btnPesqIndvAgn.Name = "btnPesqIndvAgn";
            this.btnPesqIndvAgn.Size = new System.Drawing.Size(141, 28);
            this.btnPesqIndvAgn.TabIndex = 22;
            this.btnPesqIndvAgn.Text = "Pesquisa Individual";
            this.btnPesqIndvAgn.UseVisualStyleBackColor = true;
            this.btnPesqIndvAgn.Click += new System.EventHandler(this.btnPesqIndvAgn_Click);
            // 
            // btnExcluirAgn
            // 
            this.btnExcluirAgn.Location = new System.Drawing.Point(199, 368);
            this.btnExcluirAgn.Margin = new System.Windows.Forms.Padding(4);
            this.btnExcluirAgn.Name = "btnExcluirAgn";
            this.btnExcluirAgn.Size = new System.Drawing.Size(141, 28);
            this.btnExcluirAgn.TabIndex = 21;
            this.btnExcluirAgn.Text = "Excluir";
            this.btnExcluirAgn.UseVisualStyleBackColor = true;
            this.btnExcluirAgn.Click += new System.EventHandler(this.btnExcluirAgn_Click);
            // 
            // btnIncluirAgn
            // 
            this.btnIncluirAgn.Location = new System.Drawing.Point(50, 368);
            this.btnIncluirAgn.Margin = new System.Windows.Forms.Padding(4);
            this.btnIncluirAgn.Name = "btnIncluirAgn";
            this.btnIncluirAgn.Size = new System.Drawing.Size(141, 28);
            this.btnIncluirAgn.TabIndex = 20;
            this.btnIncluirAgn.Text = "Incluir";
            this.btnIncluirAgn.UseVisualStyleBackColor = true;
            this.btnIncluirAgn.Click += new System.EventHandler(this.btnIncluirAgn_Click);
            // 
            // lblEsp
            // 
            this.lblEsp.AutoSize = true;
            this.lblEsp.Location = new System.Drawing.Point(320, 142);
            this.lblEsp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEsp.Name = "lblEsp";
            this.lblEsp.Size = new System.Drawing.Size(16, 16);
            this.lblEsp.TabIndex = 24;
            this.lblEsp.Text = "...";
            // 
            // lblNomeAgend
            // 
            this.lblNomeAgend.AutoSize = true;
            this.lblNomeAgend.Location = new System.Drawing.Point(268, 202);
            this.lblNomeAgend.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNomeAgend.Name = "lblNomeAgend";
            this.lblNomeAgend.Size = new System.Drawing.Size(16, 16);
            this.lblNomeAgend.TabIndex = 25;
            this.lblNomeAgend.Text = "...";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(215, 270);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(37, 16);
            this.label8.TabIndex = 26;
            this.label8.Text = "Hora";
            // 
            // txtCRMAgend
            // 
            this.txtCRMAgend.Location = new System.Drawing.Point(73, 138);
            this.txtCRMAgend.Margin = new System.Windows.Forms.Padding(4);
            this.txtCRMAgend.MaxLength = 6;
            this.txtCRMAgend.Name = "txtCRMAgend";
            this.txtCRMAgend.Size = new System.Drawing.Size(132, 22);
            this.txtCRMAgend.TabIndex = 27;
            this.txtCRMAgend.TextChanged += new System.EventHandler(this.txtCRMAgend_TextChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agendamentoToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(426, 28);
            this.menuStrip1.TabIndex = 28;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // agendamentoToolStripMenuItem
            // 
            this.agendamentoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.agendamentoToolStripMenuItem.Name = "agendamentoToolStripMenuItem";
            this.agendamentoToolStripMenuItem.Size = new System.Drawing.Size(118, 24);
            this.agendamentoToolStripMenuItem.Text = "Agendamento";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(129, 26);
            this.menuToolStripMenuItem.Text = "Menu";
            this.menuToolStripMenuItem.Click += new System.EventHandler(this.menuToolStripMenuItem_Click);
            // 
            // txtCPFAgend
            // 
            this.txtCPFAgend.Location = new System.Drawing.Point(73, 182);
            this.txtCPFAgend.Margin = new System.Windows.Forms.Padding(4);
            this.txtCPFAgend.MaxLength = 14;
            this.txtCPFAgend.Name = "txtCPFAgend";
            this.txtCPFAgend.Size = new System.Drawing.Size(132, 22);
            this.txtCPFAgend.TabIndex = 29;
            this.txtCPFAgend.TextChanged += new System.EventHandler(this.txtCPFAgend_TextChanged);
            // 
            // txtStatusAgend
            // 
            this.txtStatusAgend.Location = new System.Drawing.Point(73, 266);
            this.txtStatusAgend.Margin = new System.Windows.Forms.Padding(4);
            this.txtStatusAgend.MaxLength = 15;
            this.txtStatusAgend.Name = "txtStatusAgend";
            this.txtStatusAgend.Size = new System.Drawing.Size(132, 22);
            this.txtStatusAgend.TabIndex = 30;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(263, 266);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(114, 22);
            this.dateTimePicker1.TabIndex = 31;
            // 
            // dtpAgend
            // 
            this.dtpAgend.Location = new System.Drawing.Point(73, 226);
            this.dtpAgend.Margin = new System.Windows.Forms.Padding(4);
            this.dtpAgend.Name = "dtpAgend";
            this.dtpAgend.Size = new System.Drawing.Size(132, 22);
            this.dtpAgend.TabIndex = 32;
            // 
            // gvAgend
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvAgend.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvAgend.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvAgend.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvAgend.Location = new System.Drawing.Point(0, 493);
            this.gvAgend.Margin = new System.Windows.Forms.Padding(4);
            this.gvAgend.Name = "gvAgend";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvAgend.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvAgend.RowHeadersWidth = 62;
            this.gvAgend.Size = new System.Drawing.Size(426, 223);
            this.gvAgend.TabIndex = 33;
            // 
            // txtCodAgend
            // 
            this.txtCodAgend.Location = new System.Drawing.Point(178, 72);
            this.txtCodAgend.Margin = new System.Windows.Forms.Padding(4);
            this.txtCodAgend.MaxLength = 8;
            this.txtCodAgend.Name = "txtCodAgend";
            this.txtCodAgend.Size = new System.Drawing.Size(132, 22);
            this.txtCodAgend.TabIndex = 35;
            // 
            // frmAgendamento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(426, 446);
            this.Controls.Add(this.txtCodAgend);
            this.Controls.Add(this.gvAgend);
            this.Controls.Add(this.dtpAgend);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.txtStatusAgend);
            this.Controls.Add(this.txtCPFAgend);
            this.Controls.Add(this.txtCRMAgend);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblNomeAgend);
            this.Controls.Add(this.lblEsp);
            this.Controls.Add(this.btnPesqGeralAgn);
            this.Controls.Add(this.btnPesqIndvAgn);
            this.Controls.Add(this.btnExcluirAgn);
            this.Controls.Add(this.btnIncluirAgn);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblCodAgend);
            this.Controls.Add(this.menuStrip1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmAgendamento";
            this.Text = "frmAgendamento";
            this.Load += new System.EventHandler(this.frmAgendamento_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAgend)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCodAgend;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnPesqGeralAgn;
        private System.Windows.Forms.Button btnPesqIndvAgn;
        private System.Windows.Forms.Button btnExcluirAgn;
        private System.Windows.Forms.Button btnIncluirAgn;
        private System.Windows.Forms.Label lblEsp;
        private System.Windows.Forms.Label lblNomeAgend;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCRMAgend;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem agendamentoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.TextBox txtCPFAgend;
        private System.Windows.Forms.TextBox txtStatusAgend;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dtpAgend;
        private System.Windows.Forms.DataGridView gvAgend;
        private System.Windows.Forms.TextBox txtCodAgend;
    }
}