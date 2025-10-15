using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogicGateSimulator
{
    public partial class Form1 : Form
    {
        private PictureBox selectedBox = null;
        private List<(PictureBox, PictureBox)> wires = new List<(PictureBox, PictureBox)>();
        private Point currentMouse;
        private bool isDrawing = false;

        public Form1()
        {
            InitializeComponent();
        }


        private void SidebarPb_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox pbComponent = sender as PictureBox;
            if (pbComponent.Tag != null)
            {
                pbComponent.DoDragDrop(pbComponent.Tag.ToString(), DragDropEffects.Copy);
            }
        }

        private void canvas_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.StringFormat))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect= DragDropEffects.None;
            }
        }


        private void canvas_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.StringFormat))
            {
                string tag = (string)e.Data.GetData(DataFormats.StringFormat);

                Image imgComponent = getImage(tag);

                PictureBox newPb = new PictureBox();
                newPb.Width = 40;
                newPb.Height = 40;
                newPb.SizeMode = PictureBoxSizeMode.Zoom;
                newPb.Image = imgComponent;

                Point dropPoint = canvas.PointToClient(new Point(e.X, e.Y));
                newPb.Location = dropPoint;

                newPb.MouseDown += pbOnCanvas_MouseDown;

                canvas.Controls.Add(newPb);
                newPb.BringToFront();
            }
        }

        

        private Image getImage(string tag)
        {
            switch (tag)
            {
                case "INPUT":
                    return Resource1.input;
                case "OUTPUT":
                    return Resource1.output;
                case "AND":
                    return Resource1.andgate;
                case "OR":
                    return Resource1.orgate;
                case "NOT":
                    return Resource1.notgate;
                case "XOR":
                    return Resource1.xorgate;
                default:
                    return null;
            }

        }


        // Draw wires

        private void pbOnCanvas(PictureBox pb)
        {
            pb.MouseDown += pbOnCanvas_MouseDown;
        }

        private void pbOnCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox pb = sender as PictureBox;

            if (selectedBox == null)
            {
                selectedBox = pb;
                isDrawing = true;
            }

            // connects selectedBox to second component clicked
            else if (selectedBox != pb)
            {
                wires.Add((selectedBox, pb));
                selectedBox = null;
                isDrawing = false;
                canvas.Invalidate();
            }
        }

        private void canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                currentMouse = e.Location;
                canvas.Invalidate();
            }
        }

        private Point GetCentre(PictureBox pb)
        {
            return new Point(pb.Left + pb.Width / 2, pb.Top + pb.Height / 2);
        }

        private void canvas_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.Black, 2))
            {
                foreach (var (a,b) in wires)
                {
                    Point p1 = GetCentre(a);
                    Point p2 = GetCentre(b);
                    e.Graphics.DrawLine(pen, p1, p2);
                }

                if (isDrawing && selectedBox != null)
                {
                    Point start = GetCentre(selectedBox);
                    e.Graphics.DrawLine(Pens.Gray, start, currentMouse);
                }
            }
        }

        // Edit menu

        private void optionClear_Click(object sender, EventArgs e)
        {
            DialogResult confirmClear = MessageBox.Show("Clear canvas?", "Confirm Clear", MessageBoxButtons.YesNo);
            if (confirmClear == DialogResult.Yes)
            {
                canvas.Controls.Clear();
            }

        }

        public class Gate
        {
            public gateType type;
            public PictureBox pictureBox;
            //public bool value;
            //list

            public Gate(gateType type, Point position)
            {
                type = type;
                PictureBox image = new PictureBox();

                


            }
        }


        public enum gateType
        { 
            AND,
            OR,
            NOT,
            XOR,
            INPUT,
            OUTPUT
        }

        
    }
}
