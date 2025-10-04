namespace RecipeServer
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
            start = new Button();
            stop = new Button();
            status = new Label();
            log = new TextBox();
            ShowAll = new Button();
            SuspendLayout();
            // 
            // start
            // 
            start.Location = new Point(53, 41);
            start.Name = "start";
            start.Size = new Size(94, 29);
            start.TabIndex = 0;
            start.Text = "start";
            start.UseVisualStyleBackColor = true;
            start.Click += start_Click;
            // 
            // stop
            // 
            stop.Location = new Point(239, 45);
            stop.Name = "stop";
            stop.Size = new Size(94, 29);
            stop.TabIndex = 1;
            stop.Text = "stop";
            stop.UseVisualStyleBackColor = true;
            stop.Click += stop_Click;
            // 
            // status
            // 
            status.AutoSize = true;
            status.Location = new Point(53, 170);
            status.Name = "status";
            status.Size = new Size(47, 20);
            status.TabIndex = 2;
            status.Text = "status";
            status.Click += status_Click;
            // 
            // log
            // 
            log.Location = new Point(53, 207);
            log.Name = "log";
            log.Size = new Size(649, 27);
            log.TabIndex = 3;
            log.TextChanged += log_TextChanged;
            // 
            // ShowAll
            // 
            ShowAll.Location = new Point(413, 50);
            ShowAll.Name = "ShowAll";
            ShowAll.Size = new Size(94, 29);
            ShowAll.TabIndex = 4;
            ShowAll.Text = "ShowAll";
            ShowAll.UseVisualStyleBackColor = true;
            ShowAll.Click += ShowAll_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ShowAll);
            Controls.Add(log);
            Controls.Add(status);
            Controls.Add(stop);
            Controls.Add(start);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button start;
        private Button stop;
        private Label status;
        private TextBox log;
        private Button ShowAll;
    }
}
