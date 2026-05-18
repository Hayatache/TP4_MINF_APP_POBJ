namespace AppCsTp2Pwm
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.gbCom = new System.Windows.Forms.GroupBox();
            this.btOpenClose = new System.Windows.Forms.Button();
            this.cboPortNames = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btSend = new System.Windows.Forms.Button();
            this.Output_Data = new System.Windows.Forms.ListBox();
            this.gbTx = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btSave = new System.Windows.Forms.Button();
            this.Frequency = new System.Windows.Forms.NumericUpDown();
            this.Offset = new System.Windows.Forms.NumericUpDown();
            this.Shape = new System.Windows.Forms.ComboBox();
            this.Amplitude = new System.Windows.Forms.NumericUpDown();
            this.Input_Data = new System.Windows.Forms.ListBox();
            this.serialPort2 = new System.IO.Ports.SerialPort(this.components);
            this.gbCom.SuspendLayout();
            this.gbTx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Frequency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Offset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Amplitude)).BeginInit();
            this.SuspendLayout();
            // 
            // serialPort1
            // 
            this.serialPort1.BaudRate = 19200;
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // gbCom
            // 
            this.gbCom.Controls.Add(this.btOpenClose);
            this.gbCom.Controls.Add(this.cboPortNames);
            this.gbCom.Location = new System.Drawing.Point(12, 12);
            this.gbCom.Name = "gbCom";
            this.gbCom.Size = new System.Drawing.Size(638, 70);
            this.gbCom.TabIndex = 20;
            this.gbCom.TabStop = false;
            this.gbCom.Text = "Réglages communication";
            // 
            // btOpenClose
            // 
            this.btOpenClose.Location = new System.Drawing.Point(16, 30);
            this.btOpenClose.Name = "btOpenClose";
            this.btOpenClose.Size = new System.Drawing.Size(75, 23);
            this.btOpenClose.TabIndex = 19;
            this.btOpenClose.Text = "Open";
            this.btOpenClose.UseVisualStyleBackColor = true;
            this.btOpenClose.Click += new System.EventHandler(this.btOpenClose_Click);
            // 
            // cboPortNames
            // 
            this.cboPortNames.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPortNames.FormattingEnabled = true;
            this.cboPortNames.Location = new System.Drawing.Point(110, 30);
            this.cboPortNames.Margin = new System.Windows.Forms.Padding(2);
            this.cboPortNames.Name = "cboPortNames";
            this.cboPortNames.Size = new System.Drawing.Size(98, 21);
            this.cboPortNames.Sorted = true;
            this.cboPortNames.TabIndex = 17;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(194, 56);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 13);
            this.label6.TabIndex = 55;
            this.label6.Text = "Offset";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 56);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 13);
            this.label5.TabIndex = 54;
            this.label5.Text = "Amplitude";
            // 
            // btSend
            // 
            this.btSend.Location = new System.Drawing.Point(363, 16);
            this.btSend.Name = "btSend";
            this.btSend.Size = new System.Drawing.Size(116, 107);
            this.btSend.TabIndex = 52;
            this.btSend.Text = "Envoi  \r\n[ une seule trame ]";
            this.btSend.UseVisualStyleBackColor = true;
            this.btSend.Click += new System.EventHandler(this.btSend_Click);
            // 
            // Output_Data
            // 
            this.Output_Data.FormattingEnabled = true;
            this.Output_Data.Location = new System.Drawing.Point(28, 148);
            this.Output_Data.Margin = new System.Windows.Forms.Padding(2);
            this.Output_Data.Name = "Output_Data";
            this.Output_Data.Size = new System.Drawing.Size(262, 121);
            this.Output_Data.TabIndex = 56;
            // 
            // gbTx
            // 
            this.gbTx.Controls.Add(this.button1);
            this.gbTx.Controls.Add(this.label4);
            this.gbTx.Controls.Add(this.label1);
            this.gbTx.Controls.Add(this.btSave);
            this.gbTx.Controls.Add(this.Frequency);
            this.gbTx.Controls.Add(this.Offset);
            this.gbTx.Controls.Add(this.Shape);
            this.gbTx.Controls.Add(this.Amplitude);
            this.gbTx.Controls.Add(this.Output_Data);
            this.gbTx.Controls.Add(this.btSend);
            this.gbTx.Controls.Add(this.label6);
            this.gbTx.Controls.Add(this.Input_Data);
            this.gbTx.Controls.Add(this.label5);
            this.gbTx.Enabled = false;
            this.gbTx.Location = new System.Drawing.Point(12, 88);
            this.gbTx.Name = "gbTx";
            this.gbTx.Size = new System.Drawing.Size(638, 299);
            this.gbTx.TabIndex = 21;
            this.gbTx.TabStop = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(506, 16);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(119, 107);
            this.button1.TabIndex = 53;
            this.button1.Text = "Non Continue\r\n [appuyez pour envoie continue]";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Send_Cycle_Bt_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 21);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 64;
            this.label4.Text = "Fréquence";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(193, 21);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 13);
            this.label1.TabIndex = 63;
            this.label1.Text = "Forme";
            // 
            // btSave
            // 
            this.btSave.Location = new System.Drawing.Point(16, 90);
            this.btSave.Name = "btSave";
            this.btSave.Size = new System.Drawing.Size(310, 33);
            this.btSave.TabIndex = 60;
            this.btSave.Text = "Won\'t Save";
            this.btSave.UseVisualStyleBackColor = true;
            this.btSave.Click += new System.EventHandler(this.Save_Bt_Click);
            // 
            // Frequency
            // 
            this.Frequency.Increment = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.Frequency.Location = new System.Drawing.Point(96, 17);
            this.Frequency.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.Frequency.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.Frequency.Name = "Frequency";
            this.Frequency.Size = new System.Drawing.Size(92, 20);
            this.Frequency.TabIndex = 59;
            this.Frequency.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.Frequency.ValueChanged += new System.EventHandler(this.Frequency_Value_Changed);
            // 
            // Offset
            // 
            this.Offset.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.Offset.Location = new System.Drawing.Point(234, 54);
            this.Offset.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.Offset.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.Offset.Name = "Offset";
            this.Offset.Size = new System.Drawing.Size(92, 20);
            this.Offset.TabIndex = 58;
            this.Offset.ValueChanged += new System.EventHandler(this.Offset_Value_Changed);
            // 
            // Shape
            // 
            this.Shape.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Shape.FormattingEnabled = true;
            this.Shape.Items.AddRange(new object[] {
            "Carre",
            "Dent de scie",
            "Sinus",
            "Triangle"});
            this.Shape.Location = new System.Drawing.Point(234, 16);
            this.Shape.Margin = new System.Windows.Forms.Padding(2);
            this.Shape.Name = "Shape";
            this.Shape.Size = new System.Drawing.Size(92, 21);
            this.Shape.Sorted = true;
            this.Shape.TabIndex = 20;
            // 
            // Amplitude
            // 
            this.Amplitude.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.Amplitude.Location = new System.Drawing.Point(96, 54);
            this.Amplitude.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.Amplitude.Name = "Amplitude";
            this.Amplitude.Size = new System.Drawing.Size(92, 20);
            this.Amplitude.TabIndex = 57;
            this.Amplitude.ValueChanged += new System.EventHandler(this.Amplitude_Value_Changed);
            // 
            // Input_Data
            // 
            this.Input_Data.FormattingEnabled = true;
            this.Input_Data.Location = new System.Drawing.Point(363, 148);
            this.Input_Data.Margin = new System.Windows.Forms.Padding(2);
            this.Input_Data.Name = "Input_Data";
            this.Input_Data.Size = new System.Drawing.Size(262, 121);
            this.Input_Data.TabIndex = 52;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(663, 402);
            this.Controls.Add(this.gbTx);
            this.Controls.Add(this.gbCom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "App TP MINF";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CLose_Form1);
            this.gbCom.ResumeLayout(false);
            this.gbTx.ResumeLayout(false);
            this.gbTx.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Frequency)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Offset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Amplitude)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox gbCom;
        private System.Windows.Forms.ComboBox cboPortNames;
        private System.Windows.Forms.Button btOpenClose;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btSend;
        private System.Windows.Forms.ListBox Output_Data;
        private System.Windows.Forms.GroupBox gbTx;
        private System.Windows.Forms.ListBox Input_Data;
        private System.IO.Ports.SerialPort serialPort2;
        private System.Windows.Forms.Button btSave;
        private System.Windows.Forms.NumericUpDown Frequency;
        private System.Windows.Forms.NumericUpDown Offset;
        private System.Windows.Forms.ComboBox Shape;
        private System.Windows.Forms.NumericUpDown Amplitude;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}

