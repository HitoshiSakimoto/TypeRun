using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        private string _fullText = "";
        private int _nextCharIndex = 0;
        private int _activeCharIndex = 0;
        private bool _isStarted = false;
        private int _secondsElapsed = 0;

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            timer1.Tick += Timer1_Tick;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            _secondsElapsed++;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text files (*.txt)|*.txt";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _fullText = File.ReadAllText(openFileDialog.FileName)
                                    .Replace("\r\n", " ")
                                    .Replace("\n", " ")
                                    .Trim();

                    ResetSession();
                    InitialText();
                }
            }
        }

        private void ResetSession()
        {
            _nextCharIndex = 0;
            _activeCharIndex = 0;
            _isStarted = false;
            _secondsElapsed = 0;
            timer1.Stop();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_fullText))
            {
                _isStarted = true;
                _activeCharIndex = 0;
                _secondsElapsed = 0;
                timer1.Start(); 
                ColorText();
                this.ActiveControl = null;
            }
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!_isStarted || string.IsNullOrEmpty(richTextBox1.Text)) return;

            char expected = richTextBox1.Text[_activeCharIndex];
            if (e.KeyChar == expected)
            {
                ProcessCorrectKey();
                e.Handled = true;
            }
        }

        private void ProcessCorrectKey()
        {
            int limit = 5;
            if (richTextBox1.Text.Length > 5 && richTextBox1.Text[5] == ' ')
            {
                limit = 6;
            }
            if (_activeCharIndex < limit - 1)
            {
                _activeCharIndex++;
            }
            else
            {
                if (_nextCharIndex < _fullText.Length)
                {
                    string currentStr = richTextBox1.Text.Substring(1);
                    char newChar = _fullText[_nextCharIndex];
                    richTextBox1.Text = currentStr + newChar;
                    _nextCharIndex++;
                }
                else if (_activeCharIndex < richTextBox1.Text.Length - 1)
                {
                    _activeCharIndex++;
                }
                else
                {
                    FinishTyping();
                    return;
                }
            }
            ColorText();
        }

        private void FinishTyping()
        {
            timer1.Stop();
            _isStarted = false;
            string message = $"Длина текста: {_fullText.Length} симв.\n" + $"Время: {_secondsElapsed} сек.\n\n" + $"Желаете продолжить или выйти?";
            DialogResult result = MessageBox.Show(message, "Финиш", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == DialogResult.Yes)
            {
                button2_Click(null, null);
            }
            else
            {
                Application.Exit(); 
            }
        }

        private void InitialText()
        {
            int len = Math.Min(10, _fullText.Length);
            richTextBox1.Text = _fullText.Substring(0, len);
            _nextCharIndex = len;
            richTextBox1.SelectAll();
            richTextBox1.SelectionColor = Color.Black;
        }

        private void ColorText()
        {
            richTextBox1.SelectAll();
            richTextBox1.SelectionColor = Color.Black;
            richTextBox1.Select(_activeCharIndex, 1);
            richTextBox1.SelectionColor = Color.Red;
            richTextBox1.SelectionLength = 0;
        }
    }
}