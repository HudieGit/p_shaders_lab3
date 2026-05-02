using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;


namespace p_shaders_lab3
{

    public partial class Form1 : Form
    {
        GLControl glControl1;
        View view = new View();
        private Point lastMousePos;
        private float angleX = 0.0f;
        private float angleY = 0.0f;
        private bool isMouseDown = false;
        public Form1()
        {
            InitializeComponent();

            glControl1 = new GLControl(new GraphicsMode(32, 24, 0, 4));
            glControl1.Dock = DockStyle.Fill;
            glControl1.Load += glControl1_Load;
            glControl1.Paint += glControl1_Paint;
            glControl1.Resize += glControl1_Resize;
            glControl1.MouseDown += glControl1_MouseDown;
            glControl1.MouseUp += glControl1_MouseUp;
            glControl1.MouseMove += glControl1_MouseMove;
            this.Controls.Add(glControl1);
        }

        private void glControl1_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("GLSL: " + GL.GetString(StringName.ShadingLanguageVersion));

            view.InitShaders();
            view.InitBuffers();
        }

        private void glControl1_Resize(object sender, EventArgs e)
        {
            GL.Viewport(0, 0, glControl1.Width, glControl1.Height);
            glControl1.Invalidate();
        }

        private void glControl1_Paint(object sender, PaintEventArgs e)
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            view.Draw(glControl1.Width, glControl1.Height);
            glControl1.SwapBuffers();
        }

        private void glControl1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMouseDown = true;
                lastMousePos = e.Location;
            }
        }

        private void glControl1_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
        }

        private void glControl1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                float dx = (e.X - lastMousePos.X) * 0.005f;
                float dy = (e.Y - lastMousePos.Y) * 0.005f;
                angleX += dy;
                angleY += dx;
                view.AngleX = angleX;
                view.AngleY = angleY;
                lastMousePos = e.Location;
                glControl1.Invalidate();
            }
        }
    }

}
