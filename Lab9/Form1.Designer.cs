namespace Lab9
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
            txtA = new TextBox();
            btnDraw = new Button();
            canvas = new Panel();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtA
            // 
            txtA.Location = new Point(40, 107);
            txtA.Name = "txtA";
            txtA.Size = new Size(140, 23);
            txtA.TabIndex = 0;
            // 
            // btnDraw
            // 
            btnDraw.Location = new Point(41, 224);
            btnDraw.Name = "btnDraw";
            btnDraw.Size = new Size(100, 41);
            btnDraw.TabIndex = 1;
            btnDraw.Text = "Побудувати";
            btnDraw.UseVisualStyleBackColor = true;
            btnDraw.Click += btnDraw_Click;
            // 
            // canvas
            // 
            canvas.BackColor = Color.White;
            canvas.Dock = DockStyle.Right;
            canvas.Location = new Point(194, 0);
            canvas.Name = "canvas";
            canvas.Size = new Size(606, 450);
            canvas.TabIndex = 2;
            canvas.Paint += canvas_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 68);
            label1.Name = "label1";
            label1.Size = new Size(139, 15);
            label1.TabIndex = 3;
            label1.Text = "Для вводу коефіцієнта a";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(canvas);
            Controls.Add(btnDraw);
            Controls.Add(txtA);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtA;
        private Button btnDraw;
        private Panel canvas;
        private Label label1;
    }
}
