namespace Calculadora
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.rbtnAdicao = new System.Windows.Forms.RadioButton();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.rbtnSubtracao = new System.Windows.Forms.RadioButton();
            this.rbtnMultiplicacao = new System.Windows.Forms.RadioButton();
            this.rbtnDivisao = new System.Windows.Forms.RadioButton();
            this.lblResultado = new System.Windows.Forms.Label();
            this.txbNumero2 = new System.Windows.Forms.TextBox();
            this.txbNumero1 = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // rbtnAdicao
            // 
            this.rbtnAdicao.AutoSize = true;
            this.rbtnAdicao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnAdicao.Location = new System.Drawing.Point(12, 38);
            this.rbtnAdicao.Name = "rbtnAdicao";
            this.rbtnAdicao.Size = new System.Drawing.Size(36, 24);
            this.rbtnAdicao.TabIndex = 0;
            this.rbtnAdicao.TabStop = true;
            this.rbtnAdicao.Text = "+";
            this.rbtnAdicao.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(12, 268);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(100, 28);
            this.btnCalcular.TabIndex = 1;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // rbtnSubtracao
            // 
            this.rbtnSubtracao.AutoSize = true;
            this.rbtnSubtracao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnSubtracao.Location = new System.Drawing.Point(12, 81);
            this.rbtnSubtracao.Name = "rbtnSubtracao";
            this.rbtnSubtracao.Size = new System.Drawing.Size(32, 24);
            this.rbtnSubtracao.TabIndex = 2;
            this.rbtnSubtracao.TabStop = true;
            this.rbtnSubtracao.Text = "-";
            this.rbtnSubtracao.UseVisualStyleBackColor = true;
            // 
            // rbtnMultiplicacao
            // 
            this.rbtnMultiplicacao.AutoSize = true;
            this.rbtnMultiplicacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnMultiplicacao.Location = new System.Drawing.Point(12, 124);
            this.rbtnMultiplicacao.Name = "rbtnMultiplicacao";
            this.rbtnMultiplicacao.Size = new System.Drawing.Size(33, 24);
            this.rbtnMultiplicacao.TabIndex = 3;
            this.rbtnMultiplicacao.TabStop = true;
            this.rbtnMultiplicacao.Text = "*";
            this.rbtnMultiplicacao.UseVisualStyleBackColor = true;
            // 
            // rbtnDivisao
            // 
            this.rbtnDivisao.AutoSize = true;
            this.rbtnDivisao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnDivisao.Location = new System.Drawing.Point(12, 162);
            this.rbtnDivisao.Name = "rbtnDivisao";
            this.rbtnDivisao.Size = new System.Drawing.Size(31, 24);
            this.rbtnDivisao.TabIndex = 4;
            this.rbtnDivisao.TabStop = true;
            this.rbtnDivisao.Text = "/";
            this.rbtnDivisao.UseVisualStyleBackColor = true;
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(54, 236);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(18, 20);
            this.lblResultado.TabIndex = 5;
            this.lblResultado.Text = "0";
            // 
            // txbNumero2
            // 
            this.txbNumero2.Location = new System.Drawing.Point(12, 198);
            this.txbNumero2.Name = "txbNumero2";
            this.txbNumero2.Size = new System.Drawing.Size(100, 20);
            this.txbNumero2.TabIndex = 6;
            // 
            // txbNumero1
            // 
            this.txbNumero1.Location = new System.Drawing.Point(12, 12);
            this.txbNumero1.Name = "txbNumero1";
            this.txbNumero1.Size = new System.Drawing.Size(100, 20);
            this.txbNumero1.TabIndex = 7;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Calculadora.Properties.Resources.Raindropmemory_Down_To_Earth_G12_Calculator_512;
            this.pictureBox1.Location = new System.Drawing.Point(164, 64);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(171, 206);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(347, 385);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txbNumero1);
            this.Controls.Add(this.txbNumero2);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.rbtnDivisao);
            this.Controls.Add(this.rbtnMultiplicacao);
            this.Controls.Add(this.rbtnSubtracao);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.rbtnAdicao);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbtnAdicao;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.RadioButton rbtnSubtracao;
        private System.Windows.Forms.RadioButton rbtnMultiplicacao;
        private System.Windows.Forms.RadioButton rbtnDivisao;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.TextBox txbNumero2;
        private System.Windows.Forms.TextBox txbNumero1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

