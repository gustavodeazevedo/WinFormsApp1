//Arquivo Form1.Designer.cs é um arquivo gerado automaticamente pelo Visual Studio para definir a interface gráfica do formulário.
namespace WinFormsApp1
{
    //classe utilizada para criar a interface gráfica do formulário
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
        private void InitializeComponent()
        {
            labelResultado = new Label();
            txtDia = new TextBox();
            lblDia = new Label();
            lblDiaSemana = new Label();
            btnVerificar = new Button();
            btnFechar = new Button();
            SuspendLayout();
            // 
            // labelResultado
            // 
            labelResultado.AutoSize = true;
            labelResultado.Location = new Point(247, 222);
            labelResultado.Name = "labelResultado";
            labelResultado.Size = new Size(0, 20);
            labelResultado.TabIndex = 2;
            // 
            // txtDia
            // 
            txtDia.Location = new Point(408, 22);
            txtDia.Name = "txtDia";
            txtDia.Size = new Size(50, 27);
            txtDia.TabIndex = 0;
            txtDia.TextChanged += txtDia_TextChanged;
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDia.ForeColor = Color.Red;
            lblDia.Location = new Point(134, 22);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(248, 28);
            lblDia.TabIndex = 4;
            lblDia.Text = "Digite o número do dia:";
            // 
            // lblDiaSemana
            // 
            lblDiaSemana.AutoSize = true;
            lblDiaSemana.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiaSemana.ForeColor = Color.RoyalBlue;
            lblDiaSemana.Location = new Point(306, 76);
            lblDiaSemana.Name = "lblDiaSemana";
            lblDiaSemana.Size = new Size(12, 28);
            lblDiaSemana.TabIndex = 5;
            lblDiaSemana.Text = "\r\n";
            lblDiaSemana.TextAlign = ContentAlignment.MiddleCenter;
            lblDiaSemana.Click += lblDiaSemana_Click;
            // 
            // btnVerificar
            // 
            btnVerificar.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnVerificar.Location = new Point(209, 142);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(94, 29);
            btnVerificar.TabIndex = 1;
            btnVerificar.Text = "Verificar";
            btnVerificar.UseVisualStyleBackColor = true;
            btnVerificar.Click += btnVerificar_Click;
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(327, 142);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(94, 29);
            btnFechar.TabIndex = 2;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(659, 465);
            ControlBox = false;
            Controls.Add(btnFechar);
            Controls.Add(btnVerificar);
            Controls.Add(lblDiaSemana);
            Controls.Add(lblDia);
            Controls.Add(txtDia);
            Controls.Add(labelResultado);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Seleciona dia";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelResultado;
        private TextBox txtDia;
        private Label lblDia;
        private Label lblDiaSemana;
        private Button btnVerificar;
        private Button btnFechar;
    }
}
