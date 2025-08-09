    namespace WinFormsAppTarea
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNumero1;
        private System.Windows.Forms.TextBox txtNumero2;
        private System.Windows.Forms.Button btnSumar;
        private System.Windows.Forms.Button btnRestar;
        private System.Windows.Forms.Button btnMultiplicar;
        private System.Windows.Forms.Button btnDividir;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtNumero1 = new TextBox();
            txtNumero2 = new TextBox();
            btnSumar = new Button();
            btnRestar = new Button();
            btnMultiplicar = new Button();
            btnDividir = new Button();
            lblResultado = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtNumero1
            // 
            txtNumero1.Location = new Point(50, 40);
            txtNumero1.Name = "txtNumero1";
            txtNumero1.Size = new Size(100, 23);
            txtNumero1.TabIndex = 0;
            txtNumero1.TextChanged += txtNumero1_TextChanged;
            // 
            // txtNumero2
            // 
            txtNumero2.Location = new Point(200, 40);
            txtNumero2.Name = "txtNumero2";
            txtNumero2.Size = new Size(100, 23);
            txtNumero2.TabIndex = 1;
            // 
            // btnSumar
            // 
            btnSumar.Location = new Point(50, 90);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(50, 30);
            btnSumar.TabIndex = 2;
            btnSumar.Text = "+";
            btnSumar.UseVisualStyleBackColor = true;
            btnSumar.Click += btnSumar_Click;
            // 
            // btnRestar
            // 
            btnRestar.Location = new Point(110, 90);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(50, 30);
            btnRestar.TabIndex = 3;
            btnRestar.Text = "-";
            btnRestar.UseVisualStyleBackColor = true;
            btnRestar.Click += btnRestar_Click;
            // 
            // btnMultiplicar
            // 
            btnMultiplicar.Location = new Point(170, 90);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(50, 30);
            btnMultiplicar.TabIndex = 4;
            btnMultiplicar.Text = "×";
            btnMultiplicar.UseVisualStyleBackColor = true;
            btnMultiplicar.Click += btnMultiplicar_Click;
            // 
            // btnDividir
            // 
            btnDividir.Location = new Point(230, 90);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(50, 30);
            btnDividir.TabIndex = 5;
            btnDividir.Text = "÷";
            btnDividir.UseVisualStyleBackColor = true;
            btnDividir.Click += btnDividir_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(50, 140);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 15);
            lblResultado.TabIndex = 6;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form3
            // 
            BackgroundImage = Properties.Resources.blue_dynamic_shape_abstract_background_suitable_for_web_and_mobile_app_backgrounds_eps_10_vector;
            ClientSize = new Size(350, 200);
            Controls.Add(txtNumero1);
            Controls.Add(txtNumero2);
            Controls.Add(btnSumar);
            Controls.Add(btnRestar);
            Controls.Add(btnMultiplicar);
            Controls.Add(btnDividir);
            Controls.Add(lblResultado);
            Name = "Form3";
            Text = "Calculadora 4 Operaciones";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}