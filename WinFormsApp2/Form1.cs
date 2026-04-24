using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        CancellationTokenSource cts;

        public Form1()
        {
            InitializeComponent();
        }

        private async void buttonStart_Click(object sender, EventArgs e)
        {
            string inputPath = textBoxPath.Text;

            if (!File.Exists(inputPath))
            {
                MessageBox.Show("Файл не знайдено!");
                return;
            }

            int shift = (int)numericShift.Value;

            string outputPath = Path.Combine(
                Path.GetDirectoryName(inputPath),
                "encrypted.txt"
            );

            cts = new CancellationTokenSource();

            labelStatus.Text = "Шифрування...";

            try
            {
                await Task.Run(() =>
                    EncryptFile(inputPath, outputPath, shift, cts.Token)
                );

                labelStatus.Text = "Готово!";
            }
            catch (OperationCanceledException)
            {
                labelStatus.Text = "Скасовано!";
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
        }

        static void EncryptFile(string input, string output, int shift, CancellationToken token)
        {
            using (StreamReader reader = new StreamReader(input))
            using (StreamWriter writer = new StreamWriter(output))
            {
                while (!reader.EndOfStream)
                {
                    token.ThrowIfCancellationRequested();

                    string line = reader.ReadLine();
                    string encrypted = CaesarCipher(line, shift);

                    writer.WriteLine(encrypted);

                    Thread.Sleep(100);
                }
            }
        }

        static string CaesarCipher(string text, int shift)
        {
            char[] buffer = text.ToCharArray();

            for (int i = 0; i < buffer.Length; i++)
            {
                char c = buffer[i];

                if (char.IsLetter(c))
                {
                    char d = char.IsUpper(c) ? 'A' : 'a';
                    buffer[i] = (char)((((c - d) + shift) % 26) + d);
                }
            }

            return new string(buffer);
        }

        private void labelStatus_Click(object sender, EventArgs e)
        {

        }

        private void buttonStart_Click_1(object sender, EventArgs e)
        {

        }
    }
}