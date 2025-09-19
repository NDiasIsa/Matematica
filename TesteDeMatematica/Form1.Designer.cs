namespace TesteDeMatematica
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            TimeLabel = new Label();
            label1 = new Label();
            PlusLeftLabel = new Label();
            label2 = new Label();
            PlusRightLabel = new Label();
            label3 = new Label();
            Soma = new NumericUpDown();
            Diferenca = new NumericUpDown();
            label4 = new Label();
            MinusRightLabel = new Label();
            label6 = new Label();
            MinusLeftLabel = new Label();
            Produto = new NumericUpDown();
            label8 = new Label();
            TimesRightLabel = new Label();
            label10 = new Label();
            TimesLeftLabel = new Label();
            Quociente = new NumericUpDown();
            label12 = new Label();
            DividedRightLabel = new Label();
            label14 = new Label();
            DividedLeftLabel = new Label();
            StartButton = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)Soma).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Diferenca).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Produto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Quociente).BeginInit();
            SuspendLayout();
            // 
            // TimeLabel
            // 
            TimeLabel.BorderStyle = BorderStyle.FixedSingle;
            TimeLabel.Font = new Font("Segoe UI", 15.75F);
            TimeLabel.Location = new Point(389, 15);
            TimeLabel.Margin = new Padding(4, 0, 4, 0);
            TimeLabel.Name = "TimeLabel";
            TimeLabel.Size = new Size(285, 49);
            TimeLabel.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F);
            label1.Location = new Point(236, 19);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(145, 45);
            label1.TabIndex = 1;
            label1.Text = "Time left";
            // 
            // PlusLeftLabel
            // 
            PlusLeftLabel.Font = new Font("Segoe UI", 18F);
            PlusLeftLabel.Location = new Point(71, 125);
            PlusLeftLabel.Margin = new Padding(4, 0, 4, 0);
            PlusLeftLabel.Name = "PlusLeftLabel";
            PlusLeftLabel.Size = new Size(86, 83);
            PlusLeftLabel.TabIndex = 2;
            PlusLeftLabel.Text = "?";
            PlusLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 18F);
            label2.Location = new Point(166, 125);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(86, 83);
            label2.TabIndex = 3;
            label2.Text = "+";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PlusRightLabel
            // 
            PlusRightLabel.Font = new Font("Segoe UI", 18F);
            PlusRightLabel.Location = new Point(260, 125);
            PlusRightLabel.Margin = new Padding(4, 0, 4, 0);
            PlusRightLabel.Name = "PlusRightLabel";
            PlusRightLabel.Size = new Size(86, 83);
            PlusRightLabel.TabIndex = 4;
            PlusRightLabel.Text = "?";
            PlusRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 18F);
            label3.Location = new Point(354, 125);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(86, 83);
            label3.TabIndex = 5;
            label3.Text = "=";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Soma
            // 
            Soma.Font = new Font("Segoe UI", 18F);
            Soma.Location = new Point(449, 143);
            Soma.Margin = new Padding(4, 5, 4, 5);
            Soma.MaximumSize = new Size(143, 0);
            Soma.Name = "Soma";
            Soma.Size = new Size(143, 55);
            Soma.TabIndex = 1;
            Soma.ValueChanged += add_SoundCheck;
            Soma.Click += answer_Enter;
            Soma.Enter += answer_Enter;
            // 
            // Diferenca
            // 
            Diferenca.Font = new Font("Segoe UI", 18F);
            Diferenca.Location = new Point(449, 227);
            Diferenca.Margin = new Padding(4, 5, 4, 5);
            Diferenca.MaximumSize = new Size(143, 0);
            Diferenca.Name = "Diferenca";
            Diferenca.Size = new Size(143, 55);
            Diferenca.TabIndex = 2;
            Diferenca.ValueChanged += minus_SoundCheck;
            Diferenca.Click += answer_Enter;
            Diferenca.Enter += answer_Enter;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 18F);
            label4.Location = new Point(354, 208);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(86, 83);
            label4.TabIndex = 10;
            label4.Text = "=";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MinusRightLabel
            // 
            MinusRightLabel.Font = new Font("Segoe UI", 18F);
            MinusRightLabel.Location = new Point(260, 208);
            MinusRightLabel.Margin = new Padding(4, 0, 4, 0);
            MinusRightLabel.Name = "MinusRightLabel";
            MinusRightLabel.Size = new Size(86, 83);
            MinusRightLabel.TabIndex = 9;
            MinusRightLabel.Text = "?";
            MinusRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 18F);
            label6.Location = new Point(166, 208);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(86, 83);
            label6.TabIndex = 8;
            label6.Text = "-";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MinusLeftLabel
            // 
            MinusLeftLabel.Font = new Font("Segoe UI", 18F);
            MinusLeftLabel.Location = new Point(71, 208);
            MinusLeftLabel.Margin = new Padding(4, 0, 4, 0);
            MinusLeftLabel.Name = "MinusLeftLabel";
            MinusLeftLabel.Size = new Size(86, 83);
            MinusLeftLabel.TabIndex = 7;
            MinusLeftLabel.Text = "?";
            MinusLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Produto
            // 
            Produto.Font = new Font("Segoe UI", 18F);
            Produto.Location = new Point(449, 310);
            Produto.Margin = new Padding(4, 5, 4, 5);
            Produto.MaximumSize = new Size(143, 0);
            Produto.Name = "Produto";
            Produto.Size = new Size(143, 55);
            Produto.TabIndex = 3;
            Produto.ValueChanged += times_SoundCheck;
            Produto.Click += answer_Enter;
            Produto.Enter += answer_Enter;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 18F);
            label8.Location = new Point(354, 292);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(86, 83);
            label8.TabIndex = 15;
            label8.Text = "=";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TimesRightLabel
            // 
            TimesRightLabel.Font = new Font("Segoe UI", 18F);
            TimesRightLabel.Location = new Point(260, 292);
            TimesRightLabel.Margin = new Padding(4, 0, 4, 0);
            TimesRightLabel.Name = "TimesRightLabel";
            TimesRightLabel.Size = new Size(86, 83);
            TimesRightLabel.TabIndex = 14;
            TimesRightLabel.Text = "?";
            TimesRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.Font = new Font("Segoe UI", 18F);
            label10.Location = new Point(166, 292);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(86, 83);
            label10.TabIndex = 13;
            label10.Text = "×";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TimesLeftLabel
            // 
            TimesLeftLabel.Font = new Font("Segoe UI", 18F);
            TimesLeftLabel.Location = new Point(71, 292);
            TimesLeftLabel.Margin = new Padding(4, 0, 4, 0);
            TimesLeftLabel.Name = "TimesLeftLabel";
            TimesLeftLabel.Size = new Size(86, 83);
            TimesLeftLabel.TabIndex = 12;
            TimesLeftLabel.Text = "?";
            TimesLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Quociente
            // 
            Quociente.Font = new Font("Segoe UI", 18F);
            Quociente.Location = new Point(449, 393);
            Quociente.Margin = new Padding(4, 5, 4, 5);
            Quociente.MaximumSize = new Size(143, 0);
            Quociente.Name = "Quociente";
            Quociente.Size = new Size(143, 55);
            Quociente.TabIndex = 4;
            Quociente.ValueChanged += divided_SoundCheck;
            Quociente.Click += answer_Enter;
            Quociente.Enter += answer_Enter;
            // 
            // label12
            // 
            label12.Font = new Font("Segoe UI", 18F);
            label12.Location = new Point(354, 375);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(86, 83);
            label12.TabIndex = 20;
            label12.Text = "=";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DividedRightLabel
            // 
            DividedRightLabel.Font = new Font("Segoe UI", 18F);
            DividedRightLabel.Location = new Point(260, 375);
            DividedRightLabel.Margin = new Padding(4, 0, 4, 0);
            DividedRightLabel.Name = "DividedRightLabel";
            DividedRightLabel.Size = new Size(86, 83);
            DividedRightLabel.TabIndex = 19;
            DividedRightLabel.Text = "?";
            DividedRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            label14.Font = new Font("Segoe UI", 18F);
            label14.Location = new Point(166, 375);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(86, 83);
            label14.TabIndex = 18;
            label14.Text = "÷";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DividedLeftLabel
            // 
            DividedLeftLabel.Font = new Font("Segoe UI", 18F);
            DividedLeftLabel.Location = new Point(71, 375);
            DividedLeftLabel.Margin = new Padding(4, 0, 4, 0);
            DividedLeftLabel.Name = "DividedLeftLabel";
            DividedLeftLabel.Size = new Size(86, 83);
            DividedLeftLabel.TabIndex = 17;
            DividedLeftLabel.Text = "?";
            DividedLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // StartButton
            // 
            StartButton.AutoSize = true;
            StartButton.Font = new Font("Segoe UI", 14F);
            StartButton.Location = new Point(247, 495);
            StartButton.Margin = new Padding(4, 5, 4, 5);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(193, 58);
            StartButton.TabIndex = 0;
            StartButton.Text = "Iniciar o teste";
            StartButton.UseVisualStyleBackColor = true;
            StartButton.Click += StartButton_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(691, 602);
            Controls.Add(StartButton);
            Controls.Add(Quociente);
            Controls.Add(label12);
            Controls.Add(DividedRightLabel);
            Controls.Add(label14);
            Controls.Add(DividedLeftLabel);
            Controls.Add(Produto);
            Controls.Add(label8);
            Controls.Add(TimesRightLabel);
            Controls.Add(label10);
            Controls.Add(TimesLeftLabel);
            Controls.Add(Diferenca);
            Controls.Add(label4);
            Controls.Add(MinusRightLabel);
            Controls.Add(label6);
            Controls.Add(MinusLeftLabel);
            Controls.Add(Soma);
            Controls.Add(label3);
            Controls.Add(PlusRightLabel);
            Controls.Add(label2);
            Controls.Add(PlusLeftLabel);
            Controls.Add(label1);
            Controls.Add(TimeLabel);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Teste de Matemática";
            ((System.ComponentModel.ISupportInitialize)Soma).EndInit();
            ((System.ComponentModel.ISupportInitialize)Diferenca).EndInit();
            ((System.ComponentModel.ISupportInitialize)Produto).EndInit();
            ((System.ComponentModel.ISupportInitialize)Quociente).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TimeLabel;
        private Label label1;
        private Label PlusLeftLabel;
        private Label label2;
        private Label PlusRightLabel;
        private Label label3;
        private NumericUpDown Soma;
        private NumericUpDown Diferenca;
        private Label label4;
        private Label MinusRightLabel;
        private Label label6;
        private Label MinusLeftLabel;
        private NumericUpDown Produto;
        private Label label8;
        private Label TimesRightLabel;
        private Label label10;
        private Label TimesLeftLabel;
        private NumericUpDown Quociente;
        private Label label12;
        private Label DividedRightLabel;
        private Label label14;
        private Label DividedLeftLabel;
        private Button StartButton;
        private System.Windows.Forms.Timer timer1;
    }
}
