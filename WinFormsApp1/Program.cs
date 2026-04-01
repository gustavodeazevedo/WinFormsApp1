//namespace é uma caixa que organiza classes e outros tipos de dados relacionados.
//namespace WinFormsApp1 é o nome do namespace que contém a classe Program.
namespace WinFormsApp1
{
    //classe Program é a classe principal do aplicativo, onde a execução começa.
    internal static class Program
    {
        [STAThread]

        //O método Main() é o ponto de entrada do aplicativo.
        static void Main()
        {
            //ApplicationConfiguration.Initialize() é um método que configura as opções de inicialização do aplicativo.
            //É um método gerado automaticamente pelo Visual Studio para configurar o ambiente de execução do aplicativo
            ApplicationConfiguration.Initialize();
            //Application.Run(new Form1()) é um método que inicia o loop de mensagens do aplicativo e exibe a janela principal (Form1).
            //From1 é a classe que representa a janela principal do aplicativo.
            Application.Run(new Form1());
        }
    }
}





