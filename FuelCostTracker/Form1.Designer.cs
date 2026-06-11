namespace FuelCostTracker
{
    partial class FuelCostTracker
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
            milesLabel = new Label();
            milesTextBox = new TextBox();
            mpgTextBox = new TextBox();
            mpgLabel = new Label();
            gasPriceTextBox = new TextBox();
            gasPriceLabel = new Label();
            calcualteButton = new Button();
            resultTextBox = new TextBox();
            resultLabel = new Label();
            tripInfoGroupBox = new GroupBox();
            estimatedCostGroupBox = new GroupBox();
            titleLabel = new Label();
            gasStopsTextbox = new TextBox();
            gasStopsLabel = new Label();
            tripInfoGroupBox.SuspendLayout();
            estimatedCostGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // milesLabel
            // 
            milesLabel.AutoSize = true;
            milesLabel.Location = new Point(66, 90);
            milesLabel.Margin = new Padding(7, 0, 7, 0);
            milesLabel.Name = "milesLabel";
            milesLabel.Size = new Size(373, 55);
            milesLabel.TabIndex = 0;
            milesLabel.Text = "Trip Distance (miles): ";
            // 
            // milesTextBox
            // 
            milesTextBox.Location = new Point(506, 81);
            milesTextBox.Margin = new Padding(7, 5, 7, 5);
            milesTextBox.Name = "milesTextBox";
            milesTextBox.Size = new Size(454, 54);
            milesTextBox.TabIndex = 1;
            milesTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // mpgTextBox
            // 
            mpgTextBox.Location = new Point(506, 190);
            mpgTextBox.Margin = new Padding(7, 5, 7, 5);
            mpgTextBox.Name = "mpgTextBox";
            mpgTextBox.Size = new Size(454, 54);
            mpgTextBox.TabIndex = 3;
            mpgTextBox.Text = "41";
            mpgTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // mpgLabel
            // 
            mpgLabel.AutoSize = true;
            mpgLabel.Location = new Point(66, 200);
            mpgLabel.Margin = new Padding(7, 0, 7, 0);
            mpgLabel.Name = "mpgLabel";
            mpgLabel.Size = new Size(239, 55);
            mpgLabel.TabIndex = 2;
            mpgLabel.Text = "Vehicle MPG: ";
            // 
            // gasPriceTextBox
            // 
            gasPriceTextBox.Location = new Point(506, 286);
            gasPriceTextBox.Margin = new Padding(7, 5, 7, 5);
            gasPriceTextBox.Name = "gasPriceTextBox";
            gasPriceTextBox.Size = new Size(454, 54);
            gasPriceTextBox.TabIndex = 5;
            gasPriceTextBox.Text = "4.50";
            gasPriceTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // gasPriceLabel
            // 
            gasPriceLabel.AutoSize = true;
            gasPriceLabel.Location = new Point(66, 286);
            gasPriceLabel.Margin = new Padding(7, 0, 7, 0);
            gasPriceLabel.Name = "gasPriceLabel";
            gasPriceLabel.Size = new Size(307, 55);
            gasPriceLabel.TabIndex = 4;
            gasPriceLabel.Text = "Gas Price ($/gal): ";
            // 
            // calcualteButton
            // 
            calcualteButton.BackColor = Color.Azure;
            calcualteButton.Location = new Point(95, 409);
            calcualteButton.Margin = new Padding(7, 5, 7, 5);
            calcualteButton.Name = "calcualteButton";
            calcualteButton.Size = new Size(799, 157);
            calcualteButton.TabIndex = 6;
            calcualteButton.Text = "Calculate Fuel Cost";
            calcualteButton.UseVisualStyleBackColor = false;
            calcualteButton.Click += calcualteButton_Click;
            // 
            // resultTextBox
            // 
            resultTextBox.BackColor = Color.Cornsilk;
            resultTextBox.BorderStyle = BorderStyle.FixedSingle;
            resultTextBox.Location = new Point(506, 56);
            resultTextBox.Margin = new Padding(7, 5, 7, 5);
            resultTextBox.Name = "resultTextBox";
            resultTextBox.ReadOnly = true;
            resultTextBox.ScrollBars = ScrollBars.Vertical;
            resultTextBox.Size = new Size(454, 54);
            resultTextBox.TabIndex = 8;
            resultTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(66, 55);
            resultLabel.Margin = new Padding(7, 0, 7, 0);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(358, 55);
            resultLabel.TabIndex = 7;
            resultLabel.Text = "Estimate Fuel Cost: ";
            // 
            // tripInfoGroupBox
            // 
            tripInfoGroupBox.Controls.Add(calcualteButton);
            tripInfoGroupBox.Controls.Add(gasPriceTextBox);
            tripInfoGroupBox.Controls.Add(gasPriceLabel);
            tripInfoGroupBox.Controls.Add(mpgTextBox);
            tripInfoGroupBox.Controls.Add(mpgLabel);
            tripInfoGroupBox.Controls.Add(milesTextBox);
            tripInfoGroupBox.Controls.Add(milesLabel);
            tripInfoGroupBox.Font = new Font("Sitka Heading", 14F);
            tripInfoGroupBox.Location = new Point(142, 116);
            tripInfoGroupBox.Margin = new Padding(3, 4, 3, 4);
            tripInfoGroupBox.Name = "tripInfoGroupBox";
            tripInfoGroupBox.Padding = new Padding(3, 4, 3, 4);
            tripInfoGroupBox.Size = new Size(1022, 632);
            tripInfoGroupBox.TabIndex = 9;
            tripInfoGroupBox.TabStop = false;
            tripInfoGroupBox.Text = "Karin's Trip Information";
            // 
            // estimatedCostGroupBox
            // 
            estimatedCostGroupBox.Controls.Add(gasStopsTextbox);
            estimatedCostGroupBox.Controls.Add(gasStopsLabel);
            estimatedCostGroupBox.Controls.Add(resultTextBox);
            estimatedCostGroupBox.Controls.Add(resultLabel);
            estimatedCostGroupBox.Font = new Font("Sitka Heading", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            estimatedCostGroupBox.Location = new Point(142, 795);
            estimatedCostGroupBox.Margin = new Padding(3, 4, 3, 4);
            estimatedCostGroupBox.Name = "estimatedCostGroupBox";
            estimatedCostGroupBox.Padding = new Padding(3, 4, 3, 4);
            estimatedCostGroupBox.Size = new Size(1029, 258);
            estimatedCostGroupBox.TabIndex = 10;
            estimatedCostGroupBox.TabStop = false;
            estimatedCostGroupBox.Text = "Results";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Plantagenet Cherokee", 16.125F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(387, 14);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(528, 58);
            titleLabel.TabIndex = 11;
            titleLabel.Text = "Karin's Fuel Cost Tracker";
            // 
            // gasStopsTextbox
            // 
            gasStopsTextbox.BackColor = Color.Cornsilk;
            gasStopsTextbox.BorderStyle = BorderStyle.FixedSingle;
            gasStopsTextbox.Location = new Point(506, 146);
            gasStopsTextbox.Margin = new Padding(7, 5, 7, 5);
            gasStopsTextbox.Name = "gasStopsTextbox";
            gasStopsTextbox.ReadOnly = true;
            gasStopsTextbox.ScrollBars = ScrollBars.Vertical;
            gasStopsTextbox.Size = new Size(454, 54);
            gasStopsTextbox.TabIndex = 10;
            gasStopsTextbox.TextAlign = HorizontalAlignment.Center;
            // 
            // gasStopsLabel
            // 
            gasStopsLabel.AutoSize = true;
            gasStopsLabel.Location = new Point(84, 145);
            gasStopsLabel.Margin = new Padding(7, 0, 7, 0);
            gasStopsLabel.Name = "gasStopsLabel";
            gasStopsLabel.Size = new Size(331, 55);
            gasStopsLabel.TabIndex = 9;
            gasStopsLabel.Text = "Gas Stops Needed:";
            // 
            // FuelCostTracker
            // 
            AutoScaleDimensions = new SizeF(22F, 51F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1290, 1101);
            Controls.Add(titleLabel);
            Controls.Add(estimatedCostGroupBox);
            Controls.Add(tripInfoGroupBox);
            Font = new Font("Papyrus", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(7, 5, 7, 5);
            Name = "FuelCostTracker";
            Padding = new Padding(11, 14, 11, 14);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fuel Cost Tracker";
            tripInfoGroupBox.ResumeLayout(false);
            tripInfoGroupBox.PerformLayout();
            estimatedCostGroupBox.ResumeLayout(false);
            estimatedCostGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label milesLabel;
        private TextBox milesTextBox;
        private TextBox mpgTextBox;
        private Label mpgLabel;
        private TextBox gasPriceTextBox;
        private Label gasPriceLabel;
        private Button calcualteButton;
        private TextBox resultTextBox;
        private Label resultLabel;
        private GroupBox tripInfoGroupBox;
        private GroupBox estimatedCostGroupBox;
        private Label titleLabel;
        private TextBox gasStopsTextbox;
        private Label gasStopsLabel;
    }
}
