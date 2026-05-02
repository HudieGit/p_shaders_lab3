using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;


namespace p_shaders_lab3
{
    public partial class Form1 : Form
    {
        GLControl glControl1;
        View view = new View();

        public Form1()
        {
            InitializeComponent();

            glControl1 = new GLControl(new GraphicsMode(32, 24, 0, 4));
            glControl1.Dock = DockStyle.Fill;
            glControl1.Load += glControl1_Load;
            glControl1.Paint += glControl1_Paint;
            glControl1.Resize += glControl1_Resize;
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
    }


}
