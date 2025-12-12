using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SerialReaderApp
{
    public partial class Form1 : Form
    {
        private SerialPort serialPort;
        private StreamWriter logFileWriter;
        private string logFilePath;
        private int charCount = 0;

        public Form1()
        {
            InitializeComponent();
            serialPort = new SerialPort();
            serialPort.DataReceived += SerialPort_DataReceived;
            
            // Permite trimiterea cu Enter
            textBoxSend.KeyPress += TextBoxSend_KeyPress;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadPorts();

            // Setează baud rate implicit
            comboBoxBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            comboBoxBaud.SelectedIndex = 0;

            // Inițializează afișarea datei și orei
            UpdateDateTime();
            UpdateCharCount();
        }

        private void TextBoxSend_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Trimite datele când se apasă Enter
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true; // Previne "beep"-ul
                btnSend_Click(sender, EventArgs.Empty);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!serialPort.IsOpen)
            {
                MessageBox.Show("Portul serial nu este deschis!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(textBoxSend.Text))
            {
                return; // Nu trimite dacă textbox-ul este gol
            }

            try
            {
                // Trimite datele la portul serial
                string dataToSend = textBoxSend.Text;
                serialPort.WriteLine(dataToSend);

                // Activează LED-ul TX
                BlinkTX();

                // Afișează în textbox ce ai trimis (opțional)
                string logEntry = $"[{DateTime.Now:HH:mm:ss}] TX: {dataToSend}{Environment.NewLine}";
                textBox1.AppendText(logEntry);

                // Salvează în fișier dacă este activat
                if (checkBoxSaveToFile.Checked && logFileWriter != null)
                {
                    try
                    {
                        logFileWriter.Write(logEntry);
                        logFileWriter.Flush();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Eroare la salvarea în fișier: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Șterge textbox-ul după trimitere
                textBoxSend.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la trimiterea datelor: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelRX_Paint(object sender, PaintEventArgs e)
        {
            // Desenează un cerc rotund perfect pentru LED RX
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush brush = new SolidBrush(panelRX.BackColor))
            {
                e.Graphics.FillEllipse(brush, 0, 0, panelRX.Width - 1, panelRX.Height - 1);
            }
        }

        private void panelTX_Paint(object sender, PaintEventArgs e)
        {
            // Desenează un cerc rotund perfect pentru LED TX
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush brush = new SolidBrush(panelTX.BackColor))
            {
                e.Graphics.FillEllipse(brush, 0, 0, panelTX.Width - 1, panelTX.Height - 1);
            }
        }

        private void LoadPorts()
        {
            comboBoxPorts.Items.Clear();
            comboBoxPorts.Items.AddRange(SerialPort.GetPortNames());
            if (comboBoxPorts.Items.Count > 0)
                comboBoxPorts.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPorts();
            MessageBox.Show("Lista porturilor a fost actualizată!");
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (!serialPort.IsOpen)
                {
                    serialPort.PortName = comboBoxPorts.SelectedItem.ToString();
                    serialPort.BaudRate = int.Parse(comboBoxBaud.SelectedItem.ToString());
                    serialPort.Parity = Parity.None;
                    serialPort.DataBits = 8;
                    serialPort.StopBits = StopBits.One;

                    serialPort.Open();
                    toolStripStatusLabel1.Text = "Conectat la " + serialPort.PortName;
                    toolStripStatusLabel1.ForeColor = System.Drawing.Color.Green;

                }
            }
            catch (Exception ex)
            {
                toolStripStatusLabel1.Text = "Eroare: " + ex.Message;
                toolStripStatusLabel1.ForeColor = System.Drawing.Color.Red;

            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
                toolStripStatusLabel1.Text = "Neconectat";
                toolStripStatusLabel1.ForeColor = System.Drawing.Color.Red;


            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            byte[] buffer = new byte[serialPort.BytesToRead];
            serialPort.Read(buffer, 0, buffer.Length);

            this.Invoke(new Action(() =>
            {
                string formattedData = FormatData(buffer);
                string logEntry = $"[{DateTime.Now:HH:mm:ss}] RX: {formattedData}{Environment.NewLine}";
                textBox1.AppendText(logEntry);

                // Actualizează contorul de caractere
                charCount += buffer.Length;
                UpdateCharCount();

                // Activează LED-ul RX
                BlinkRX();

                // Salvează în fișier dacă checkbox-ul este bifat
                if (checkBoxSaveToFile.Checked && logFileWriter != null)
                {
                    try
                    {
                        logFileWriter.Write(logEntry);
                        logFileWriter.Flush();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Eroare la salvarea în fișier: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }));
        }

        private void BlinkRX()
        {
            // Aprinde LED-ul RX (verde)
            panelRX.BackColor = Color.LimeGreen;
            panelRX.Invalidate(); // Forțează redesenarea
            
            // Oprește timerul dacă rulează deja
            timerRX.Stop();
            
            // Pornește timerul pentru a stinge LED-ul după 100ms
            timerRX.Start();
        }

        private void BlinkTX()
        {
            // Aprinde LED-ul TX (roșu)
            panelTX.BackColor = Color.OrangeRed;
            panelTX.Invalidate(); // Forțează redesenarea
            
            // Oprește timerul dacă rulează deja
            timerTX.Stop();
            
            // Pornește timerul pentru a stinge LED-ul după 100ms
            timerTX.Start();
        }

        private void timerRX_Tick(object sender, EventArgs e)
        {
            // Stinge LED-ul RX
            panelRX.BackColor = Color.DarkGray;
            panelRX.Invalidate(); // Forțează redesenarea
            timerRX.Stop();
        }

        private void timerTX_Tick(object sender, EventArgs e)
        {
            // Stinge LED-ul TX
            panelTX.BackColor = Color.DarkGray;
            panelTX.Invalidate(); // Forțează redesenarea
            timerTX.Stop();
        }

        private string FormatData(byte[] data)
        {
            if (radioButtonASCII.Checked)
            {
                // ASCII format
                return Encoding.ASCII.GetString(data);
            }
            else if (radioButtonHex.Checked)
            {
                // Hexadecimal format (e.g., "48 65 6C 6C 6F")
                return string.Join(" ", data.Select(b => b.ToString("X2")));
            }
            else if (radioButtonDecimal.Checked)
            {
                // Decimal format (e.g., "72 101 108 108 111")
                return string.Join(" ", data.Select(b => b.ToString()));
            }
            else if (radioButtonBinary.Checked)
            {
                // Binary format (e.g., "01001000 01100101")
                return string.Join(" ", data.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
            }

            return Encoding.ASCII.GetString(data); // Default to ASCII
        }

        private void btnChangeFont_Click(object sender, EventArgs e)
        {
            using (FontDialog fontDialog = new FontDialog())
            {
                fontDialog.Font = textBox1.Font;
                fontDialog.ShowColor = false;
                fontDialog.ShowEffects = true;

                if (fontDialog.ShowDialog() == DialogResult.OK)
                {
                    textBox1.Font = fontDialog.Font;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            charCount = 0;
            UpdateCharCount();
        }

        private void checkBoxSaveToFile_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxSaveToFile.Checked)
            {
                // Crează un fișier nou cu timestamp
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                logFilePath = Path.Combine(Application.StartupPath, $"SerialLog_{timestamp}.txt");

                try
                {
                    logFileWriter = new StreamWriter(logFilePath, true, Encoding.UTF8);
                    logFileWriter.WriteLine($"=== Log started at {DateTime.Now:dd/MM/yyyy HH:mm:ss} ===");
                    logFileWriter.Flush();
                    MessageBox.Show($"Salvare activată.\nFișier: {logFilePath}", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la crearea fișierului: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    checkBoxSaveToFile.Checked = false;
                }
            }
            else
            {
                // Închide fișierul
                if (logFileWriter != null)
                {
                    try
                    {
                        logFileWriter.WriteLine($"=== Log ended at {DateTime.Now:dd/MM/yyyy HH:mm:ss} ===");
                        logFileWriter.Close();
                        logFileWriter.Dispose();
                        logFileWriter = null;
                        MessageBox.Show("Salvare dezactivată.\nFișierul a fost închis.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Eroare la închiderea fișierului: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void UpdateCharCount()
        {
            toolStripStatusLabelCharCount.Text = $"Char Count: {charCount}";
        }

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            toolStripStatusLabelDateTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Închide fișierul la închiderea aplicației
            if (logFileWriter != null)
            {
                logFileWriter.Close();
                logFileWriter.Dispose();
            }

            // Închide portul serial
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
            }

            base.OnFormClosing(e);
        }
    }
}