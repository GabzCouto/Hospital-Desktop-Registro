using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjFinal
{
    public partial class FrmListagens : Form
    {
        ClsConexao Conexao = new ClsConexao();
        DataSet DS;
        DataTable DT;
        private int _opcaoInicial = 1;
        public FrmListagens(int opcao = 1)
        {
            InitializeComponent();
            _opcaoInicial = opcao;
        }

        private void FrmListagens_Load(object sender, EventArgs e)
        {
            dgvListagem.AllowUserToAddRows = false;
            dgvListagem.DataError += (s, ev) => ev.ThrowException = false;
            CarregarListagem(_opcaoInicial);
        }

        public void CarregarListagem(int opcao)
        {
            _opcaoInicial = opcao;
            Conexao.Cmd.Parameters.Clear();

            switch (opcao)
            {
                case 1:
                    lblTituloListagem.Text = "Listagens - 1. Médico";
                    Conexao.StrSql = @"
                        SELECT
                            crm_med AS CRM,
                            nome_med AS Nome,
                            espec_med AS Espec,
                            cel_med AS Celular
                        FROM Medico
                        ORDER BY nome_med";
                    DS = Conexao.RetornarDataSet();
                    DT = DS.Tables[0];
                    dgvListagem.DataSource = DT;
                    break;

                case 2:
                    lblTituloListagem.Text = "Listagens - 2. Paciente";
                    Conexao.StrSql = @"
                        SELECT
                            cpf_pac AS CPF,
                            nome_pac AS Nome,
                            nasc_pac AS Nasc,
                            foto_pac AS Foto,
                            gen_pac AS Genero
                        FROM Paciente
                        ORDER BY nome_pac";
                    DS = Conexao.RetornarDataSet();
                    DT = FormatarPacientes(DS.Tables[0]);
                    dgvListagem.DataSource = DT;

                    dgvListagem.RowTemplate.Height = 80;
                    foreach (DataGridViewRow row in dgvListagem.Rows)
                    {
                        row.Height = 80;
                    }

                    if (dgvListagem.Columns.Contains("Foto") && dgvListagem.Columns["Foto"] is DataGridViewImageColumn imgCol)
                    {
                        imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                        imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    break;

                case 3:
                    lblTituloListagem.Text = "Listagens - 3. Agendamento";
                    Conexao.StrSql = @"
                        SELECT
                            a.cod_agend AS `Cod. Ag`,
                            COALESCE(m.nome_med, '') AS `Nome Médico`,
                            COALESCE(m.espec_med, '') AS Espec,
                            CONCAT(
                                DATE_FORMAT(a.data_agend, '%d/%m/%Y'),
                                ' - ',
                                TIME_FORMAT(a.hora_agend, '%H:%i')
                            ) AS `Data - Hora`
                        FROM Agendamento a
                        LEFT JOIN Medico m
                            ON m.id_med = a.medico_idmed
                            OR m.crm_med = a.crm_agend
                        ORDER BY a.data_agend, a.hora_agend";
                    DS = Conexao.RetornarDataSet();
                    DT = DS.Tables[0];
                    dgvListagem.DataSource = DT;
                    break;

                case 4:
                    lblTituloListagem.Text = "Listagens - 4. Atendimentos por ordem";
                    Conexao.StrSql = @"
                        SELECT
                            atend.id_atend AS ID,
                            COALESCE(p.nome_pac, '') AS Paciente,
                            atend.desc_atend AS Descricao
                        FROM Atendimento atend
                        LEFT JOIN Paciente p ON p.id_pac = atend.paciente_idpac
                        ORDER BY atend.id_atend ASC";
                    DS = Conexao.RetornarDataSet();
                    DT = DS.Tables[0];
                    dgvListagem.DataSource = DT;
                    break;

                case 5:
                    lblTituloListagem.Text = "Listagens - 5. Especialidade Médica por ordem";
                    Conexao.StrSql = @"
                        SELECT
                            espec_med AS Especialidade,
                            crm_med AS CRM,
                            nome_med AS Medico
                        FROM Medico
                        ORDER BY espec_med ASC, nome_med ASC";
                    DS = Conexao.RetornarDataSet();
                    DT = DS.Tables[0];
                    dgvListagem.DataSource = DT;
                    break;

                case 6:
                    lblTituloListagem.Text = "Listagens - 6. Quantidade de atendimento mensal";
                    Conexao.StrSql = @"
                        SELECT
                            DATE_FORMAT(data_agend, '%Y-%m') AS `Ano-Mes`,
                            COUNT(*) AS Quantidade
                        FROM Agendamento
                        WHERE data_agend IS NOT NULL
                        GROUP BY DATE_FORMAT(data_agend, '%Y-%m')
                        ORDER BY `Ano-Mes` ASC";
                    DS = Conexao.RetornarDataSet();
                    DT = DS.Tables[0];
                    dgvListagem.DataSource = DT;
                    break;
            }

            AjustarTamanhoGrid();
        }

        private DataTable FormatarPacientes(DataTable dtOriginal)
        {
            DataTable dtFormatado = new DataTable();
            dtFormatado.Columns.Add("CPF", typeof(string));
            dtFormatado.Columns.Add("Nome", typeof(string));
            dtFormatado.Columns.Add("Nasc", typeof(string));
            dtFormatado.Columns.Add("Foto", typeof(Image));
            dtFormatado.Columns.Add("Genero", typeof(string));
            dtFormatado.Columns.Add("Extenso", typeof(string));

            CultureInfo ptBr = new CultureInfo("pt-BR");

            foreach (DataRow row in dtOriginal.Rows)
            {
                string cpf = row["CPF"]?.ToString() ?? "";
                string nome = row["Nome"]?.ToString() ?? "";
                string genero = row["Genero"]?.ToString() ?? "";
                string dataCurta = "";
                string dataExtenso = "";

                if (row["Nasc"] != DBNull.Value)
                {
                    DateTime dtNasc = Convert.ToDateTime(row["Nasc"]);
                    dataCurta = dtNasc.ToString("dd/MM/yyyy", ptBr);
                    dataExtenso = dtNasc.ToString("d 'de' MMMM 'de' yyyy", ptBr);
                }

                Image img = ImagemVazia();
                if (row["Foto"] != DBNull.Value)
                {
                    img = ByteArrayToImage((byte[])row["Foto"]) ?? ImagemVazia();
                }

                dtFormatado.Rows.Add(cpf, nome, dataCurta, img, genero, dataExtenso);
            }

            return dtFormatado;
        }
        private Image ByteArrayToImage(byte[] byteArrayIn)
        {
            if (byteArrayIn == null || byteArrayIn.Length == 0) return null;
            using (MemoryStream ms = new MemoryStream(byteArrayIn))
            using (Image imgTemp = Image.FromStream(ms))
            {
                return new Bitmap(imgTemp);
            }
        }

        private Image ImagemVazia()
        {
            Bitmap bmp = new Bitmap(1, 1);
            bmp.SetPixel(0, 0, Color.Transparent);
            return bmp;
        }

        private void AjustarTamanhoGrid()
        {
            int qtdLinhas = dgvListagem.Rows.Count;
            if (qtdLinhas == 0)
            {
                dgvListagem.Visible = false;
                return;
            }

            dgvListagem.Visible = true;
            dgvListagem.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            if (dgvListagem.Columns.Contains("Foto"))
            {
                dgvListagem.Columns["Foto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvListagem.Columns["Foto"].Width = 85;
            }

            int larguraColunas = dgvListagem.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .Sum(c => c.Width);

            int larguraCabecalhoLinha = dgvListagem.RowHeadersVisible ? dgvListagem.RowHeadersWidth : 0;
            int larguraScrollVertical = dgvListagem.Controls.OfType<VScrollBar>().Any(v => v.Visible)
                ? SystemInformation.VerticalScrollBarWidth
                : 0;
            int bordaLados = dgvListagem.BorderStyle == BorderStyle.None ? 0 : 2;

            int larguraMaxima = Math.Max(200, this.ClientSize.Width - dgvListagem.Left - 20);
            dgvListagem.Width = Math.Min(larguraColunas + larguraCabecalhoLinha + larguraScrollVertical + bordaLados + 2, larguraMaxima);

            int alturaCabecalho = dgvListagem.ColumnHeadersVisible ? dgvListagem.ColumnHeadersHeight : 0;
            int alturaLinhas = dgvListagem.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int alturaScrollHorizontal = dgvListagem.Controls.OfType<HScrollBar>().Any(h => h.Visible)
                ? SystemInformation.HorizontalScrollBarHeight
                : 0;
            int bordaTopoBaixo = dgvListagem.BorderStyle == BorderStyle.None ? 0 : 2;

            dgvListagem.Height = alturaCabecalho + alturaLinhas + alturaScrollHorizontal + bordaTopoBaixo + 2;
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMenu Menu = new FrmMenu();
            Menu.Show();
            this.Hide();
        }

        private void médicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CarregarListagem(1);
        }

        private void pacienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CarregarListagem(2);
        }

        private void agendamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CarregarListagem(3);
        }

        private void atendimentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CarregarListagem(4);
        }

        private void quantAtendimentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CarregarListagem(5);
        }

        private void quantAtendimentosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CarregarListagem(6);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
