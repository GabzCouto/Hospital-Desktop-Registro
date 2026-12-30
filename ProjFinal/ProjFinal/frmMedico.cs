using MySql.Data.MySqlClient;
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
    public partial class frmMedico : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();
        DataSet DS;
        DataTable DT;
        MySqlDataReader SDR;
        public frmMedico()
        {
            InitializeComponent();
        }

        private void btnIncluirMed_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCRM.Text) ||
                    string.IsNullOrWhiteSpace(txtNomeMed.Text) ||
                    string.IsNullOrWhiteSpace(txtCell.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Por favor, preencha todos os campos obrigatórios (Código, Nome, Celular e Email).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idade = DateTime.Now.Year - dtpNascMed.Value.Year;

                if (dtpNascMed.Value.Date > DateTime.Now.AddYears(-idade))
                {
                    idade--;
                }

                int idadeMinima = 21;

                if (idade < idadeMinima)
                {
                    MessageBox.Show($"O médico deve ter pelo menos {idadeMinima} anos para ser cadastrado. Idade calculada: {idade} anos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CmdSql.Remove(0, CmdSql.Length);
                CmdSql.Append("INSERT INTO Medico (crm_med, nome_med, espec_med, cel_med, email_med, nasc_med) ");
                CmdSql.Append("VALUES (@crm_med, @nome_med, @espec_med, @cel_med, @email_med, @nasc_med)");

                Conexao.Cmd.Parameters.Clear();

                Conexao.Cmd.Parameters.AddWithValue("@crm_med", txtCRM.Text);
                Conexao.Cmd.Parameters.AddWithValue("@nome_med", txtNomeMed.Text);
                Conexao.Cmd.Parameters.AddWithValue("@cel_med", txtCell.Text);
                Conexao.Cmd.Parameters.AddWithValue("@email_med", txtEmail.Text);
                Conexao.Cmd.Parameters.AddWithValue("@espec_med", cboEsp.Text);

                Conexao.Cmd.Parameters.AddWithValue("@nasc_med", dtpNascMed.Value);

                Conexao.StrSql = CmdSql.ToString();

                Conexao.ExecutarCmd();

                MessageBox.Show("Médico registrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ChamarGrid();

                txtCRM.Clear();
                txtNomeMed.Clear();
                txtCell.Clear();
                txtEmail.Clear();
                cboEsp.SelectedIndex = -1;
                dtpNascMed.Value = DateTime.Now;
                txtCRM.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao registrar o Médico: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AjustarAlturaGridMedico()
        {
            int qtdLinhas = gvMedico.Rows.Count;

            if (qtdLinhas == 0)
            {
                gvMedico.Visible = false;
                return;
            }

            gvMedico.Visible = true;

            int alturaCabecalho = gvMedico.ColumnHeadersVisible ? gvMedico.ColumnHeadersHeight : 0;
            int alturaLinhas = gvMedico.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int alturaScrollHorizontal = gvMedico.Controls.OfType<HScrollBar>().Any(h => h.Visible)
                ? SystemInformation.HorizontalScrollBarHeight
                : 0;
            int borda = gvMedico.BorderStyle == BorderStyle.None ? 0 : 2;

            gvMedico.Height = alturaCabecalho + alturaLinhas + alturaScrollHorizontal + borda + 2;
        }

        private void ChamarGrid(string crmFiltro = null)
        {
            gvMedico.AllowUserToAddRows = false;
            Conexao.Cmd.Parameters.Clear();

            if (!string.IsNullOrWhiteSpace(crmFiltro))
            {
                Conexao.StrSql = "SELECT * FROM Medico WHERE crm_med = @crm_med";
                Conexao.Cmd.Parameters.AddWithValue("@crm_med", crmFiltro.Trim());
            }
            else
            {
                Conexao.StrSql = "SELECT * FROM Medico";
            }

            DS = Conexao.RetornarDataSet();
            DT = DS.Tables[0];
            gvMedico.DataSource = DT;

            AjustarAlturaGridMedico();
        }

        private void LimparCampos()
        {
            txtCRM.Clear();
            txtNomeMed.Clear();
            txtCell.Clear();
            txtEmail.Clear();
            cboEsp.SelectedIndex = -1;
            dtpNascMed.Value = DateTime.Now;
            txtCRM.Focus();
        }

        private void frmMedico_Load(object sender, EventArgs e)
        {
            cboEsp.Items.Clear();
            cboEsp.Items.Add("Neurociência");
            cboEsp.Items.Add("Pediatria");
            cboEsp.Items.Add("Odontologia");
            cboEsp.Items.Add("Oftalmologia");

            ChamarGrid();
        }

        private void btnExcluirMed_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCRM.Text))
                {
                    MessageBox.Show("Por favor, informe o CRM do médico que deseja excluir do sistema.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCRM.Focus();
                    return;
                }

                DialogResult resposta = MessageBox.Show("Tem certeza que deseja excluir do sistema, o médico de CRM " + txtCRM.Text.Trim() + "?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    CmdSql.Remove(0, CmdSql.Length);
                    CmdSql.Append("DELETE FROM Medico WHERE crm_med = @crm_med");

                    Conexao.Cmd.Parameters.Clear();
                    Conexao.Cmd.Parameters.AddWithValue("@crm_med", txtCRM.Text.Trim());

                    Conexao.StrSql = CmdSql.ToString();
                    Conexao.ExecutarCmd();

                    MessageBox.Show("Médico excluído do sistema com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ChamarGrid();
                    LimparCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir o Médico do Sistema: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        bool Mostrar;
        private void btnGeralMed_Click(object sender, EventArgs e)
        {
            Mostrar = !Mostrar;

            if (Mostrar)
            {
                if (string.IsNullOrWhiteSpace(txtCRM.Text))
                {
                    MessageBox.Show("Por favor, digite o CRM do médico para pesquisar.");
                    Mostrar = false;
                    return;
                }

                this.Height = 653;

                CmdSql.Remove(0, CmdSql.Length);
                CmdSql.Append("SELECT * FROM Medico ");
                CmdSql.Append("WHERE crm_med = @crm_med");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@crm_med", txtCRM.Text.Trim());
                Conexao.StrSql = CmdSql.ToString();

                try
                {
                    using (MySqlDataReader reader = Conexao.RetornarDataReader())
                    {
                        if (reader != null && reader.Read())
                        {
                            txtNomeMed.Text = reader["nome_med"].ToString();
                            cboEsp.Text = reader["espec_med"].ToString();
                            txtCell.Text = reader["cel_med"].ToString();
                            txtEmail.Text = reader["email_med"].ToString();
                            if (reader["nasc_med"] != DBNull.Value)
                            {
                                dtpNascMed.Value = Convert.ToDateTime(reader["nasc_med"]);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Médico não localizado.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao pesquisar médico: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                ChamarGrid(txtCRM.Text.Trim());
            }
            else
            {
                this.Height = 387;
                gvMedico.DataSource = null;
                gvMedico.Visible = false;
            }
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCRM.Text) ||
                    string.IsNullOrWhiteSpace(txtNomeMed.Text) ||
                    string.IsNullOrWhiteSpace(txtCell.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Por favor, informe o CRM e preencha todos os campos obrigatórios para alterar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CmdSql.Remove(0, CmdSql.Length);
                CmdSql.Append("SELECT crm_med FROM Medico WHERE crm_med = @crm_med");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@crm_med", txtCRM.Text.Trim());
                Conexao.StrSql = CmdSql.ToString();

                bool existeMedico;
                using (MySqlDataReader reader = Conexao.RetornarDataReader())
                {
                    existeMedico = reader != null && reader.Read();
                }

                if (!existeMedico)
                {
                    MessageBox.Show("Nenhum médico encontrado com este CRM para alterar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idade = DateTime.Now.Year - dtpNascMed.Value.Year;
                if (dtpNascMed.Value.Date > DateTime.Now.AddYears(-idade))
                {
                    idade--;
                }

                if (idade < 21)
                {
                    MessageBox.Show($"O médico deve ter pelo menos 21 anos. Idade calculada: {idade} anos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CmdSql.Remove(0, CmdSql.Length);
                CmdSql.Append("UPDATE Medico SET ");
                CmdSql.Append("nome_med = @nome_med, ");
                CmdSql.Append("espec_med = @espec_med, ");
                CmdSql.Append("cel_med = @cel_med, ");
                CmdSql.Append("email_med = @email_med, ");
                CmdSql.Append("nasc_med = @nasc_med ");
                CmdSql.Append("WHERE crm_med = @crm_med");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@crm_med", txtCRM.Text.Trim());
                Conexao.Cmd.Parameters.AddWithValue("@nome_med", txtNomeMed.Text.Trim());
                Conexao.Cmd.Parameters.AddWithValue("@espec_med", cboEsp.Text);
                Conexao.Cmd.Parameters.AddWithValue("@cel_med", txtCell.Text.Trim());
                Conexao.Cmd.Parameters.AddWithValue("@email_med", txtEmail.Text.Trim());
                Conexao.Cmd.Parameters.AddWithValue("@nasc_med", dtpNascMed.Value.Date);

                Conexao.StrSql = CmdSql.ToString();
                Conexao.ExecutarCmd();

                MessageBox.Show("Dados do médico alterados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ChamarGrid();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao alterar os dados do Médico: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMenu menu = new FrmMenu();
            menu.Show();
            Hide();
        }
    }
}
