namespace ConnectionString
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
            listBox1 = new ListBox();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            button2 = new Button();
            listBox2 = new ListBox();
            button4 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            listBox3 = new ListBox();
            button6 = new Button();
            dataGridView2 = new DataGridView();
            listView1 = new ListView();
            button7 = new Button();
            button5 = new Button();
            textBox5 = new TextBox();
            listBox4 = new ListBox();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(31, 12);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(237, 124);
            listBox1.TabIndex = 0;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(31, 142);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "Sunucular 1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(745, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(237, 124);
            dataGridView1.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(399, 142);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 3;
            button2.Text = "Sunucular 2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(399, 12);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(218, 124);
            listBox2.TabIndex = 4;
            listBox2.SelectedIndexChanged += listBox2_SelectedIndexChanged;
            // 
            // button4
            // 
            button4.Location = new Point(31, 357);
            button4.Name = "button4";
            button4.Size = new Size(113, 29);
            button4.TabIndex = 5;
            button4.Text = "Veri Tabanları";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(337, 225);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(169, 27);
            textBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(337, 258);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(169, 27);
            textBox2.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(520, 225);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(172, 27);
            textBox3.TabIndex = 8;
            textBox3.Text = "sa";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(520, 258);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(172, 27);
            textBox4.TabIndex = 9;
            textBox4.Text = "123";
            // 
            // listBox3
            // 
            listBox3.FormattingEnabled = true;
            listBox3.Location = new Point(31, 227);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(237, 124);
            listBox3.TabIndex = 10;
            listBox3.SelectedIndexChanged += listBox3_SelectedIndexChanged;
            // 
            // button6
            // 
            button6.Location = new Point(745, 361);
            button6.Name = "button6";
            button6.Size = new Size(94, 29);
            button6.TabIndex = 11;
            button6.Text = "Tablolar";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(31, 440);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(475, 134);
            dataGridView2.TabIndex = 12;
            // 
            // listView1
            // 
            listView1.Location = new Point(520, 440);
            listView1.Name = "listView1";
            listView1.Size = new Size(485, 134);
            listView1.TabIndex = 13;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // button7
            // 
            button7.Location = new Point(469, 580);
            button7.Name = "button7";
            button7.Size = new Size(94, 29);
            button7.TabIndex = 14;
            button7.Text = "Kayıtlar";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button5
            // 
            button5.Location = new Point(337, 370);
            button5.Name = "button5";
            button5.Size = new Size(151, 29);
            button5.TabIndex = 15;
            button5.Text = "ConnectionString";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(337, 324);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(355, 27);
            textBox5.TabIndex = 16;
            // 
            // listBox4
            // 
            listBox4.FormattingEnabled = true;
            listBox4.Location = new Point(745, 207);
            listBox4.Name = "listBox4";
            listBox4.Size = new Size(237, 144);
            listBox4.TabIndex = 17;
            // 
            // button3
            // 
            button3.Location = new Point(745, 142);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 18;
            button3.Text = "Sunucular 3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 640);
            Controls.Add(button3);
            Controls.Add(listBox4);
            Controls.Add(textBox5);
            Controls.Add(button5);
            Controls.Add(button7);
            Controls.Add(listView1);
            Controls.Add(dataGridView2);
            Controls.Add(button6);
            Controls.Add(listBox3);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(button4);
            Controls.Add(listBox2);
            Controls.Add(button2);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private Button button1;
        private DataGridView dataGridView1;
        private Button button2;
        private ListBox listBox2;
        private Button button4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private ListBox listBox3;
        private Button button6;
        private DataGridView dataGridView2;
        private ListView listView1;
        private Button button7;
        private Button button5;
        private TextBox textBox5;
        private ListBox listBox4;
        private Button button3;
    }
}
