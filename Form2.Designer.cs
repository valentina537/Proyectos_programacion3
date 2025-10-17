namespace formulario
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            tb_num2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            tb_num1 = new TextBox();
            label3 = new Label();
            rb_suma = new RadioButton();
            rb_resta = new RadioButton();
            rb_multi = new RadioButton();
            rb_division = new RadioButton();
            label4 = new Label();
            btn_calcular = new Button();
            tb_resultado = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Silver;
            button1.Location = new Point(649, 369);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Cerrar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // tb_num2
            // 
            tb_num2.BackColor = Color.White;
            tb_num2.Location = new Point(254, 110);
            tb_num2.Name = "tb_num2";
            tb_num2.Size = new Size(125, 27);
            tb_num2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 242, 239);
            label1.Location = new Point(87, 54);
            label1.Name = "label1";
            label1.Size = new Size(149, 27);
            label1.TabIndex = 2;
            label1.Text = "Primer numero:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Font = new Font("Franklin Gothic Medium", 12F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(70, 110);
            label2.Name = "label2";
            label2.Size = new Size(166, 27);
            label2.TabIndex = 2;
            label2.Text = "Segundo numero:";
            label2.Click += label1_Click;
            // 
            // tb_num1
            // 
            tb_num1.Location = new Point(254, 54);
            tb_num1.Name = "tb_num1";
            tb_num1.Size = new Size(125, 27);
            tb_num1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Black;
            label3.BorderStyle = BorderStyle.Fixed3D;
            label3.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(255, 242, 239);
            label3.Location = new Point(129, 170);
            label3.Name = "label3";
            label3.Size = new Size(107, 27);
            label3.TabIndex = 2;
            label3.Text = "Operación:";
            label3.Click += label1_Click;
            // 
            // rb_suma
            // 
            rb_suma.AutoSize = true;
            rb_suma.BackColor = Color.DimGray;
            rb_suma.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rb_suma.ForeColor = Color.FromArgb(255, 242, 239);
            rb_suma.Location = new Point(254, 167);
            rb_suma.Name = "rb_suma";
            rb_suma.Size = new Size(84, 29);
            rb_suma.TabIndex = 3;
            rb_suma.TabStop = true;
            rb_suma.Text = "Sumar";
            rb_suma.UseVisualStyleBackColor = false;
            // 
            // rb_resta
            // 
            rb_resta.AutoSize = true;
            rb_resta.BackColor = Color.DimGray;
            rb_resta.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rb_resta.ForeColor = Color.FromArgb(255, 242, 239);
            rb_resta.Location = new Point(254, 197);
            rb_resta.Name = "rb_resta";
            rb_resta.Size = new Size(81, 29);
            rb_resta.TabIndex = 3;
            rb_resta.TabStop = true;
            rb_resta.Text = "Restar";
            rb_resta.UseVisualStyleBackColor = false;
            // 
            // rb_multi
            // 
            rb_multi.AutoSize = true;
            rb_multi.BackColor = Color.DimGray;
            rb_multi.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rb_multi.ForeColor = Color.FromArgb(255, 242, 239);
            rb_multi.Location = new Point(255, 227);
            rb_multi.Name = "rb_multi";
            rb_multi.Size = new Size(115, 29);
            rb_multi.TabIndex = 3;
            rb_multi.TabStop = true;
            rb_multi.Text = "Multiplicar";
            rb_multi.UseVisualStyleBackColor = false;
            // 
            // rb_division
            // 
            rb_division.AutoSize = true;
            rb_division.BackColor = Color.DimGray;
            rb_division.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rb_division.ForeColor = Color.FromArgb(255, 242, 239);
            rb_division.Location = new Point(254, 257);
            rb_division.Name = "rb_division";
            rb_division.Size = new Size(84, 29);
            rb_division.TabIndex = 3;
            rb_division.TabStop = true;
            rb_division.Text = "Dividir";
            rb_division.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Black;
            label4.BorderStyle = BorderStyle.Fixed3D;
            label4.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(255, 242, 239);
            label4.Location = new Point(130, 371);
            label4.Name = "label4";
            label4.Size = new Size(106, 27);
            label4.TabIndex = 2;
            label4.Text = "Resultado:";
            label4.Click += label1_Click;
            // 
            // btn_calcular
            // 
            btn_calcular.Location = new Point(254, 316);
            btn_calcular.Name = "btn_calcular";
            btn_calcular.Size = new Size(94, 29);
            btn_calcular.TabIndex = 5;
            btn_calcular.Text = "Calcular";
            btn_calcular.UseVisualStyleBackColor = true;
            btn_calcular.Click += btn_calcular_Click;
            // 
            // tb_resultado
            // 
            tb_resultado.Location = new Point(255, 371);
            tb_resultado.Name = "tb_resultado";
            tb_resultado.Size = new Size(249, 27);
            tb_resultado.TabIndex = 7;
            tb_resultado.TextChanged += tb_resultado_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Image = Properties.Resources.descarga__1_;
            pictureBox1.Location = new Point(475, 54);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(268, 271);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(93, 104, 138);
            BackgroundImage = Properties.Resources.descarga1;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(tb_resultado);
            Controls.Add(btn_calcular);
            Controls.Add(rb_division);
            Controls.Add(rb_multi);
            Controls.Add(rb_resta);
            Controls.Add(rb_suma);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tb_num1);
            Controls.Add(tb_num2);
            Controls.Add(button1);
            Name = "Form2";
            Text = "Calculadora";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox tb_num2;
        private Label label1;
        private Label label2;
        private TextBox tb_num1;
        private Label label3;
        private RadioButton rb_suma;
        private RadioButton rb_resta;
        private RadioButton rb_multi;
        private RadioButton rb_division;
        private Label label4;
        private Button btn_calcular;
        private TextBox tb_resultado;
        private PictureBox pictureBox1;
    }
}