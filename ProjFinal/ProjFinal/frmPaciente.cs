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
    public partial class frmPaciente : Form
    {
        ClsConexao Conexao = new ClsConexao();
        DataSet DS;
        DataTable DT;
        MySqlDataReader SDR;
        StringBuilder CmdSql = new StringBuilder();

        byte[] foto;

        public frmPaciente()
        {
            InitializeComponent();
        }

        private void frmPaciente_Load(object sender, EventArgs e)
        {
            dgvPac.AllowUserToAddRows = false;
            dgvPac.Visible = false;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            dgvPac.DataError += dgvPac_DataError;
        }
        private void AjustarAlturaGrid()
        {
            int qtdLinhas = dgvPac.Rows.Count;

            if (qtdLinhas == 0)
            {
                dgvPac.Visible = false;
                return;
            }

            dgvPac.Visible = true;

            int alturaCabecalho = dgvPac.ColumnHeadersVisible ? dgvPac.ColumnHeadersHeight : 0;
            int alturaLinhas = dgvPac.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int alturaScrollHorizontal = dgvPac.Controls.OfType<HScrollBar>().Any(h => h.Visible)
                ? SystemInformation.HorizontalScrollBarHeight
                : 0;
            int borda = dgvPac.BorderStyle == BorderStyle.None ? 0 : 2;

            dgvPac.Height = alturaCabecalho + alturaLinhas + alturaScrollHorizontal + borda + 2;
        }

        private void ChamarGrid()
        {
            dgvPac.AllowUserToAddRows = false;
            Conexao.Cmd.Parameters.Clear();
            Conexao.StrSql = "SELECT * FROM Paciente";
            DS = Conexao.RetornarDataSet();

            DT = TratarImagensNoDataTable(DS.Tables[0]);
            dgvPac.DataSource = DT;

            dgvPac.RowTemplate.Height = 65;
            foreach (DataGridViewRow row in dgvPac.Rows)
            {
                row.Height = 65;
            }

            if (dgvPac.Columns.Contains("foto_pac") && dgvPac.Columns["foto_pac"] is DataGridViewImageColumn imgCol)
            {
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            AjustarAlturaGrid();
        }

        private void LimparCampos()
        {
            txtCPF.Clear();
            txtNomePac.Clear();
            dtpNascPac.Value = DateTime.Now;
            rdbMasc.Checked = true;
            rdbFem.Checked = false;
            foto = null;
            pictureBox1.Image = null;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            txtCPF.Focus();
        }

        private Image ByteArrayToImage(byte[] byteArrayIn)
        {
            if (byteArrayIn == null || byteArrayIn.Length == 0)
                return null;

            using (MemoryStream ms = new MemoryStream(byteArrayIn))
            using (Image imgTemp = Image.FromStream(ms))
            {
                return new Bitmap(imgTemp);
            }
        }

        private void btnIncluirPac_Click(object sender, EventArgs e)
        {
            string genero = rdbMasc.Checked ? "M" : "F";

            CmdSql.Remove(0, CmdSql.Length);
            CmdSql.Append("INSERT INTO Paciente ");
            CmdSql.Append("(cpf_pac, nome_pac, nasc_pac, gen_pac, foto_pac) ");
            CmdSql.Append("VALUES ");
            CmdSql.Append("(@cpf_pac, @nome_pac, @nasc_pac, @gen_pac, @foto_pac)");

            Conexao.Cmd.Parameters.Clear();
            Conexao.Cmd.Parameters.Add("@cpf_pac", MySqlDbType.VarChar).Value = txtCPF.Text.Trim();
            Conexao.Cmd.Parameters.Add("@nome_pac", MySqlDbType.VarChar).Value = txtNomePac.Text.Trim();
            Conexao.Cmd.Parameters.Add("@nasc_pac", MySqlDbType.DateTime).Value = dtpNascPac.Value.Date;
            Conexao.Cmd.Parameters.Add("@gen_pac", MySqlDbType.VarChar).Value = genero;

            if (foto == null || foto.Length == 0)
            {
                Conexao.Cmd.Parameters.Add("@foto_pac", MySqlDbType.LongBlob).Value = DBNull.Value;
            }
            else
            {
                Conexao.Cmd.Parameters.Add("@foto_pac", MySqlDbType.LongBlob).Value = foto;
            }

            Conexao.StrSql = CmdSql.ToString();

            try
            {
                if (Conexao.ExecutarCmd() > 0)
                {
                    MessageBox.Show("inclusão com sucesso");
                    ChamarGrid();
                    LimparCampos();
                }
                else
                {
                    MessageBox.Show("Erro na inclusão");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na inclusão: " + ex.Message);
            }
        }

        private void btnExcluirPac_Click(object sender, EventArgs e)
        {
            try
            {
                CmdSql.Remove(0, CmdSql.Length);
                CmdSql.Append("DELETE FROM Paciente ");
                CmdSql.Append("WHERE cpf_pac = @cpf_pac");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.Add("@cpf_pac", MySqlDbType.VarChar).Value = txtCPF.Text.Trim();

                Conexao.StrSql = CmdSql.ToString();

                if (Conexao.ExecutarCmd() > 0)
                {
                    MessageBox.Show("excluído com sucesso");
                    ChamarGrid();
                    LimparCampos();
                }
                else
                {
                    MessageBox.Show("Paciente não encontrado");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na exclusão: " + ex.Message);
            }
        }

        private void btnPesqIndv_Click(object sender, EventArgs e)
        {
            string cpfOriginal = txtCPF.Text.Trim();
            string cpfApenasNumeros = new string(cpfOriginal.Where(char.IsDigit).ToArray());

            if (string.IsNullOrWhiteSpace(cpfOriginal))
            {
                MessageBox.Show("Digite o CPF do paciente para pesquisar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCPF.Focus();
                return;
            }

            CmdSql.Remove(0, CmdSql.Length);
            CmdSql.Append("SELECT * FROM Paciente ");
            CmdSql.Append("WHERE TRIM(cpf_pac) = @cpf_original OR TRIM(cpf_pac) = @cpf_numeros ");
            CmdSql.Append("LIMIT 1");

            Conexao.Cmd.Parameters.Clear();
            Conexao.Cmd.Parameters.Add("@cpf_original", MySqlDbType.VarChar).Value = cpfOriginal;
            Conexao.Cmd.Parameters.Add("@cpf_numeros", MySqlDbType.VarChar).Value = cpfApenasNumeros;

            Conexao.StrSql = CmdSql.ToString();

            try
            {
                using (MySqlDataReader reader = Conexao.RetornarDataReader())
                {
                    if (reader != null && reader.Read())
                    {
                        txtNomePac.Text = reader["nome_pac"].ToString();

                        if (reader["nasc_pac"] != DBNull.Value)
                        {
                            dtpNascPac.Value = Convert.ToDateTime(reader["nasc_pac"]);
                        }

                        if (reader["gen_pac"].ToString() == "M")
                        {
                            rdbMasc.Checked = true;
                        }
                        else
                        {
                            rdbFem.Checked = true;
                        }

                        pictureBox1.Image?.Dispose();
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

                        if (reader["foto_pac"] != DBNull.Value)
                        {
                            foto = (byte[])reader["foto_pac"];
                            pictureBox1.Image = ByteArrayToImage(foto);
                        }
                        else
                        {
                            foto = null;
                            pictureBox1.Image = null;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Não Localizado");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na pesquisa: " + ex.Message);
            }
        }

        bool Mostrar;
        private void btnPesqGeralPac_Click(object sender, EventArgs e)
        {
            string cpfDigitado = new string(txtCPF.Text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrWhiteSpace(cpfDigitado))
            {
                Mostrar = false;
                dgvPac.DataSource = null;
                dgvPac.Visible = false;

                MessageBox.Show("Digite o CPF do paciente para pesquisar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCPF.Focus();
                return;
            }

            if (!Mostrar)
            {
                Mostrar = true;
                this.Height = 641;
                ChamarGrid();
                dgvPac.Visible = true;
            }
            else
            {
                Mostrar = false;
                this.Height = 386;
                dgvPac.DataSource = null;
                dgvPac.Visible = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Selecione a foto do paciente";
                ofd.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foto = File.ReadAllBytes(ofd.FileName);

                    pictureBox1.Image?.Dispose();
                    pictureBox1.Image = ByteArrayToImage(foto);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private Image ImagemVazia()
        {
            Bitmap bmp = new Bitmap(1, 1);
            bmp.SetPixel(0, 0, Color.Transparent);
            return bmp;
        }

        private DataTable TratarImagensNoDataTable(DataTable dtOriginal)
        {
            if (dtOriginal == null || !dtOriginal.Columns.Contains("foto_pac"))
                return dtOriginal;  

            if (dtOriginal.Columns["foto_pac"].DataType != typeof(Image))
            {
                dtOriginal.Columns.Add("foto_obj", typeof(Image));

                foreach (DataRow row in dtOriginal.Rows)
                {
                    if (row["foto_pac"] != DBNull.Value)
                    {
                        byte[] bytesImagem = (byte[])row["foto_pac"];
                        row["foto_obj"] = ByteArrayToImage(bytesImagem) ?? ImagemVazia();
                    }
                    else
                    {
                        row["foto_obj"] = ImagemVazia();
                    }
                }

                dtOriginal.Columns.Remove("foto_pac");
                dtOriginal.Columns["foto_obj"].ColumnName = "foto_pac";
            }

            return dtOriginal;
        }

        private void dgvPac_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMenu Menu = new FrmMenu();
            Menu.Show();
            Hide();
        }
    }
}
