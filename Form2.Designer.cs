namespace WinFormsAppTarea
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtTemperatura;
        private System.Windows.Forms.ComboBox cmbConversion;
        private System.Windows.Forms.Button btnConvertir;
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
            txtTemperatura = new TextBox();
            cmbConversion = new ComboBox();
            btnConvertir = new Button();
            lblResultado = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtTemperatura
            // 
            txtTemperatura.Location = new Point(50, 40);
            txtTemperatura.Name = "txtTemperatura";
            txtTemperatura.Size = new Size(120, 23);
            txtTemperatura.TabIndex = 0;
            // 
            // cmbConversion
            // 
            cmbConversion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConversion.Items.AddRange(new object[] { "Celsius a Fahrenheit", "Fahrenheit a Celsius" });
            cmbConversion.Location = new Point(200, 40);
            cmbConversion.Name = "cmbConversion";
            cmbConversion.Size = new Size(150, 23);
            cmbConversion.TabIndex = 1;
            // 
            // btnConvertir
            // 
            btnConvertir.Location = new Point(370, 40);
            btnConvertir.Name = "btnConvertir";
            btnConvertir.Size = new Size(90, 23);
            btnConvertir.TabIndex = 2;
            btnConvertir.Text = "Convertir";
            btnConvertir.UseVisualStyleBackColor = true;
            btnConvertir.Click += btnConvertir_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(50, 90);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 15);
            lblResultado.TabIndex = 3;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form2
            // 
            BackgroundImage = Properties.Resources.blue_dynamic_shape_abstract_background_suitable_for_web_and_mobile_app_backgrounds_eps_10_vector;
            ClientSize = new Size(600, 180);
            Controls.Add(txtTemperatura);
            Controls.Add(cmbConversion);
            Controls.Add(btnConvertir);
            Controls.Add(lblResultado);
            Name = "Form2";
            Text = "Conversor de Temperatura";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}