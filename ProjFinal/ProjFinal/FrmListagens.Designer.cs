namespace ProjFinal
{
    partial class FrmListagens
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.médicoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pacienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agendamentoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.atendimentoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quantAtendimentosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quantAtendimentosToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTituloListagem = new System.Windows.Forms.Label();
            this.dgvListagem = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListagem)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem,
            this.médicoToolStripMenuItem,
            this.pacienteToolStripMenuItem,
            this.agendamentoToolStripMenuItem,
            this.atendimentoToolStripMenuItem,
            this.quantAtendimentosToolStripMenuItem,
            this.quantAtendimentosToolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(622, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
            this.menuToolStripMenuItem.Text = "Menu";
            this.menuToolStripMenuItem.Click += new System.EventHandler(this.menuToolStripMenuItem_Click);
            // 
            // médicoToolStripMenuItem
            // 
            this.médicoToolStripMenuItem.Name = "médicoToolStripMenuItem";
            this.médicoToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.médicoToolStripMenuItem.Text = "Médico";
            this.médicoToolStripMenuItem.Click += new System.EventHandler(this.médicoToolStripMenuItem_Click);
            // 
            // pacienteToolStripMenuItem
            // 
            this.pacienteToolStripMenuItem.Name = "pacienteToolStripMenuItem";
            this.pacienteToolStripMenuItem.Size = new System.Drawing.Size(64, 20);
            this.pacienteToolStripMenuItem.Text = "Paciente";
            this.pacienteToolStripMenuItem.Click += new System.EventHandler(this.pacienteToolStripMenuItem_Click);
            // 
            // agendamentoToolStripMenuItem
            // 
            this.agendamentoToolStripMenuItem.Name = "agendamentoToolStripMenuItem";
            this.agendamentoToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.agendamentoToolStripMenuItem.Text = "Agendamento";
            this.agendamentoToolStripMenuItem.Click += new System.EventHandler(this.agendamentoToolStripMenuItem_Click);
            // 
            // atendimentoToolStripMenuItem
            // 
            this.atendimentoToolStripMenuItem.Name = "atendimentoToolStripMenuItem";
            this.atendimentoToolStripMenuItem.Size = new System.Drawing.Size(89, 20);
            this.atendimentoToolStripMenuItem.Text = "Atendimento";
            this.atendimentoToolStripMenuItem.Click += new System.EventHandler(this.atendimentoToolStripMenuItem_Click);
            // 
            // quantAtendimentosToolStripMenuItem
            // 
            this.quantAtendimentosToolStripMenuItem.Name = "quantAtendimentosToolStripMenuItem";
            this.quantAtendimentosToolStripMenuItem.Size = new System.Drawing.Size(120, 20);
            this.quantAtendimentosToolStripMenuItem.Text = "Med. Especialidade";
            this.quantAtendimentosToolStripMenuItem.Click += new System.EventHandler(this.quantAtendimentosToolStripMenuItem_Click);
            // 
            // quantAtendimentosToolStripMenuItem1
            // 
            this.quantAtendimentosToolStripMenuItem1.Name = "quantAtendimentosToolStripMenuItem1";
            this.quantAtendimentosToolStripMenuItem1.Size = new System.Drawing.Size(133, 20);
            this.quantAtendimentosToolStripMenuItem1.Text = "Quant. Atendimentos";
            this.quantAtendimentosToolStripMenuItem1.Click += new System.EventHandler(this.quantAtendimentosToolStripMenuItem1_Click);
            // 
            // lblTituloListagem
            // 
            this.lblTituloListagem.AutoSize = true;
            this.lblTituloListagem.Location = new System.Drawing.Point(10, 49);
            this.lblTituloListagem.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTituloListagem.Name = "lblTituloListagem";
            this.lblTituloListagem.Size = new System.Drawing.Size(35, 13);
            this.lblTituloListagem.TabIndex = 1;
            this.lblTituloListagem.Text = "label1";
            // 
            // dgvListagem
            // 
            this.dgvListagem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListagem.Location = new System.Drawing.Point(9, 120);
            this.dgvListagem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvListagem.Name = "dgvListagem";
            this.dgvListagem.RowHeadersWidth = 51;
            this.dgvListagem.RowTemplate.Height = 24;
            this.dgvListagem.Size = new System.Drawing.Size(602, 228);
            this.dgvListagem.TabIndex = 2;
            // 
            // FrmListagens
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(622, 366);
            this.Controls.Add(this.dgvListagem);
            this.Controls.Add(this.lblTituloListagem);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmListagens";
            this.Text = "FrmListagens";
            this.Load += new System.EventHandler(this.FrmListagens_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListagem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem médicoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pacienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agendamentoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem atendimentoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quantAtendimentosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quantAtendimentosToolStripMenuItem1;
        private System.Windows.Forms.Label lblTituloListagem;
        private System.Windows.Forms.DataGridView dgvListagem;
    }
}