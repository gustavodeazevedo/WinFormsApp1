// caixa WinFormsApp1 é o namespace que contém a classe Form1, que é a janela principal do aplicativo.
namespace WinFormsApp1
{
    // classe Form1 é a classe que representa a janela principal do aplicativo.
    // classe Form1 herda da classe Form, que é a classe base para todas as janelas do Windows Forms.
    // essa herança possui as funcionalidades básicas de uma janela, como exibição, manipulação de eventos, etc.
    public partial class Form1 : Form
    {
        // construtor da classe Form1.
        public Form1()
        // método do visual studio para inicializar os componentes da interface gráfica do formulário.
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblDiaSemana.ResetText();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDia.Text, out int dia))
            {
                lblDiaSemana.Text = "Entrada inválida";
                // limpa o campo
                txtDia.Clear();
                //Volta o foco
                txtDia.Focus();
                txtDia.SelectAll();
                return;
            }

            if (dia < 1 || dia > 7)
            {
                lblDiaSemana.Text = "Dia inválido";
                // limpa o campo
                txtDia.Clear();
                // volta o foco
                txtDia.Focus();
                return;
            }

            switch (dia)
            {
                case 1: lblDiaSemana.Text = "Domingo"; break;
                case 2: lblDiaSemana.Text = "Segunda-feira"; break;
                case 3: lblDiaSemana.Text = "Terça-feira"; break;
                case 4: lblDiaSemana.Text = "Quarta-feira"; break;
                case 5: lblDiaSemana.Text = "Quinta-feira"; break;
                case 6: lblDiaSemana.Text = "Sexta-feira"; break;
                case 7: lblDiaSemana.Text = "Sábado"; break;
                default: lblDiaSemana.Text = "Dia inválido"; break;
            }

            // define se é dia útil ou fim de semana
            var tipoDia = dia == 1 || dia == 7 ? "Fim de semana" : "Dia útil";
            lblDiaSemana.Text = $"{lblDiaSemana.Text} - {tipoDia}";
            // limpa o campo
            txtDia.Clear();
            // volta o foco
            txtDia.Focus();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
            // ou Application.Exit();
        }

        private void lblDiaSemana_Click(object sender, EventArgs e)
        {
         
        }

        private void txtDia_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
