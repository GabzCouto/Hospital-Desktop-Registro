using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ProjFinal
{
    public partial class frmAtendimento : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();
        DataSet DS;
        DataTable DT;

        string CodAgend = "";
        string CpfSelecionado = "";

        Dictionary<string, DataRow> Pacientes = new Dictionary<string, DataRow>();

        public frmAtendimento()
        {
            InitializeComponent();

            dgvAtendimentos.CellClick += dgvAtendimentos_CellContentClick;
            dgvAtendimentos.SelectionChanged += dgvAtendimentos_SelectionChanged;
        }

        private string SomenteNumeros(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            return new string(texto.Where(char.IsDigit).ToArray());
        }

        private string FormatarCpf(string cpfNumeros)
        {
            if (cpfNumeros.Length != 11) return cpfNumeros;
            return cpfNumeros.Substring(0, 3) + "." + cpfNumeros.Substring(3, 3) + "." +
                   cpfNumeros.Substring(6, 3) + "-" + cpfNumeros.Substring(9, 2);
        }

        private Image ByteArrayToImage(byte[] byteArrayIn)
        {
            if (byteArrayIn == null || byteArrayIn.Length == 0)
                return null;

            try
            {
                using (MemoryStream ms = new MemoryStream(byteArrayIn))
                using (Image imgTemp = Image.FromStream(ms))
                {
                    return new Bitmap(imgTemp);
                }
            }
            catch
            {
                return null;
            }
        }

        private void LimparSelecao()
        {
            CodAgend = "";
            CpfSelecionado = "";
            lblCPF.Text = "CPF:";
            lblNome.Text = "Nome:";
            lblNascimento.Text = "Nascimento:";
            txtDescricao.Clear();
            picFoto.Image?.Dispose();
            picFoto.Image = null;
        }

        private void ChamarGrid()
        {
            try
            {
                Conexao.Cmd.Parameters.Clear();
                Conexao.StrSql = @"
                    SELECT cod_agend, crm_agend, cpf_agend, data_agend, hora_agend, status_agend
                    FROM Agendamento
                    ORDER BY data_agend, hora_agend";
                DataTable dtAgend = Conexao.RetornarDataSet().Tables[0];

                Conexao.Cmd.Parameters.Clear();
                Conexao.StrSql = @"
                    SELECT id_pac, cpf_pac, nome_pac, nasc_pac, gen_pac, foto_pac
                    FROM Paciente";
                DataTable dtPac = Conexao.RetornarDataSet().Tables[0];

                Pacientes.Clear();
                foreach (DataRow p in dtPac.Rows)
                {
                    string chave = SomenteNumeros(Convert.ToString(p["cpf_pac"]));
                    if (chave != "" && !Pacientes.ContainsKey(chave))
                        Pacientes.Add(chave, p);
                }

                DT = new DataTable();
                DT.Columns.Add("Codigo", typeof(string));
                DT.Columns.Add("CPF", typeof(string));
                DT.Columns.Add("Nome", typeof(string));
                DT.Columns.Add("Nascimento", typeof(DateTime));
                DT.Columns.Add("Genero", typeof(string));
                DT.Columns.Add("CRM", typeof(string));
                DT.Columns.Add("Data", typeof(DateTime));
                DT.Columns.Add("Hora", typeof(TimeSpan));
                DT.Columns.Add("Status", typeof(string));

                foreach (DataRow ag in dtAgend.Rows)
                {
                    string cpfNum = SomenteNumeros(Convert.ToString(ag["cpf_agend"]));

                    DataRow nova = DT.NewRow();
                    nova["Codigo"] = Convert.ToString(ag["cod_agend"]).Trim();
                    nova["CPF"] = FormatarCpf(cpfNum);
                    nova["CRM"] = Convert.ToString(ag["crm_agend"]);
                    nova["Data"] = ag["data_agend"];
                    nova["Hora"] = ag["hora_agend"];
                    nova["Status"] = Convert.ToString(ag["status_agend"]);

                    if (Pacientes.TryGetValue(cpfNum, out DataRow pac))
                    {
                        nova["Nome"] = Convert.ToString(pac["nome_pac"]);
                        nova["Nascimento"] = pac["nasc_pac"];
                        nova["Genero"] = Convert.ToString(pac["gen_pac"]);
                    }
                    else
                    {
                        nova["Nome"] = "(paciente não cadastrado)";
                    }

                    DT.Rows.Add(nova);
                }

                dgvAtendimentos.DataSource = null;
                dgvAtendimentos.Columns.Clear();
                dgvAtendimentos.AutoGenerateColumns = true;
                dgvAtendimentos.Visible = true;
                dgvAtendimentos.DataSource = DT;

                dgvAtendimentos.Columns["Data"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvAtendimentos.Columns["Nascimento"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvAtendimentos.Columns["Hora"].DefaultCellStyle.Format = @"hh\:mm";

                dgvAtendimentos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvAtendimentos.Columns["CPF"].MinimumWidth = 100;
                dgvAtendimentos.Columns["Nome"].MinimumWidth = 120;
                dgvAtendimentos.RowHeadersVisible = false;

                dgvAtendimentos.ClearSelection();
                LimparSelecao();

                if (DT.Rows.Count == 0)
                {
                    MessageBox.Show("Não há agendamentos cadastrados.", "Informação",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar atendimentos: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelecionarLinha(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvAtendimentos.Rows.Count)
                return;

            DataGridViewRow linha = dgvAtendimentos.Rows[rowIndex];
            string codigo = Convert.ToString(linha.Cells["Codigo"].Value);

            if (codigo == CodAgend)
                return;

            CodAgend = codigo;
            CpfSelecionado = SomenteNumeros(Convert.ToString(linha.Cells["CPF"].Value));

            txtDescricao.Clear();
            picFoto.Image?.Dispose();
            picFoto.Image = null;

            lblCPF.Text = "CPF: " + FormatarCpf(CpfSelecionado);

            if (Pacientes.TryGetValue(CpfSelecionado, out DataRow pac))
            {
                lblNome.Text = "Nome: " + Convert.ToString(pac["nome_pac"]);

                if (pac["nasc_pac"] != DBNull.Value)
                    lblNascimento.Text = "Nascimento: " + Convert.ToDateTime(pac["nasc_pac"]).ToString("dd/MM/yyyy");
                else
                    lblNascimento.Text = "Nascimento: ";

                if (pac["foto_pac"] is byte[] bytesFoto)
                    picFoto.Image = ByteArrayToImage(bytesFoto);
            }
            else
            {
                lblNome.Text = "Nome: (paciente não cadastrado)";
                lblNascimento.Text = "Nascimento: ";
            }
        }

        private void dgvAtendimentos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SelecionarLinha(e.RowIndex);
        }

        private void dgvAtendimentos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAtendimentos.SelectedRows.Count > 0)
                SelecionarLinha(dgvAtendimentos.SelectedRows[0].Index);
        }

        private void menuToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmMenu menu = new FrmMenu();
            menu.Show();
            Hide();
        }

        private void btnAtendido_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CodAgend))
            {
                MessageBox.Show("Por favor, selecione um agendamento na tabela.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Pacientes.TryGetValue(CpfSelecionado, out DataRow pac))
            {
                string cadastrados = Pacientes.Count == 0
                    ? "(nenhum paciente cadastrado)"
                    : string.Join(", ", Pacientes.Keys.Take(10));

                MessageBox.Show(
                    "Este CPF não está cadastrado na tabela Paciente.\n\n" +
                    "CPF do agendamento: " + CpfSelecionado + "\n" +
                    "CPFs cadastrados: " + cadastrados + "\n\n" +
                    "Cadastre o paciente com esse CPF na tela de Paciente e tente de novo.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idPaciente = Convert.ToInt32(pac["id_pac"]);

                string descricaoAtend = string.IsNullOrWhiteSpace(txtDescricao.Text)
                    ? "Atendimento concluído"
                    : txtDescricao.Text.Trim();

                if (descricaoAtend.Length > 100)
                    descricaoAtend = descricaoAtend.Substring(0, 100);

                CmdSql.Clear();
                CmdSql.Append("INSERT INTO Atendimento (paciente_idpac, desc_atend) ");
                CmdSql.Append("VALUES (@id_pac, @desc_atend)");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.Add("@id_pac", MySqlDbType.Int32).Value = idPaciente;
                Conexao.Cmd.Parameters.Add("@desc_atend", MySqlDbType.VarChar).Value = descricaoAtend;
                Conexao.StrSql = CmdSql.ToString();
                Conexao.ExecutarCmd();

                CmdSql.Clear();
                CmdSql.Append("DELETE FROM Agendamento WHERE cod_agend = @cod_agend");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.Add("@cod_agend", MySqlDbType.VarChar).Value = CodAgend.Trim();
                Conexao.StrSql = CmdSql.ToString();
                Conexao.ExecutarCmd();

                MessageBox.Show("Atendimento registrado e agendamento concluído com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ChamarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao concluir o atendimento: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmAtendimento_Load_1(object sender, EventArgs e)
        {
            dgvAtendimentos.ReadOnly = true;
            dgvAtendimentos.AllowUserToAddRows = false;
            dgvAtendimentos.MultiSelect = false;
            dgvAtendimentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAtendimentos.DataError += (s, ev) => ev.ThrowException = false;
            picFoto.SizeMode = PictureBoxSizeMode.Zoom;

            lblCPF.AutoSize = true;
            lblNome.AutoSize = true;
            lblNascimento.AutoSize = true;

            ChamarGrid();
        }
    }
}