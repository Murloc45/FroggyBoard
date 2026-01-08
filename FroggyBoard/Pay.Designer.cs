using System;

namespace FroggyBoard
{
    partial class Pay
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
            this.pictureBox_QR = new System.Windows.Forms.PictureBox();
            this.pictureBox_next_check = new System.Windows.Forms.PictureBox();
            this.FroggyBoard1 = new System.Windows.Forms.Button();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.pictureBox_evidence = new System.Windows.Forms.PictureBox();
            this.textBox_money_novat = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button_save_evidence = new System.Windows.Forms.Button();
            this.button_next_check = new System.Windows.Forms.Button();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox_vat = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox_money_plus_vat = new System.Windows.Forms.TextBox();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox_coupon_discount_pay = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_QR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_next_check)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_evidence)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox_QR
            // 
            this.pictureBox_QR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_QR.Image = global::FroggyBoard.Properties.Resources.QR_Code;
            this.pictureBox_QR.Location = new System.Drawing.Point(197, 160);
            this.pictureBox_QR.Name = "pictureBox_QR";
            this.pictureBox_QR.Size = new System.Drawing.Size(400, 400);
            this.pictureBox_QR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_QR.TabIndex = 0;
            this.pictureBox_QR.TabStop = false;
            // 
            // pictureBox_next_check
            // 
            this.pictureBox_next_check.BackColor = System.Drawing.Color.White;
            this.pictureBox_next_check.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_next_check.Location = new System.Drawing.Point(130, 100);
            this.pictureBox_next_check.Name = "pictureBox_next_check";
            this.pictureBox_next_check.Size = new System.Drawing.Size(1100, 520);
            this.pictureBox_next_check.TabIndex = 186;
            this.pictureBox_next_check.TabStop = false;
            this.pictureBox_next_check.Click += new System.EventHandler(this.pictureBox_next_check_Click);
            // 
            // FroggyBoard1
            // 
            this.FroggyBoard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(86)))), ((int)(((byte)(65)))));
            this.FroggyBoard1.FlatAppearance.BorderSize = 0;
            this.FroggyBoard1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FroggyBoard1.Font = new System.Drawing.Font("Tahoma", 19.8F);
            this.FroggyBoard1.ForeColor = System.Drawing.Color.White;
            this.FroggyBoard1.Location = new System.Drawing.Point(0, 20);
            this.FroggyBoard1.Name = "FroggyBoard1";
            this.FroggyBoard1.Size = new System.Drawing.Size(1385, 50);
            this.FroggyBoard1.TabIndex = 187;
            this.FroggyBoard1.Text = "FroggyBoard";
            this.FroggyBoard1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.FroggyBoard1.UseVisualStyleBackColor = false;
            this.FroggyBoard1.Click += new System.EventHandler(this.FroggyBoard1_Click_1);
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.Color.White;
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox3.Font = new System.Drawing.Font("Tahoma", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox3.Location = new System.Drawing.Point(654, 133);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new System.Drawing.Size(549, 52);
            this.textBox3.TabIndex = 188;
            this.textBox3.Text = "ชำระสินค้า";
            this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox5
            // 
            this.textBox5.BackColor = System.Drawing.Color.White;
            this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox5.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox5.Location = new System.Drawing.Point(603, 191);
            this.textBox5.Name = "textBox5";
            this.textBox5.ReadOnly = true;
            this.textBox5.Size = new System.Drawing.Size(600, 37);
            this.textBox5.TabIndex = 189;
            this.textBox5.Text = "สแกน QR Code เพื่อชำระเงิน\r\n";
            this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pictureBox_evidence
            // 
            this.pictureBox_evidence.Location = new System.Drawing.Point(654, 394);
            this.pictureBox_evidence.Name = "pictureBox_evidence";
            this.pictureBox_evidence.Size = new System.Drawing.Size(200, 200);
            this.pictureBox_evidence.TabIndex = 190;
            this.pictureBox_evidence.TabStop = false;
            this.pictureBox_evidence.Click += new System.EventHandler(this.pictureBox_evidence_Click);
            // 
            // textBox_money_novat
            // 
            this.textBox_money_novat.BackColor = System.Drawing.Color.White;
            this.textBox_money_novat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_money_novat.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox_money_novat.Location = new System.Drawing.Point(654, 252);
            this.textBox_money_novat.Name = "textBox_money_novat";
            this.textBox_money_novat.ReadOnly = true;
            this.textBox_money_novat.Size = new System.Drawing.Size(259, 40);
            this.textBox_money_novat.TabIndex = 191;
            this.textBox_money_novat.Text = "1,000,000";
            this.textBox_money_novat.TextChanged += new System.EventHandler(this.textBox_money_novat_TextChanged);
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.Color.White;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox2.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox2.Location = new System.Drawing.Point(865, 404);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(326, 33);
            this.textBox2.TabIndex = 192;
            this.textBox2.Text = "< อัพโหลดหลักฐานการชำระ";
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // button_save_evidence
            // 
            this.button_save_evidence.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(86)))), ((int)(((byte)(65)))));
            this.button_save_evidence.FlatAppearance.BorderSize = 0;
            this.button_save_evidence.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_save_evidence.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button_save_evidence.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            this.button_save_evidence.Location = new System.Drawing.Point(1045, 443);
            this.button_save_evidence.Name = "button_save_evidence";
            this.button_save_evidence.Size = new System.Drawing.Size(158, 50);
            this.button_save_evidence.TabIndex = 193;
            this.button_save_evidence.Text = "บันทึก";
            this.button_save_evidence.UseVisualStyleBackColor = false;
            this.button_save_evidence.Click += new System.EventHandler(this.button_save_evidence_Click);
            // 
            // button_next_check
            // 
            this.button_next_check.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(86)))), ((int)(((byte)(65)))));
            this.button_next_check.FlatAppearance.BorderSize = 0;
            this.button_next_check.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_next_check.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button_next_check.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            this.button_next_check.Location = new System.Drawing.Point(1045, 510);
            this.button_next_check.Name = "button_next_check";
            this.button_next_check.Size = new System.Drawing.Size(158, 50);
            this.button_next_check.TabIndex = 194;
            this.button_next_check.Text = "เสร็จสิ้น";
            this.button_next_check.UseVisualStyleBackColor = false;
            this.button_next_check.Click += new System.EventHandler(this.button_next_check_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.White;
            this.pictureBox3.Image = global::FroggyBoard.Properties.Resources.logotable;
            this.pictureBox3.Location = new System.Drawing.Point(865, 422);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(174, 172);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 195;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.White;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox1.Location = new System.Drawing.Point(654, 265);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(510, 40);
            this.textBox1.TabIndex = 196;
            this.textBox1.Text = "_______________________________________";
            // 
            // textBox_vat
            // 
            this.textBox_vat.BackColor = System.Drawing.Color.White;
            this.textBox_vat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_vat.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox_vat.Location = new System.Drawing.Point(1018, 252);
            this.textBox_vat.Name = "textBox_vat";
            this.textBox_vat.ReadOnly = true;
            this.textBox_vat.Size = new System.Drawing.Size(146, 40);
            this.textBox_vat.TabIndex = 197;
            this.textBox_vat.Text = "0.00";
            this.textBox_vat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textBox_vat.TextChanged += new System.EventHandler(this.textBox_vat_TextChanged);
            // 
            // textBox4
            // 
            this.textBox4.BackColor = System.Drawing.Color.White;
            this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox4.Location = new System.Drawing.Point(919, 265);
            this.textBox4.Name = "textBox4";
            this.textBox4.ReadOnly = true;
            this.textBox4.Size = new System.Drawing.Size(99, 25);
            this.textBox4.TabIndex = 198;
            this.textBox4.Text = "+VAT 7%";
            // 
            // textBox_money_plus_vat
            // 
            this.textBox_money_plus_vat.BackColor = System.Drawing.Color.White;
            this.textBox_money_plus_vat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_money_plus_vat.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox_money_plus_vat.Location = new System.Drawing.Point(954, 347);
            this.textBox_money_plus_vat.Name = "textBox_money_plus_vat";
            this.textBox_money_plus_vat.ReadOnly = true;
            this.textBox_money_plus_vat.Size = new System.Drawing.Size(210, 40);
            this.textBox_money_plus_vat.TabIndex = 199;
            this.textBox_money_plus_vat.Text = "1,000,000.00";
            this.textBox_money_plus_vat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textBox_money_plus_vat.TextChanged += new System.EventHandler(this.textBox_money_plus_vat_TextChanged);
            // 
            // textBox7
            // 
            this.textBox7.BackColor = System.Drawing.Color.White;
            this.textBox7.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox7.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox7.Location = new System.Drawing.Point(654, 311);
            this.textBox7.Name = "textBox7";
            this.textBox7.ReadOnly = true;
            this.textBox7.Size = new System.Drawing.Size(99, 25);
            this.textBox7.TabIndex = 200;
            this.textBox7.Text = "Coupon";
            this.textBox7.TextChanged += new System.EventHandler(this.textBox7_TextChanged);
            // 
            // textBox6
            // 
            this.textBox6.BackColor = System.Drawing.Color.White;
            this.textBox6.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox6.Location = new System.Drawing.Point(654, 347);
            this.textBox6.Name = "textBox6";
            this.textBox6.ReadOnly = true;
            this.textBox6.Size = new System.Drawing.Size(99, 25);
            this.textBox6.TabIndex = 201;
            this.textBox6.Text = "Total";
            // 
            // textBox_coupon_discount_pay
            // 
            this.textBox_coupon_discount_pay.BackColor = System.Drawing.Color.White;
            this.textBox_coupon_discount_pay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_coupon_discount_pay.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox_coupon_discount_pay.Location = new System.Drawing.Point(954, 303);
            this.textBox_coupon_discount_pay.Name = "textBox_coupon_discount_pay";
            this.textBox_coupon_discount_pay.ReadOnly = true;
            this.textBox_coupon_discount_pay.Size = new System.Drawing.Size(210, 40);
            this.textBox_coupon_discount_pay.TabIndex = 202;
            this.textBox_coupon_discount_pay.Text = "1,000,000.00";
            this.textBox_coupon_discount_pay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // Pay
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = global::FroggyBoard.Properties.Resources.BGall;
            this.ClientSize = new System.Drawing.Size(1382, 653);
            this.Controls.Add(this.textBox_coupon_discount_pay);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.textBox7);
            this.Controls.Add(this.textBox_money_plus_vat);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox_vat);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.button_next_check);
            this.Controls.Add(this.button_save_evidence);
            this.Controls.Add(this.textBox_money_novat);
            this.Controls.Add(this.pictureBox_evidence);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.FroggyBoard1);
            this.Controls.Add(this.pictureBox_QR);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.pictureBox_next_check);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Pay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Pay_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_QR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_next_check)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_evidence)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void FroggyBoard1_Click_1(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_QR;
        private System.Windows.Forms.PictureBox pictureBox_next_check;
        private System.Windows.Forms.Button FroggyBoard1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.PictureBox pictureBox_evidence;
        private System.Windows.Forms.TextBox textBox_money_novat;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button button_save_evidence;
        private System.Windows.Forms.Button button_next_check;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox_vat;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox_money_plus_vat;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.TextBox textBox_coupon_discount_pay;
    }
}