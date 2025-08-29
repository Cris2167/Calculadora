using System.Windows.Forms;

namespace calculadora
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.button18 = new System.Windows.Forms.Button();
            this.button19 = new System.Windows.Forms.Button();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.button20 = new System.Windows.Forms.Button();
            this.button21 = new System.Windows.Forms.Button();
            this.button22 = new System.Windows.Forms.Button();
            this.button23 = new System.Windows.Forms.Button();
            this.button24 = new System.Windows.Forms.Button();
            this.button25 = new System.Windows.Forms.Button();
            this.button26 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Silver;
            this.button1.Location = new System.Drawing.Point(369, 431);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(73, 57);
            this.button1.TabIndex = 1;
            this.button1.Text = "+";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.btnOperador_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Silver;
            this.button2.Location = new System.Drawing.Point(369, 359);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(73, 57);
            this.button2.TabIndex = 2;
            this.button2.Text = "-";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.btnOperador_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Silver;
            this.button3.Location = new System.Drawing.Point(369, 282);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(73, 57);
            this.button3.TabIndex = 3;
            this.button3.Text = "x";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.btnOperador_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Silver;
            this.button4.Location = new System.Drawing.Point(369, 208);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(73, 57);
            this.button4.TabIndex = 4;
            this.button4.Text = "/";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.btnOperador_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Silver;
            this.button5.Location = new System.Drawing.Point(273, 136);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(73, 57);
            this.button5.TabIndex = 5;
            this.button5.Text = "C";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.btnC_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.Salmon;
            this.button6.Location = new System.Drawing.Point(369, 136);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(73, 57);
            this.button6.TabIndex = 6;
            this.button6.Text = "CE";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.btnCE_Click);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.Salmon;
            this.button7.Location = new System.Drawing.Point(369, 494);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(73, 55);
            this.button7.TabIndex = 7;
            this.button7.Text = "=";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.btnIgual_Click);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(145, 492);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(83, 57);
            this.button8.TabIndex = 8;
            this.button8.Text = "0";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(263, 492);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(83, 57);
            this.button9.TabIndex = 9;
            this.button9.Text = ".";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.btnPunto_Click);
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(12, 492);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(83, 57);
            this.button10.TabIndex = 10;
            this.button10.Text = "+/-";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.btnMasMenos_Click);
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(12, 418);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(83, 57);
            this.button11.TabIndex = 11;
            this.button11.Text = "1";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(263, 418);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(83, 57);
            this.button13.TabIndex = 13;
            this.button13.Text = "3";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(145, 418);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(83, 57);
            this.button12.TabIndex = 12;
            this.button12.Text = "2";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // button14
            // 
            this.button14.Location = new System.Drawing.Point(12, 345);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(83, 57);
            this.button14.TabIndex = 14;
            this.button14.Text = "4";
            this.button14.UseVisualStyleBackColor = true;
            this.button14.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // button15
            // 
            this.button15.Location = new System.Drawing.Point(145, 345);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(83, 57);
            this.button15.TabIndex = 15;
            this.button15.Text = "5";
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // button16
            // 
            this.button16.Location = new System.Drawing.Point(263, 345);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(83, 57);
            this.button16.TabIndex = 16;
            this.button16.Text = "6";
            this.button16.UseVisualStyleBackColor = true;
            this.button16.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(145, 270);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(83, 57);
            this.button17.TabIndex = 17;
            this.button17.Text = "9";
            this.button17.UseVisualStyleBackColor = true;
            this.button17.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // button18
            // 
            this.button18.Location = new System.Drawing.Point(12, 270);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(83, 57);
            this.button18.TabIndex = 18;
            this.button18.Text = "8";
            this.button18.UseVisualStyleBackColor = true;
            this.button18.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // button19
            // 
            this.button19.Location = new System.Drawing.Point(263, 270);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(83, 57);
            this.button19.TabIndex = 19;
            this.button19.Text = "7";
            this.button19.UseVisualStyleBackColor = true;
            this.button19.Click += new System.EventHandler(this.btnNumero_Click);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(12, 136);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(48, 20);
            this.radioButton1.TabIndex = 20;
            this.radioButton1.Text = "MC";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.btnMC_Click);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(76, 136);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(49, 20);
            this.radioButton2.TabIndex = 21;
            this.radioButton2.Text = "MR";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.btnMR_Click);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(145, 136);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(43, 20);
            this.radioButton3.TabIndex = 22;
            this.radioButton3.Text = "M-";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.btnMMenos_Click);
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(208, 136);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(46, 20);
            this.radioButton4.TabIndex = 23;
            this.radioButton4.Text = "M+";
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.CheckedChanged += new System.EventHandler(this.btnMMas_Click);
            // 
            // button20
            // 
            this.button20.BackColor = System.Drawing.Color.Silver;
            this.button20.Location = new System.Drawing.Point(12, 173);
            this.button20.Name = "button20";
            this.button20.Size = new System.Drawing.Size(73, 31);
            this.button20.TabIndex = 24;
            this.button20.Text = "Log";
            this.button20.UseVisualStyleBackColor = false;
            this.button20.Click += new System.EventHandler(this.btnLog_Click);
            // 
            // button21
            // 
            this.button21.BackColor = System.Drawing.Color.Silver;
            this.button21.Location = new System.Drawing.Point(91, 173);
            this.button21.Name = "button21";
            this.button21.Size = new System.Drawing.Size(73, 31);
            this.button21.TabIndex = 25;
            this.button21.Text = "π(Pi)";
            this.button21.UseVisualStyleBackColor = false;
            this.button21.Click += new System.EventHandler(this.btnPi_Click);
            // 
            // button22
            // 
            this.button22.BackColor = System.Drawing.Color.Silver;
            this.button22.Location = new System.Drawing.Point(12, 220);
            this.button22.Name = "button22";
            this.button22.Size = new System.Drawing.Size(73, 31);
            this.button22.TabIndex = 26;
            this.button22.Text = "√";
            this.button22.UseVisualStyleBackColor = false;
            this.button22.Click += new System.EventHandler(this.btnRaiz_Click);
            // 
            // button23
            // 
            this.button23.Location = new System.Drawing.Point(0, 0);
            this.button23.Name = "button23";
            this.button23.Size = new System.Drawing.Size(75, 23);
            this.button23.TabIndex = 0;
            // 
            // button24
            // 
            this.button24.BackColor = System.Drawing.Color.Silver;
            this.button24.Location = new System.Drawing.Point(170, 173);
            this.button24.Name = "button24";
            this.button24.Size = new System.Drawing.Size(73, 31);
            this.button24.TabIndex = 27;
            this.button24.Text = "^";
            this.button24.UseVisualStyleBackColor = false;
            this.button24.Click += new System.EventHandler(this.btnPotencia_Click);
            // 
            // button25
            // 
            this.button25.Location = new System.Drawing.Point(0, 0);
            this.button25.Name = "button25";
            this.button25.Size = new System.Drawing.Size(75, 23);
            this.button25.TabIndex = 0;
            // 
            // button26
            // 
            this.button26.BackColor = System.Drawing.Color.Silver;
            this.button26.Location = new System.Drawing.Point(273, 207);
            this.button26.Name = "button26";
            this.button26.Size = new System.Drawing.Size(73, 57);
            this.button26.TabIndex = 28;
            this.button26.Text = "%";
            this.button26.UseVisualStyleBackColor = false;
            this.button26.Click += new System.EventHandler(this.btnPorcentaje_Click);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.DarkGray;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(12, 12);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(430, 95);
            this.textBox1.TabIndex = 33;
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(454, 561);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button26);
            this.Controls.Add(this.button24);
            this.Controls.Add(this.button22);
            this.Controls.Add(this.button21);
            this.Controls.Add(this.button20);
            this.Controls.Add(this.radioButton4);
            this.Controls.Add(this.radioButton3);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.button19);
            this.Controls.Add(this.button18);
            this.Controls.Add(this.button17);
            this.Controls.Add(this.button16);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.button14);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.button13);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Calculadora";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.Button button16;
        private System.Windows.Forms.Button button17;
        private System.Windows.Forms.Button button18;
        private System.Windows.Forms.Button button19;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.Button button20;
        private System.Windows.Forms.Button button21;
        private System.Windows.Forms.Button button22;
        private Button button23;
        private System.Windows.Forms.Button button24;
        private Button button25;
        private System.Windows.Forms.Button button26;
        private System.Windows.Forms.TextBox textBox1;
    }
}