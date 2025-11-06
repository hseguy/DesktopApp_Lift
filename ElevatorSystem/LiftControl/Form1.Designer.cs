namespace LiftControl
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            btnLift = new Button();
            btnUp = new Button();
            btnDown = new Button();
            btnExit = new Button();
            liftTimer = new System.Windows.Forms.Timer(components);
            rightDoor = new Button();
            btnOpen = new Button();
            btnClose = new Button();
            doorTimer = new System.Windows.Forms.Timer(components);
            dataGridViewLogs = new DataGridView();
            liftTimerDown = new System.Windows.Forms.Timer(components);
            topleftdoor = new Button();
            toprightdoor = new Button();
            doorTimerUp = new System.Windows.Forms.Timer(components);
            top_lift_call = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            label2 = new Label();
            panel3 = new Panel();
            panel4 = new Panel();
            panel5 = new Panel();
            panel6 = new Panel();
            button3 = new Button();
            panel7 = new Panel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            panel8 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label3 = new Label();
            button4 = new Button();
            leftDoor = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLogs).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            panel8.SuspendLayout();
            SuspendLayout();
            // 
            // btnLift
            // 
            btnLift.BackgroundImage = (Image)resources.GetObject("btnLift.BackgroundImage");
            btnLift.BackgroundImageLayout = ImageLayout.Stretch;
            btnLift.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLift.Location = new Point(980, 550);
            btnLift.Margin = new Padding(4);
            btnLift.Name = "btnLift";
            btnLift.Size = new Size(303, 271);
            btnLift.TabIndex = 0;
            btnLift.UseVisualStyleBackColor = true;
            btnLift.Click += btnLift_Click;
            // 
            // btnUp
            // 
            btnUp.BackgroundImage = Properties.Resources.firstfloorbutton;
            btnUp.BackgroundImageLayout = ImageLayout.Stretch;
            btnUp.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUp.Location = new Point(122, 129);
            btnUp.Margin = new Padding(4);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(75, 75);
            btnUp.TabIndex = 1;
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnUp_Click;
            // 
            // btnDown
            // 
            btnDown.BackgroundImage = Properties.Resources.Groundfloorbutton;
            btnDown.BackgroundImageLayout = ImageLayout.Stretch;
            btnDown.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDown.Location = new Point(24, 129);
            btnDown.Margin = new Padding(4);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(75, 75);
            btnDown.TabIndex = 2;
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDown_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(192, 0, 0);
            btnExit.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.AliceBlue;
            btnExit.Location = new Point(590, 675);
            btnExit.Margin = new Padding(4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(95, 56);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // liftTimer
            // 
            liftTimer.Tick += liftTimer_Tick;
            // 
            // rightDoor
            // 
            rightDoor.BackgroundImage = (Image)resources.GetObject("rightDoor.BackgroundImage");
            rightDoor.BackgroundImageLayout = ImageLayout.Stretch;
            rightDoor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rightDoor.Location = new Point(1127, 549);
            rightDoor.Margin = new Padding(4);
            rightDoor.Name = "rightDoor";
            rightDoor.Size = new Size(150, 269);
            rightDoor.TabIndex = 5;
            rightDoor.UseVisualStyleBackColor = true;
            // 
            // btnOpen
            // 
            btnOpen.BackgroundImage = Properties.Resources.opendoorbutton;
            btnOpen.BackgroundImageLayout = ImageLayout.Stretch;
            btnOpen.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOpen.Location = new Point(121, 228);
            btnOpen.Margin = new Padding(4);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(75, 75);
            btnOpen.TabIndex = 6;
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.closedoorsbutton;
            btnClose.BackgroundImageLayout = ImageLayout.Stretch;
            btnClose.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(24, 227);
            btnClose.Margin = new Padding(4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 75);
            btnClose.TabIndex = 7;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // doorTimer
            // 
            doorTimer.Tick += doorTimer_Tick;
            // 
            // dataGridViewLogs
            // 
            dataGridViewLogs.BackgroundColor = Color.Silver;
            dataGridViewLogs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewLogs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLogs.Location = new Point(59, 205);
            dataGridViewLogs.Margin = new Padding(4);
            dataGridViewLogs.Name = "dataGridViewLogs";
            dataGridViewLogs.RowHeadersWidth = 51;
            dataGridViewLogs.Size = new Size(400, 553);
            dataGridViewLogs.TabIndex = 8;
            dataGridViewLogs.CellContentClick += dataGridViewLogs_CellContentClick;
            // 
            // liftTimerDown
            // 
            liftTimerDown.Tick += liftTimerDown_Tick;
            // 
            // topleftdoor
            // 
            topleftdoor.BackgroundImage = Properties.Resources.lift_door_left;
            topleftdoor.BackgroundImageLayout = ImageLayout.Stretch;
            topleftdoor.Location = new Point(975, -1);
            topleftdoor.Margin = new Padding(4);
            topleftdoor.Name = "topleftdoor";
            topleftdoor.Size = new Size(152, 269);
            topleftdoor.TabIndex = 9;
            topleftdoor.UseVisualStyleBackColor = true;
            topleftdoor.Click += topleftdoor_Click;
            // 
            // toprightdoor
            // 
            toprightdoor.BackgroundImage = Properties.Resources.lift_door_right;
            toprightdoor.BackgroundImageLayout = ImageLayout.Stretch;
            toprightdoor.Location = new Point(1126, -2);
            toprightdoor.Margin = new Padding(4);
            toprightdoor.Name = "toprightdoor";
            toprightdoor.Size = new Size(150, 269);
            toprightdoor.TabIndex = 10;
            toprightdoor.UseVisualStyleBackColor = true;
            // 
            // doorTimerUp
            // 
            doorTimerUp.Tick += doorTimerUp_Tick;
            // 
            // top_lift_call
            // 
            top_lift_call.BackgroundImage = Properties.Resources.icon;
            top_lift_call.BackgroundImageLayout = ImageLayout.Stretch;
            top_lift_call.Location = new Point(99, 104);
            top_lift_call.Margin = new Padding(4);
            top_lift_call.Name = "top_lift_call";
            top_lift_call.Size = new Size(36, 40);
            top_lift_call.TabIndex = 13;
            top_lift_call.Text = "\r\n";
            top_lift_call.UseVisualStyleBackColor = true;
            top_lift_call.Click += top_lift_call_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(btnOpen);
            panel1.Controls.Add(btnUp);
            panel1.Controls.Add(btnDown);
            panel1.Location = new Point(526, 292);
            panel1.Name = "panel1";
            panel1.Size = new Size(220, 364);
            panel1.TabIndex = 17;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gray;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Location = new Point(45, 191);
            panel2.Name = "panel2";
            panel2.Size = new Size(432, 582);
            panel2.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FloralWhite;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(50, 145);
            label1.Name = "label1";
            label1.Size = new Size(192, 36);
            label1.TabIndex = 19;
            label1.Text = "Elevator Logs";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveBorder;
            label2.Font = new Font("Times New Roman", 26F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(189, 27);
            label2.Name = "label2";
            label2.Size = new Size(435, 60);
            label2.TabIndex = 20;
            label2.Text = "Lift Control System";
            label2.Click += label2_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlDark;
            panel3.BackgroundImage = (Image)resources.GetObject("panel3.BackgroundImage");
            panel3.Controls.Add(top_lift_call);
            panel3.Location = new Point(797, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(178, 269);
            panel3.TabIndex = 21;
            panel3.Paint += panel3_Paint;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ControlDark;
            panel4.BackgroundImage = (Image)resources.GetObject("panel4.BackgroundImage");
            panel4.Location = new Point(1275, -1);
            panel4.Name = "panel4";
            panel4.Size = new Size(184, 269);
            panel4.TabIndex = 22;
            panel4.Paint += panel4_Paint;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.ControlDark;
            panel5.BackgroundImage = (Image)resources.GetObject("panel5.BackgroundImage");
            panel5.Location = new Point(1277, 550);
            panel5.Name = "panel5";
            panel5.Size = new Size(183, 269);
            panel5.TabIndex = 24;
            panel5.Paint += panel5_Paint;
            // 
            // panel6
            // 
            panel6.BackColor = SystemColors.ControlDark;
            panel6.BackgroundImage = (Image)resources.GetObject("panel6.BackgroundImage");
            panel6.BorderStyle = BorderStyle.Fixed3D;
            panel6.Controls.Add(button3);
            panel6.Location = new Point(798, 550);
            panel6.Name = "panel6";
            panel6.Size = new Size(186, 269);
            panel6.TabIndex = 23;
            // 
            // button3
            // 
            button3.BackgroundImage = Properties.Resources.icon;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Location = new Point(135, 104);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(32, 39);
            button3.TabIndex = 14;
            button3.UseVisualStyleBackColor = true;
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.ControlDarkDark;
            panel7.Controls.Add(flowLayoutPanel2);
            panel7.Location = new Point(800, 406);
            panel7.Name = "panel7";
            panel7.Size = new Size(672, 408);
            panel7.TabIndex = 24;
            panel7.Paint += panel7_Paint;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.BackColor = SystemColors.ControlLight;
            flowLayoutPanel2.BackgroundImage = (Image)resources.GetObject("flowLayoutPanel2.BackgroundImage");
            flowLayoutPanel2.Location = new Point(0, -3);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(660, 150);
            flowLayoutPanel2.TabIndex = 15;
            // 
            // panel8
            // 
            panel8.BackColor = SystemColors.ControlDarkDark;
            panel8.Controls.Add(flowLayoutPanel1);
            panel8.Location = new Point(798, 1);
            panel8.Name = "panel8";
            panel8.Size = new Size(688, 409);
            panel8.TabIndex = 25;
            panel8.Paint += panel8_Paint;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.ControlLight;
            flowLayoutPanel1.BackgroundImage = (Image)resources.GetObject("flowLayoutPanel1.BackgroundImage");
            flowLayoutPanel1.Location = new Point(0, 263);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(662, 150);
            flowLayoutPanel1.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ButtonShadow;
            label3.Font = new Font("Times New Roman", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Snow;
            label3.Location = new Point(527, 322);
            label3.Name = "label3";
            label3.Size = new Size(218, 34);
            label3.TabIndex = 20;
            label3.Text = "Control your Lift";
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(192, 0, 0);
            button4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.AliceBlue;
            button4.Location = new Point(348, 141);
            button4.Margin = new Padding(4);
            button4.Name = "button4";
            button4.Size = new Size(95, 46);
            button4.TabIndex = 26;
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // leftDoor
            // 
            leftDoor.BackgroundImage = (Image)resources.GetObject("leftDoor.BackgroundImage");
            leftDoor.BackgroundImageLayout = ImageLayout.Stretch;
            leftDoor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            leftDoor.Location = new Point(978, 549);
            leftDoor.Margin = new Padding(4);
            leftDoor.Name = "leftDoor";
            leftDoor.Size = new Size(150, 269);
            leftDoor.TabIndex = 4;
            leftDoor.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.BackColor = Color.Gray;
            button5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.AliceBlue;
            button5.Location = new Point(249, 141);
            button5.Margin = new Padding(4);
            button5.Name = "button5";
            button5.Size = new Size(95, 46);
            button5.TabIndex = 27;
            button5.Text = "Clear";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSeaGreen;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1460, 814);
            Controls.Add(label3);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(panel6);
            Controls.Add(panel3);
            Controls.Add(panel4);
            Controls.Add(toprightdoor);
            Controls.Add(topleftdoor);
            Controls.Add(panel5);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnExit);
            Controls.Add(dataGridViewLogs);
            Controls.Add(panel2);
            Controls.Add(rightDoor);
            Controls.Add(leftDoor);
            Controls.Add(btnLift);
            Controls.Add(panel7);
            Controls.Add(panel8);
            Controls.Add(panel1);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewLogs).EndInit();
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel8.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLift;
		private Button btnUp;
		private Button btnDown;
		private Button btnExit;
		private System.Windows.Forms.Timer liftTimer;
		private Button rightDoor;
		private Button btnOpen;
		private Button btnClose;
		private System.Windows.Forms.Timer doorTimer;
		private DataGridView dataGridViewLogs;
		private System.Windows.Forms.Timer liftTimerDown;
        private Button topleftdoor;
        private Button toprightdoor;
        private System.Windows.Forms.Timer doorTimerUp;
        private Button top_lift_call;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Panel panel7;
        private Panel panel8;
        private Label label3;
        private Button button3;
        private Panel panel9;
        private FlowLayoutPanel flowLayoutPanel2;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button button4;
        private Button leftDoor;
        private Button button5;
    }
}
