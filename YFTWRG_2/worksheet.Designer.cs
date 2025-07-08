namespace YFTWRG_2
{
    partial class worksheet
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.Time_cost_value = new System.Windows.Forms.Label();
            this.Material_Cost_value = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.Main_Freight = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.Time_cost_value);
            this.panel1.Controls.Add(this.Material_Cost_value);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 350);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 100);
            this.panel1.TabIndex = 0;
            // 
            // Time_cost_value
            // 
            this.Time_cost_value.AutoSize = true;
            this.Time_cost_value.Font = new System.Drawing.Font("MS UI Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Time_cost_value.Location = new System.Drawing.Point(510, 41);
            this.Time_cost_value.Name = "Time_cost_value";
            this.Time_cost_value.Size = new System.Drawing.Size(22, 23);
            this.Time_cost_value.TabIndex = 5;
            this.Time_cost_value.Text = "0";
            // 
            // Material_Cost_value
            // 
            this.Material_Cost_value.AutoSize = true;
            this.Material_Cost_value.Font = new System.Drawing.Font("MS UI Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Material_Cost_value.Location = new System.Drawing.Point(165, 41);
            this.Material_Cost_value.Name = "Material_Cost_value";
            this.Material_Cost_value.Size = new System.Drawing.Size(22, 46);
            this.Material_Cost_value.TabIndex = 4;
            this.Material_Cost_value.Text = "\r\n0";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("MS UI Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label3.Location = new System.Drawing.Point(3, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(184, 35);
            this.label3.TabIndex = 3;
            this.label3.Text = "Material Costs";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(645, 26);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(143, 43);
            this.button1.TabIndex = 2;
            this.button1.Text = "Register";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("MS UI Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label2.Location = new System.Drawing.Point(319, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 50);
            this.label2.TabIndex = 1;
            this.label2.Text = "Time Costs";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Main_Freight
            // 
            this.Main_Freight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Main_Freight.Location = new System.Drawing.Point(0, 0);
            this.Main_Freight.Name = "Main_Freight";
            this.Main_Freight.Size = new System.Drawing.Size(800, 350);
            this.Main_Freight.TabIndex = 1;
            this.Main_Freight.Paint += new System.Windows.Forms.PaintEventHandler(this.Main_Freight_Paint);
            // 
            // worksheet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Main_Freight);
            this.Controls.Add(this.panel1);
            this.Name = "worksheet";
            this.Text = "worksheet";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.worksheet_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel Main_Freight;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label Material_Cost_value;
        private System.Windows.Forms.Label Time_cost_value;
    }
}