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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void medicoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void médicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMedico Medico = new frmMedico();
            Medico.Show();

        }

        private void pacienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPaciente Paciente = new frmPaciente();
            Paciente.Show();
        }

        private void agendamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAgendamento Agendamento = new frmAgendamento();
            Agendamento.Show();
        }

        private void atendimentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAtendimento Atendimento = new frmAtendimento();
            Atendimento.Show();
        }
    }
}
