namespace LogicGateSimulator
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
            this.sidebar = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.output = new System.Windows.Forms.PictureBox();
            this.andGate = new System.Windows.Forms.PictureBox();
            this.input = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.optionEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.optionClear = new System.Windows.Forms.ToolStripMenuItem();
            this.optionDownload = new System.Windows.Forms.ToolStripMenuItem();
            this.optionCreate = new System.Windows.Forms.ToolStripMenuItem();
            this.optionBoolExp = new System.Windows.Forms.ToolStripMenuItem();
            this.optionTruthTable = new System.Windows.Forms.ToolStripMenuItem();
            this.canvas = new System.Windows.Forms.Panel();
            this.sidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.output)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.andGate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.input)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.LightSlateGray;
            this.sidebar.Controls.Add(this.label4);
            this.sidebar.Controls.Add(this.label6);
            this.sidebar.Controls.Add(this.label7);
            this.sidebar.Controls.Add(this.label5);
            this.sidebar.Controls.Add(this.label3);
            this.sidebar.Controls.Add(this.label2);
            this.sidebar.Controls.Add(this.label1);
            this.sidebar.Controls.Add(this.pictureBox2);
            this.sidebar.Controls.Add(this.pictureBox7);
            this.sidebar.Controls.Add(this.pictureBox3);
            this.sidebar.Controls.Add(this.pictureBox4);
            this.sidebar.Controls.Add(this.pictureBox5);
            this.sidebar.Controls.Add(this.output);
            this.sidebar.Controls.Add(this.andGate);
            this.sidebar.Controls.Add(this.input);
            this.sidebar.Controls.Add(this.menuStrip1);
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(220, 646);
            this.sidebar.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(52, 222);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "LOGIC GATES";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(137, 464);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(36, 20);
            this.label6.TabIndex = 12;
            this.label6.Text = "xor";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(123, 159);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 20);
            this.label7.TabIndex = 13;
            this.label7.Text = "output";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(48, 464);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 20);
            this.label5.TabIndex = 11;
            this.label5.Text = "not";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(143, 349);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(27, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "or";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(49, 349);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "and";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(38, 159);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "input";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(119, 498);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(70, 70);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Location = new System.Drawing.Point(30, 498);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(70, 70);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox7.TabIndex = 7;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::LogicGateSimulator.Resource1.xorgate;
            this.pictureBox3.Location = new System.Drawing.Point(119, 385);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(70, 70);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Tag = "XOR";
            this.pictureBox3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SidebarPb_MouseDown);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::LogicGateSimulator.Resource1.notgate;
            this.pictureBox4.Location = new System.Drawing.Point(30, 385);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(70, 70);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 4;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Tag = "NOT";
            this.pictureBox4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SidebarPb_MouseDown);
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::LogicGateSimulator.Resource1.orgate;
            this.pictureBox5.Location = new System.Drawing.Point(119, 271);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(70, 70);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 5;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Tag = "OR";
            this.pictureBox5.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SidebarPb_MouseDown);
            // 
            // output
            // 
            this.output.Image = global::LogicGateSimulator.Resource1.output;
            this.output.Location = new System.Drawing.Point(119, 81);
            this.output.Name = "output";
            this.output.Size = new System.Drawing.Size(70, 70);
            this.output.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.output.TabIndex = 6;
            this.output.TabStop = false;
            this.output.Tag = "OUTPUT";
            this.output.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SidebarPb_MouseDown);
            // 
            // andGate
            // 
            this.andGate.Image = global::LogicGateSimulator.Resource1.andgate;
            this.andGate.Location = new System.Drawing.Point(30, 271);
            this.andGate.Name = "andGate";
            this.andGate.Size = new System.Drawing.Size(70, 70);
            this.andGate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.andGate.TabIndex = 2;
            this.andGate.TabStop = false;
            this.andGate.Tag = "AND";
            this.andGate.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SidebarPb_MouseDown);
            // 
            // input
            // 
            this.input.Image = global::LogicGateSimulator.Resource1.input;
            this.input.Location = new System.Drawing.Point(30, 81);
            this.input.Name = "input";
            this.input.Size = new System.Drawing.Size(70, 70);
            this.input.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.input.TabIndex = 1;
            this.input.TabStop = false;
            this.input.Tag = "INPUT";
            this.input.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SidebarPb_MouseDown);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.optionEdit,
            this.optionCreate});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(220, 28);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // optionEdit
            // 
            this.optionEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.optionClear,
            this.optionDownload});
            this.optionEdit.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optionEdit.Name = "optionEdit";
            this.optionEdit.Size = new System.Drawing.Size(59, 24);
            this.optionEdit.Text = "Edit";
            // 
            // optionClear
            // 
            this.optionClear.Name = "optionClear";
            this.optionClear.Size = new System.Drawing.Size(164, 26);
            this.optionClear.Text = "Clear";
            this.optionClear.Click += new System.EventHandler(this.optionClear_Click);
            // 
            // optionDownload
            // 
            this.optionDownload.Name = "optionDownload";
            this.optionDownload.Size = new System.Drawing.Size(164, 26);
            this.optionDownload.Text = "Download";
            // 
            // optionCreate
            // 
            this.optionCreate.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.optionBoolExp,
            this.optionTruthTable});
            this.optionCreate.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optionCreate.Name = "optionCreate";
            this.optionCreate.Size = new System.Drawing.Size(77, 24);
            this.optionCreate.Text = "Create";
            // 
            // optionBoolExp
            // 
            this.optionBoolExp.Name = "optionBoolExp";
            this.optionBoolExp.Size = new System.Drawing.Size(254, 26);
            this.optionBoolExp.Text = "Boolean Expression";
            // 
            // optionTruthTable
            // 
            this.optionTruthTable.Name = "optionTruthTable";
            this.optionTruthTable.Size = new System.Drawing.Size(254, 26);
            this.optionTruthTable.Text = "Truth Table";
            // 
            // canvas
            // 
            this.canvas.AllowDrop = true;
            this.canvas.BackColor = System.Drawing.Color.LightSteelBlue;
            this.canvas.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.canvas.Location = new System.Drawing.Point(219, 0);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(900, 646);
            this.canvas.TabIndex = 1;
            this.canvas.DragDrop += new System.Windows.Forms.DragEventHandler(this.canvas_DragDrop);
            this.canvas.DragEnter += new System.Windows.Forms.DragEventHandler(this.canvas_DragEnter);
            this.canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.canvas_Paint);
            this.canvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseMove);
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1119, 648);
            this.Controls.Add(this.canvas);
            this.Controls.Add(this.sidebar);
            this.DoubleBuffered = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Logic Gate Simulator";
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.output)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.andGate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.input)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.PictureBox andGate;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox output;
        private System.Windows.Forms.PictureBox input;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.Panel canvas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem optionEdit;
        private System.Windows.Forms.ToolStripMenuItem optionClear;
        private System.Windows.Forms.ToolStripMenuItem optionDownload;
        private System.Windows.Forms.ToolStripMenuItem optionCreate;
        private System.Windows.Forms.ToolStripMenuItem optionBoolExp;
        private System.Windows.Forms.ToolStripMenuItem optionTruthTable;
        private System.Windows.Forms.Label label4;
    }
}

