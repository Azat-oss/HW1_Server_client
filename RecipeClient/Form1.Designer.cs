namespace RecipeClient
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
            send = new Button();
            Response = new TextBox();
            status = new Label();
            Message = new TextBox();
            Ingredients = new ListBox();
            Search = new Button();
            listBoxRecipes = new ListBox();
            SuspendLayout();
            // 
            // send
            // 
            send.Location = new Point(32, 61);
            send.Name = "send";
            send.Size = new Size(94, 29);
            send.TabIndex = 0;
            send.Text = "send";
            send.UseVisualStyleBackColor = true;
            send.Click += send_Click;
            // 
            // Response
            // 
            Response.Location = new Point(32, 176);
            Response.Name = "Response";
            Response.Size = new Size(455, 27);
            Response.TabIndex = 1;
            Response.TextChanged += Response_TextChanged;
            // 
            // status
            // 
            status.AutoSize = true;
            status.Location = new Point(32, 119);
            status.Name = "status";
            status.Size = new Size(47, 20);
            status.TabIndex = 2;
            status.Text = "status";
            status.Click += status_Click;
            // 
            // Message
            // 
            Message.Location = new Point(159, 61);
            Message.Name = "Message";
            Message.Size = new Size(486, 27);
            Message.TabIndex = 3;
            Message.TextChanged += Message_TextChanged;
            // 
            // Ingredients
            // 
            Ingredients.FormattingEnabled = true;
            Ingredients.Location = new Point(32, 304);
            Ingredients.Name = "Ingredients";
            Ingredients.Size = new Size(202, 104);
            Ingredients.TabIndex = 4;
            Ingredients.SelectedIndexChanged += Ingredients_SelectedIndexChanged;
            // 
            // Search
            // 
            Search.Location = new Point(32, 226);
            Search.Name = "Search";
            Search.Size = new Size(202, 46);
            Search.TabIndex = 5;
            Search.Text = "Поиск по индигридиенту";
            Search.UseVisualStyleBackColor = true;
            Search.Click += Search_Click;
            // 
            // listBoxRecipes
            // 
            listBoxRecipes.FormattingEnabled = true;
            listBoxRecipes.Location = new Point(328, 304);
            listBoxRecipes.Name = "listBoxRecipes";
            listBoxRecipes.Size = new Size(460, 104);
            listBoxRecipes.TabIndex = 6;
            listBoxRecipes.SelectedIndexChanged += listBoxRecipes_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBoxRecipes);
            Controls.Add(Search);
            Controls.Add(Ingredients);
            Controls.Add(Message);
            Controls.Add(status);
            Controls.Add(Response);
            Controls.Add(send);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button send;
        private TextBox Response;
        private Label status;
        private TextBox Message;
        private ListBox Ingredients;
        private Button Search;
        private ListBox listBoxRecipes;
    }
}
