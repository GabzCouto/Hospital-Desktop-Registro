using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjFinal
{
    public partial class frmAgendamento : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();
        DataSet DS;
        DataTable DT;
        MySqlDataReader SDR;
        
        public frmAgendamento()
        {
            InitializeComponent();
        }

        private void ConfigurarDateTimePickers()
        {
            dtpAgend.Format = DateTimePickerFormat.Short;
            dtpAgend.ShowUpDown = false;

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "HH:mm";
            dateTimePicker1.ShowUpDown = true;
        }
        private void DefinirHoraNoPicker(object valorHora)
        {
            if (valorHora == null || valorHora == DBNull.Value)
            {
                dateTimePicker1.Value = DateTime.Today;
                return;
            }

            if (valorHora is TimeSpan ts)
            {
                dateTimePicker1.Value = DateTime.Today.Add(ts);
            }
            else if (valorHora is DateTime dt)
            {
                dateTimePicker1.Value = DateTime.Today.Add(dt.TimeOfDay);
            }
            else if (TimeSpan.TryParse(valorHora.ToString(), out TimeSpan parsedTs))
            {
                dateTimePicker1.Value = DateTime.Today.Add(parsedTs);
            }
            else if (DateTime.TryParse(valorHora.ToString(), out DateTime parsedDt))
            {
                dateTimePicker1.Value = DateTime.Today.Add(parsedDt.TimeOfDay);
            }
        }

        private void frmAgendamento_Load(object sender, EventArgs e)
        {
            gvAgend.AllowUserToAddRows = false;
            gvAgend.RowHeadersVisible = false;
            ConfigurarDateTimePickers();
            ChamarGrid();
        }

        private void btnExcluirAgn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCodAgend.Text))
                {
                    MessageBox.Show("Informe o código do agendamento que deseja excluir",
                        "Aviso", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtCodAgend.Focus();
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Tem certeza que deseja excluir este agendamento?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    CmdSql.Clear();
                    CmdSql.Append("DELETE FROM Agendamento WHERE cod_agend = @cod_agend");

                    Conexao.Cmd.Parameters.Clear();
                    Conexao.Cmd.Parameters.AddWithValue("@cod_agend", txtCodAgend.Text.Trim());

                    Conexao.StrSql = CmdSql.ToString();
                    Conexao.ExecutarCmd();

                    MessageBox.Show("Agendamento excluído com sucesso!!!",
                        "Sucesso", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ChamarGrid();
                    LimparCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir agendamento: " + ex.Message,
                    "Erro", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnIncluirAgn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCRMAgend.Text) ||
                    string.IsNullOrWhiteSpace(txtStatusAgend.Text) ||
                    string.IsNullOrWhiteSpace(txtCPFAgend.Text) ||
                    string.IsNullOrWhiteSpace(txtCodAgend.Text))
                {
                    MessageBox.Show("Preencha todos os campos obrigatórios",
                        "Aviso", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                object idMedObj = null;
                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@crm_busca", txtCRMAgend.Text.Trim());
                Conexao.StrSql = "SELECT id_med FROM Medico WHERE crm_med = @crm_busca LIMIT 1";
                using (MySqlDataReader readerMed = Conexao.RetornarDataReader())
                {
                    if (readerMed != null && readerMed.Read() && readerMed["id_med"] != DBNull.Value)
                    {
                        idMedObj = readerMed["id_med"];
                    }
                }

                CmdSql.Clear();
                CmdSql.Append("INSERT INTO Agendamento ");
                CmdSql.Append("(medico_idmed, crm_agend, status_agend, cpf_agend, ");
                CmdSql.Append("cod_agend, data_agend, hora_agend) ");
                CmdSql.Append("VALUES ");
                CmdSql.Append("(@medico_idmed, @crm_agend, @status_agend, @cpf_agend, ");
                CmdSql.Append("@cod_agend, @data_agend, @hora_agend)");

                string cpfLimpo = new string(txtCPFAgend.Text.Where(char.IsDigit).ToArray());

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@medico_idmed", idMedObj ?? DBNull.Value);
                Conexao.Cmd.Parameters.AddWithValue("@crm_agend", txtCRMAgend.Text.Trim());
                Conexao.Cmd.Parameters.AddWithValue("@status_agend", txtStatusAgend.Text.Trim());
                Conexao.Cmd.Parameters.AddWithValue("@cpf_agend", cpfLimpo);
                Conexao.Cmd.Parameters.AddWithValue("@cod_agend", txtCodAgend.Text.Trim());
                Conexao.Cmd.Parameters.AddWithValue("@data_agend", dtpAgend.Value.Date);
                Conexao.Cmd.Parameters.AddWithValue("@hora_agend", dateTimePicker1.Value.TimeOfDay);

                Conexao.StrSql = CmdSql.ToString();
                Conexao.ExecutarCmd();

                MessageBox.Show("Agendamento efetuado com sucesso!!!",
                    "Sucesso", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ChamarGrid();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao efetuar o agendamento: " + ex.Message,
                    "Erro", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void AjustarAlturaGridAgend()
        {
            int qtdLinhas = gvAgend.Rows.Count;

            if (qtdLinhas == 0)
            {
                gvAgend.Visible = false;
                return;
            }

            gvAgend.Visible = true;
            gvAgend.AllowUserToAddRows = false;
            gvAgend.RowHeadersVisible = false;

            int alturaCabecalho = gvAgend.ColumnHeadersVisible ? gvAgend.ColumnHeadersHeight : 0;
            int alturaLinhas = gvAgend.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int alturaScrollHorizontal = gvAgend.Controls.OfType<HScrollBar>().Any(h => h.Visible)
                ? SystemInformation.HorizontalScrollBarHeight
                : 0;
            int borda = gvAgend.BorderStyle == BorderStyle.None ? 0 : 2;

            gvAgend.Height = alturaCabecalho + alturaLinhas + alturaScrollHorizontal + borda;
        }

        private void ChamarGrid(string codFiltro = null)
        {
            gvAgend.AllowUserToAddRows = false;
            gvAgend.RowHeadersVisible = false;
            Conexao.Cmd.Parameters.Clear();

            if (!string.IsNullOrWhiteSpace(codFiltro))
            {
                Conexao.StrSql = "SELECT * FROM Agendamento WHERE cod_agend = @cod_agend";
                Conexao.Cmd.Parameters.AddWithValue("@cod_agend", codFiltro.Trim());
            }
            else
            {
                Conexao.StrSql = "SELECT * FROM Agendamento";
            }

            DS = Conexao.RetornarDataSet();
            DT = DS.Tables[0];
            gvAgend.DataSource = DT;

            AjustarAlturaGridAgend();
        }

        private void LimparCampos()
        {
            txtCodAgend.Clear();
            txtCRMAgend.Clear();
            txtCPFAgend.Clear();
            txtStatusAgend.Clear();

            lblNomeAgend.Text = "...";
            lblEsp.Text = "...";

            ConfigurarDateTimePickers();
            dtpAgend.Value = DateTime.Today;
            dateTimePicker1.Value = DateTime.Today;

            txtCodAgend.Focus();
        }

        bool Mostrar;
        private void btnPesqGeralAgn_Click(object sender, EventArgs e)
        {
            Mostrar = !Mostrar;

            if (Mostrar)
            {
                this.Height = 765;
                ChamarGrid();
            }
            else
            {
                this.Height = 401;
                gvAgend.DataSource = null;
                gvAgend.Visible = false;
            }
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMenu menu = new FrmMenu();
            menu.Show();
            Hide();
        }

        private void txtCRMAgend_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCRMAgend.Text))
            {
                lblNomeAgend.Text = "...";
                lblEsp.Text = "...";
                return;
            }

            try
            {
                CmdSql.Clear();
                CmdSql.Append("SELECT nome_med, espec_med FROM Medico ");
                CmdSql.Append("WHERE crm_med = @crm_med");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@crm_med", txtCRMAgend.Text.Trim());
                Conexao.StrSql = CmdSql.ToString();

                using (MySqlDataReader reader = Conexao.RetornarDataReader())
                {
                    if (reader != null && reader.Read())
                    {
                        lblNomeAgend.Text = reader["nome_med"].ToString();
                        lblEsp.Text = reader["espec_med"].ToString();
                    }
                    else
                    {
                        lblNomeAgend.Text = "Médico não encontrado";
                        lblEsp.Text = "...";
                    }
                }
            }
            catch
            {
                lblNomeAgend.Text = "...";
                lblEsp.Text = "...";
            }
        }

        private void btnPesqIndvAgn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCodAgend.Text))
                {
                    MessageBox.Show("Digite o código do agendamento para pesquisar",
                        "Aviso", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtCodAgend.Focus();
                    return;
                }

                CmdSql.Clear();
                CmdSql.Append("SELECT * FROM Agendamento ");
                CmdSql.Append("WHERE cod_agend = @cod_agend");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@cod_agend", txtCodAgend.Text.Trim());
                Conexao.StrSql = CmdSql.ToString();

                DS = Conexao.RetornarDataSet();
                DT = DS.Tables[0];

                if (DT.Rows.Count > 0)
                {
                    ConfigurarDateTimePickers();
                    DataRow row = DT.Rows[0];

                    txtCodAgend.Text = row["cod_agend"].ToString();
                    txtCRMAgend.Text = row["crm_agend"].ToString();
                    txtCPFAgend.Text = row["cpf_agend"].ToString();
                    txtStatusAgend.Text = row["status_agend"].ToString();

                    if (row["data_agend"] != DBNull.Value)
                    {
                        dtpAgend.Value = Convert.ToDateTime(row["data_agend"]).Date;
                    }

                    DefinirHoraNoPicker(row["hora_agend"]);

                    gvAgend.DataSource = DT;
                    AjustarAlturaGridAgend();
                }
                else
                {
                    MessageBox.Show("Nenhum agendamento encontrado com este código",
                        "Não encontrado", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao pesquisar agendamento: " + ex.Message,
                    "Erro", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtCPFAgend_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
