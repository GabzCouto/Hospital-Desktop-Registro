using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjFinal
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void médicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMedico Medico = new frmMedico();
            Medico.Show();
            Hide();

        }

        private void pacienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPaciente Paciente = new frmPaciente();
            Paciente.Show();
            Hide();
        }

        private void agendamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAgendamento Agendamento = new frmAgendamento();
            Agendamento.Show();
            Hide();
        }

        private void atendimentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAtendimento Atendimento = new frmAtendimento();
            Atendimento.Show();
            Hide();
        }

        private void médicoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmListagens listMed = new FrmListagens(1);
            listMed.Show();
            Hide();
        }

        private void pacienteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmListagens listPac = new FrmListagens(2);
            listPac.Show();
            Hide();
        }

        private void agendamentoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmListagens listAgend = new FrmListagens(3);
            listAgend.Show();
            Hide();
        }

        private void atendimentoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmListagens listAtend = new FrmListagens(4);
            listAtend.Show();
            Hide();
        }

        private void especialidadeMédicaPorOrdemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmListagens listEspec = new FrmListagens(5);
            listEspec.Show();
            Hide();
        }

        private void quantidadeDeAtendimentoMenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmListagens listQuant = new FrmListagens(6);
            listQuant.Show();
            Hide();
        }
    }
}
