namespace App_511_Radio
{
    partial class StationControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            stationIcon = new PictureBox();
            playPauseButton = new Button();
            stationName = new Label();
            ((System.ComponentModel.ISupportInitialize)stationIcon).BeginInit();
            SuspendLayout();
            // 
            // stationIcon
            // 
            stationIcon.Location = new Point(20, 54);
            stationIcon.Name = "stationIcon";
            stationIcon.Size = new Size(64, 64);
            stationIcon.SizeMode = PictureBoxSizeMode.Zoom;
            stationIcon.TabIndex = 0;
            stationIcon.TabStop = false;
            // 
            // playPauseButton
            // 
            playPauseButton.Location = new Point(123, 89);
            playPauseButton.Name = "playPauseButton";
            playPauseButton.Size = new Size(94, 29);
            playPauseButton.TabIndex = 1;
            playPauseButton.Text = "Play";
            playPauseButton.UseVisualStyleBackColor = true;
            playPauseButton.Click += playPauseButton_Click;
            // 
            // stationName
            // 
            stationName.AutoSize = true;
            stationName.Location = new Point(20, 11);
            stationName.Name = "stationName";
            stationName.Size = new Size(66, 20);
            stationName.TabIndex = 2;
            stationName.Text = "<name>";
            // 
            // StationControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            Controls.Add(stationName);
            Controls.Add(playPauseButton);
            Controls.Add(stationIcon);
            Name = "StationControl";
            Size = new Size(229, 134);
            Load += StationControl_Load;
            ((System.ComponentModel.ISupportInitialize)stationIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox stationIcon;
        private Button playPauseButton;
        private Label stationName;
    }
}
