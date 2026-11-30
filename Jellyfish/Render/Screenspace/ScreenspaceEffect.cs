using Jellyfish.Render.Buffers;
using Jellyfish.Utils;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace Jellyfish.Render.Screenspace;

public abstract class ScreenspaceEffect
{
    protected readonly FrameBuffer Buffer;
    protected readonly TextureRef RenderTarget;
    protected readonly Shader Shader;

    protected Color4<Rgba> ClearColor { get; init; } = new Color4<Rgba>(1.0f, 1.0f, 1.0f, 1.0f);
    private Vector2i Size { get; }
    public int Priority { get; protected init; } = int.MaxValue;
    protected virtual bool Enabled { get; set; } = true;

    protected ScreenspaceEffect(string rtName, Shader shader, SizedInternalFormat format, Vector2i? size = null, TextureMinFilter filterMode = TextureMinFilter.Nearest)
    {
        Shader = shader;
        Size = size ?? Engine.MainViewport.Size;

        RenderTarget = Engine.TextureManager.CreateTexture(new RenderTargetParams
        {
            Width = Size.X,
            Heigth = Size.Y,
            TextureParams = new TextureParams
            {
                Name = $"_rt_{rtName}",
                WrapMode = TextureWrapMode.ClampToEdge,
                MinFiltering = filterMode,
                MagFiltering = (TextureMagFilter)filterMode,
                InternalFormat = format
            }
        });

        Buffer = new FrameBuffer();
        Buffer.AttachTexture(RenderTarget.Texture.Handle, attachment: FramebufferAttachment.ColorAttachment0);
        Buffer.DrawInto(ColorBuffer.ColorAttachment0);
        Buffer.Check();
    }

    public virtual void Draw()
    {
        Buffer.Bind(FramebufferTarget.DrawFramebuffer);

        GL.ClearColor(ClearColor);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        if (Enabled)
        {
            GL.Disable(EnableCap.DepthTest);
            GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Fill);

            if (Size != Engine.MainViewport.Size)
                GL.Viewport(0, 0, Size.X, Size.Y);

            Shader.Bind();
            CommonShapes.DrawQuad();
            Shader.Unbind();

            if (Size != Engine.MainViewport.Size)
                GL.Viewport(0, 0, Engine.MainViewport.Size.X, Engine.MainViewport.Size.Y);
        }

        Buffer.Unbind();
    }

    public virtual void Unload()
    {
        Buffer.Dispose();
        RenderTarget.Dispose();
        Shader.Unload();
    }
}