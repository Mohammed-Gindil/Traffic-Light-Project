namespace Traffic_Light_Project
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
            this.ctrlTraficeLigth1 = new Traffic_Light_Project.ctrlTraficeLigth();
            this.SuspendLayout();
            // 
            // ctrlTraficeLigth1
            // 
            this.ctrlTraficeLigth1.CurrentLight = Traffic_Light_Project.ctrlTraficeLigth.enLigth.Red;
            this.ctrlTraficeLigth1.GreenTime = 3;
            this.ctrlTraficeLigth1.Location = new System.Drawing.Point(229, 54);
            this.ctrlTraficeLigth1.Name = "ctrlTraficeLigth1";
            this.ctrlTraficeLigth1.ReadTime = 10;
            this.ctrlTraficeLigth1.Size = new System.Drawing.Size(147, 321);
            this.ctrlTraficeLigth1.TabIndex = 0;
            this.ctrlTraficeLigth1.YellowTime = 6;
            this.ctrlTraficeLigth1.OnRedlighton += new System.EventHandler<Traffic_Light_Project.ctrlTraficeLigth.TrafficLigthEventArgs>(this.ctrlTraficeLigth1_OnRedlighton);
            this.ctrlTraficeLigth1.OnyellowLightOn += new System.EventHandler<Traffic_Light_Project.ctrlTraficeLigth.TrafficLigthEventArgs>(this.ctrlTraficeLigth1_OnyellowLightOn);
            this.ctrlTraficeLigth1.OnGreenlighton += new System.EventHandler<Traffic_Light_Project.ctrlTraficeLigth.TrafficLigthEventArgs>(this.ctrlTraficeLigth1_OnGreenlighton);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ctrlTraficeLigth1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlTraficeLigth ctrlTraficeLigth1;
    }
}

