using System.ComponentModel;
using System.Media;
using System.Reflection;
using System.IO;

namespace TesteDeMatematica
{
    public partial class Form1 : Form
    {
        Random randomizer = new Random();
        int addend1, addend2;
        int minuend, subtrahend;
        int multiplicand, multiplier;
        int dividend, divisor;
        int timeLeft;
        public Form1()
        {
            InitializeComponent();
        }

        public void StartTheQuiz()
        {
            //Adição
            addend1 = randomizer.Next(51);
            addend2 = randomizer.Next(51);

            PlusLeftLabel.Text = addend1.ToString();
            PlusRightLabel.Text = addend2.ToString();

            Soma.Value = 0;

            //Subtração
            minuend = randomizer.Next(1, 101);
            subtrahend = randomizer.Next(1, minuend);

            MinusLeftLabel.Text = minuend.ToString();
            MinusRightLabel.Text = subtrahend.ToString();

            Diferenca.Value = 0;

            //Multiplicação
            multiplicand = randomizer.Next(2, 11);
            multiplier = randomizer.Next(2, 11);

            TimesLeftLabel.Text = multiplicand.ToString();
            TimesRightLabel.Text = multiplier.ToString();

            Produto.Value = 0;

            //Divisão
            divisor = randomizer.Next(2, 11);
            int temporaryQuotient = randomizer.Next(2, 11);
            dividend = divisor * temporaryQuotient;

            DividedLeftLabel.Text = dividend.ToString();
            DividedRightLabel.Text = divisor.ToString();

            Quociente.Value = 0;

            //Iniciar o temporizador
            timeLeft = 30;
            TimeLabel.Text = "30 segundos";
            timer1.Start();

        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            StartTheQuiz();
            StartButton.Enabled = false;
        }

        private bool CheckTheAnswer()
        {
            if ((addend1 + addend2 == Soma.Value)
                && (minuend - subtrahend == Diferenca.Value)
                && (multiplicand * multiplier == Produto.Value)
                && (dividend / divisor == Quociente.Value))
            {
                return true;
            }
            else
                return false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft <= 6) TimeLabel.BackColor = Color.Red;

            if (CheckTheAnswer())
            {
                timer1.Stop();
                var assembly = Assembly.GetExecutingAssembly();
                using (Stream stream = assembly.GetManifestResourceStream("TesteDeMatematica.victory.wav"))
                {
                    SoundPlayer player = new SoundPlayer(stream);
                    player.Play();
                }
                MessageBox.Show("Você acertou todas as perguntas! Parabéns!!");
                StartButton.Enabled = true;
            }
            else if (timeLeft > 0)
            {
                timeLeft = timeLeft - 1;
                TimeLabel.Text = timeLeft + " segundos";
            }
            else
            {
                timer1.Stop();
                TimeLabel.Text = "Seu tempo acabou!";
                TimeLabel.BackColor = SystemColors.Control;
                MessageBox.Show("Você não finalizou a tempo.");
                Soma.Value = addend1 + addend2;
                Diferenca.Value = minuend - subtrahend;
                Produto.Value = multiplicand * multiplier;
                Quociente.Value = dividend / divisor;
                StartButton.Enabled = true;
            }



        }

        private void answer_Enter(object sender, EventArgs e)
        {
            NumericUpDown answerBox = sender as NumericUpDown;

            if (answerBox != null)
            {
                int lengthOfAnswer = answerBox.Value.ToString().Length;
                answerBox.Select(0, lengthOfAnswer);
            }
        }

        private void add_SoundCheck(object sender, EventArgs e)
        {
            if (addend1 + addend2 == Soma.Value)
            {
                var assembly = Assembly.GetExecutingAssembly();
                using (Stream stream = assembly.GetManifestResourceStream("TesteDeMatematica.correct.wav"))
                {
                    SoundPlayer player = new SoundPlayer(stream);
                    player.Play();
                }
            }
        }

        private void minus_SoundCheck(object sender, EventArgs e)
        {
            if (minuend - subtrahend == Diferenca.Value)
            {
                var assembly = Assembly.GetExecutingAssembly();
                using (Stream stream = assembly.GetManifestResourceStream("TesteDeMatematica.correct.wav"))
                {
                    SoundPlayer player = new SoundPlayer(stream);
                    player.Play();
                }
            }
        }

        private void times_SoundCheck(object sender, EventArgs e)
        {
            if (multiplicand * multiplier == Produto.Value)
            {
                var assembly = Assembly.GetExecutingAssembly();
                using (Stream stream = assembly.GetManifestResourceStream("TesteDeMatematica.correct.wav"))
                {
                    SoundPlayer player = new SoundPlayer(stream);
                    player.Play();
                }
            }
        }

        private void divided_SoundCheck(object sender, EventArgs e)
        {
            if (dividend / divisor == Quociente.Value)
            {
                var assembly = Assembly.GetExecutingAssembly();
                using (Stream stream = assembly.GetManifestResourceStream("TesteDeMatematica.correct.wav"))
                {
                    SoundPlayer player = new SoundPlayer(stream);
                    player.Play();
                }
            }
        }
    }
}
