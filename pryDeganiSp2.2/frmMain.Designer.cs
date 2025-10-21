namespace pryDeganiSp2._2
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblKm = new Label();
            lblCantDias = new Label();
            BtnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            nudDistancia = new NumericUpDown();
            nudDias = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudDistancia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDias).BeginInit();
            SuspendLayout();
            // 
            // lblKm
            // 
            lblKm.AutoSize = true;
            lblKm.Location = new Point(129, 37);
            lblKm.Name = "lblKm";
            lblKm.Size = new Size(102, 20);
            lblKm.TabIndex = 0;
            lblKm.Text = "Km recorridos";
            // 
            // lblCantDias
            // 
            lblCantDias.AutoSize = true;
            lblCantDias.Location = new Point(129, 75);
            lblCantDias.Name = "lblCantDias";
            lblCantDias.Size = new Size(100, 20);
            lblCantDias.TabIndex = 1;
            lblCantDias.Text = "Cantidad dias";
            // 
            // BtnCalcular
            // 
            BtnCalcular.BackColor = Color.LightCoral;
            BtnCalcular.Location = new Point(251, 153);
            BtnCalcular.Name = "BtnCalcular";
            BtnCalcular.Size = new Size(116, 39);
            BtnCalcular.TabIndex = 2;
            BtnCalcular.Text = "Calcular";
            BtnCalcular.UseVisualStyleBackColor = false;
            BtnCalcular.Click += this.BtnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.LightCoral;
            btnLimpiar.Location = new Point(373, 153);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(116, 39);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += this.btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LightCoral;
            btnSalir.Location = new Point(495, 153);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(116, 39);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += this.btnSalir_Click;
            // 
            // nudDistancia
            // 
            nudDistancia.Location = new Point(272, 35);
            nudDistancia.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudDistancia.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDistancia.Name = "nudDistancia";
            nudDistancia.Size = new Size(75, 27);
            nudDistancia.TabIndex = 5;
            nudDistancia.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudDistancia.ValueChanged += this.nudDistancia_ValueChanged;
            // 
            // nudDias
            // 
            nudDias.Location = new Point(272, 73);
            nudDias.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudDias.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDias.Name = "nudDias";
            nudDias.Size = new Size(75, 27);
            nudDias.TabIndex = 6;
            nudDias.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudDias.ValueChanged += this.nudDias_ValueChanged;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 217);
            Controls.Add(nudDias);
            Controls.Add(nudDistancia);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(BtnCalcular);
            Controls.Add(lblCantDias);
            Controls.Add(lblKm);
            Name = "frmMain";
            Text = "Ferro Boleto";
            Load += this.frmMain_Load;
            ((System.ComponentModel.ISupportInitialize)nudDistancia).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKm;
        private Label lblCantDias;
        private Button BtnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;
        private NumericUpDown nudDistancia;
        private NumericUpDown nudDias;
    }
}
