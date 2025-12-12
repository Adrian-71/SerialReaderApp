namespace SerialReaderApp
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.comboBoxPorts = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.comboBoxBaud = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelCharCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelDateTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerDateTime = new System.Windows.Forms.Timer(this.components);
            this.groupBoxDisplayFormat = new System.Windows.Forms.GroupBox();
            this.radioButtonBinary = new System.Windows.Forms.RadioButton();
            this.radioButtonDecimal = new System.Windows.Forms.RadioButton();
            this.radioButtonHex = new System.Windows.Forms.RadioButton();
            this.radioButtonASCII = new System.Windows.Forms.RadioButton();
            this.btnChangeFont = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.checkBoxSaveToFile = new System.Windows.Forms.CheckBox();
            this.panelRX = new System.Windows.Forms.Panel();
            this.labelRX = new System.Windows.Forms.Label();
            this.panelTX = new System.Windows.Forms.Panel();
            this.labelTX = new System.Windows.Forms.Label();
            this.timerRX = new System.Windows.Forms.Timer(this.components);
            this.timerTX = new System.Windows.Forms.Timer(this.components);
            this.textBoxSend = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.statusStrip1.SuspendLayout();
            this.groupBoxDisplayFormat.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.Black;
            this.textBox1.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.textBox1.ForeColor = System.Drawing.Color.LawnGreen;
            this.textBox1.Location = new System.Drawing.Point(0, 0);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(551, 215);
            this.textBox1.TabIndex = 0;
            // 
            // comboBoxPorts
            // 
            this.comboBoxPorts.FormattingEnabled = true;
            this.comboBoxPorts.Location = new System.Drawing.Point(14, 365);
            this.comboBoxPorts.Name = "comboBoxPorts";
            this.comboBoxPorts.Size = new System.Drawing.Size(121, 21);
            this.comboBoxPorts.TabIndex = 1;
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(384, 404);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(75, 23);
            this.btnConnect.TabIndex = 2;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Location = new System.Drawing.Point(465, 404);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(75, 23);
            this.btnDisconnect.TabIndex = 3;
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // comboBoxBaud
            // 
            this.comboBoxBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxBaud.FormattingEnabled = true;
            this.comboBoxBaud.Items.AddRange(new object[] {
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.comboBoxBaud.Location = new System.Drawing.Point(150, 365);
            this.comboBoxBaud.Name = "comboBoxBaud";
            this.comboBoxBaud.Size = new System.Drawing.Size(121, 21);
            this.comboBoxBaud.TabIndex = 4;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(277, 365);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(105, 23);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh Ports";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabelCharCount,
            this.toolStripStatusLabelDateTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 521);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(555, 22);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.Firebrick;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(68, 17);
            this.toolStripStatusLabel1.Text = "Neconectat";
            // 
            // toolStripStatusLabelCharCount
            // 
            this.toolStripStatusLabelCharCount.Name = "toolStripStatusLabelCharCount";
            this.toolStripStatusLabelCharCount.Size = new System.Drawing.Size(423, 17);
            this.toolStripStatusLabelCharCount.Spring = true;
            this.toolStripStatusLabelCharCount.Text = "Char Count: 0";
            // 
            // toolStripStatusLabelDateTime
            // 
            this.toolStripStatusLabelDateTime.Name = "toolStripStatusLabelDateTime";
            this.toolStripStatusLabelDateTime.Size = new System.Drawing.Size(49, 17);
            this.toolStripStatusLabelDateTime.Text = "00:00:00";
            this.toolStripStatusLabelDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerDateTime
            // 
            this.timerDateTime.Enabled = true;
            this.timerDateTime.Interval = 1000;
            this.timerDateTime.Tick += new System.EventHandler(this.timerDateTime_Tick);
            // 
            // groupBoxDisplayFormat
            // 
            this.groupBoxDisplayFormat.Controls.Add(this.radioButtonBinary);
            this.groupBoxDisplayFormat.Controls.Add(this.radioButtonDecimal);
            this.groupBoxDisplayFormat.Controls.Add(this.radioButtonHex);
            this.groupBoxDisplayFormat.Controls.Add(this.radioButtonASCII);
            this.groupBoxDisplayFormat.Location = new System.Drawing.Point(14, 222);
            this.groupBoxDisplayFormat.Name = "groupBoxDisplayFormat";
            this.groupBoxDisplayFormat.Size = new System.Drawing.Size(209, 85);
            this.groupBoxDisplayFormat.TabIndex = 7;
            this.groupBoxDisplayFormat.TabStop = false;
            this.groupBoxDisplayFormat.Text = "Display Format";
            // 
            // radioButtonBinary
            // 
            this.radioButtonBinary.AutoSize = true;
            this.radioButtonBinary.Location = new System.Drawing.Point(114, 57);
            this.radioButtonBinary.Name = "radioButtonBinary";
            this.radioButtonBinary.Size = new System.Drawing.Size(54, 17);
            this.radioButtonBinary.TabIndex = 3;
            this.radioButtonBinary.TabStop = true;
            this.radioButtonBinary.Text = "Binary";
            this.radioButtonBinary.UseVisualStyleBackColor = true;
            // 
            // radioButtonDecimal
            // 
            this.radioButtonDecimal.AutoSize = true;
            this.radioButtonDecimal.Location = new System.Drawing.Point(22, 57);
            this.radioButtonDecimal.Name = "radioButtonDecimal";
            this.radioButtonDecimal.Size = new System.Drawing.Size(63, 17);
            this.radioButtonDecimal.TabIndex = 2;
            this.radioButtonDecimal.TabStop = true;
            this.radioButtonDecimal.Text = "Decimal";
            this.radioButtonDecimal.UseVisualStyleBackColor = true;
            // 
            // radioButtonHex
            // 
            this.radioButtonHex.AutoSize = true;
            this.radioButtonHex.Location = new System.Drawing.Point(114, 20);
            this.radioButtonHex.Name = "radioButtonHex";
            this.radioButtonHex.Size = new System.Drawing.Size(86, 17);
            this.radioButtonHex.TabIndex = 1;
            this.radioButtonHex.TabStop = true;
            this.radioButtonHex.Text = "Hexadecimal";
            this.radioButtonHex.UseVisualStyleBackColor = true;
            // 
            // radioButtonASCII
            // 
            this.radioButtonASCII.AutoSize = true;
            this.radioButtonASCII.Checked = true;
            this.radioButtonASCII.Location = new System.Drawing.Point(22, 20);
            this.radioButtonASCII.Name = "radioButtonASCII";
            this.radioButtonASCII.Size = new System.Drawing.Size(52, 17);
            this.radioButtonASCII.TabIndex = 0;
            this.radioButtonASCII.TabStop = true;
            this.radioButtonASCII.Text = "ASCII";
            this.radioButtonASCII.UseVisualStyleBackColor = true;
            // 
            // btnChangeFont
            // 
            this.btnChangeFont.Location = new System.Drawing.Point(244, 222);
            this.btnChangeFont.Name = "btnChangeFont";
            this.btnChangeFont.Size = new System.Drawing.Size(100, 30);
            this.btnChangeFont.TabIndex = 8;
            this.btnChangeFont.Text = "Change Font";
            this.btnChangeFont.UseVisualStyleBackColor = true;
            this.btnChangeFont.Click += new System.EventHandler(this.btnChangeFont_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(244, 258);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // checkBoxSaveToFile
            // 
            this.checkBoxSaveToFile.AutoSize = true;
            this.checkBoxSaveToFile.Location = new System.Drawing.Point(360, 222);
            this.checkBoxSaveToFile.Name = "checkBoxSaveToFile";
            this.checkBoxSaveToFile.Size = new System.Drawing.Size(82, 17);
            this.checkBoxSaveToFile.TabIndex = 10;
            this.checkBoxSaveToFile.Text = "Save to File";
            this.checkBoxSaveToFile.UseVisualStyleBackColor = true;
            this.checkBoxSaveToFile.CheckedChanged += new System.EventHandler(this.checkBoxSaveToFile_CheckedChanged);
            // 
            // panelRX
            // 
            this.panelRX.BackColor = System.Drawing.Color.DarkGray;
            this.panelRX.Location = new System.Drawing.Point(463, 225);
            this.panelRX.Name = "panelRX";
            this.panelRX.Size = new System.Drawing.Size(16, 16);
            this.panelRX.TabIndex = 11;
            this.panelRX.Paint += new System.Windows.Forms.PaintEventHandler(this.panelRX_Paint);
            // 
            // labelRX
            // 
            this.labelRX.AutoSize = true;
            this.labelRX.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelRX.ForeColor = System.Drawing.Color.Gray;
            this.labelRX.Location = new System.Drawing.Point(485, 227);
            this.labelRX.Name = "labelRX";
            this.labelRX.Size = new System.Drawing.Size(21, 13);
            this.labelRX.TabIndex = 12;
            this.labelRX.Text = "RX";
            // 
            // panelTX
            // 
            this.panelTX.BackColor = System.Drawing.Color.DarkGray;
            this.panelTX.Location = new System.Drawing.Point(510, 225);
            this.panelTX.Name = "panelTX";
            this.panelTX.Size = new System.Drawing.Size(16, 16);
            this.panelTX.TabIndex = 13;
            this.panelTX.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTX_Paint);
            // 
            // labelTX
            // 
            this.labelTX.AutoSize = true;
            this.labelTX.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelTX.ForeColor = System.Drawing.Color.Gray;
            this.labelTX.Location = new System.Drawing.Point(530, 227);
            this.labelTX.Name = "labelTX";
            this.labelTX.Size = new System.Drawing.Size(19, 13);
            this.labelTX.TabIndex = 14;
            this.labelTX.Text = "TX";
            // 
            // timerRX
            // 
            this.timerRX.Tick += new System.EventHandler(this.timerRX_Tick);
            // 
            // timerTX
            // 
            this.timerTX.Tick += new System.EventHandler(this.timerTX_Tick);
            // 
            // textBoxSend
            // 
            this.textBoxSend.Location = new System.Drawing.Point(14, 318);
            this.textBoxSend.Name = "textBoxSend";
            this.textBoxSend.Size = new System.Drawing.Size(445, 20);
            this.textBoxSend.TabIndex = 15;
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(465, 316);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(75, 23);
            this.btnSend.TabIndex = 16;
            this.btnSend.Text = "Send";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(555, 543);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.textBoxSend);
            this.Controls.Add(this.labelTX);
            this.Controls.Add(this.panelTX);
            this.Controls.Add(this.labelRX);
            this.Controls.Add(this.panelRX);
            this.Controls.Add(this.checkBoxSaveToFile);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnChangeFont);
            this.Controls.Add(this.groupBoxDisplayFormat);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.comboBoxBaud);
            this.Controls.Add(this.btnDisconnect);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.comboBoxPorts);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Serial Reader";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBoxDisplayFormat.ResumeLayout(false);
            this.groupBoxDisplayFormat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox comboBoxPorts;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.ComboBox comboBoxBaud;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Timer timerDateTime;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelDateTime;
        private System.Windows.Forms.GroupBox groupBoxDisplayFormat;
        private System.Windows.Forms.RadioButton radioButtonBinary;
        private System.Windows.Forms.RadioButton radioButtonDecimal;
        private System.Windows.Forms.RadioButton radioButtonHex;
        private System.Windows.Forms.RadioButton radioButtonASCII;
        private System.Windows.Forms.Button btnChangeFont;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.CheckBox checkBoxSaveToFile;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelCharCount;
        private System.Windows.Forms.Panel panelRX;
        private System.Windows.Forms.Label labelRX;
        private System.Windows.Forms.Panel panelTX;
        private System.Windows.Forms.Label labelTX;
        private System.Windows.Forms.Timer timerRX;
        private System.Windows.Forms.Timer timerTX;
        private System.Windows.Forms.TextBox textBoxSend;
        private System.Windows.Forms.Button btnSend;
    }
}

