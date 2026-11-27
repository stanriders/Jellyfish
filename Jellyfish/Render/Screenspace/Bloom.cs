using Jellyfish.Console;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;

namespace Jellyfish.Render.Screenspace;

public class BloomStrength() : ConVar<float>("mat_bloom_strength", 0.04f);

public class Upsample4 : ScreenspaceEffect
{
    public Upsample4() : base("Upsample4", new Shaders.Bloom("_rt_Downsample8", 1f), SizedInternalFormat.Rgb16f, Engine.MainViewport.Size / 4, TextureMinFilter.Linear)
    {
        Priority = 10;
    }
}
public class Upsample2 : ScreenspaceEffect
{
    public Upsample2() : base("Upsample2", new Shaders.Bloom("_rt_Upsample4", 0.1f), SizedInternalFormat.Rgb16f, Engine.MainViewport.Size / 2, TextureMinFilter.Linear)
    {
        Priority = 11;
    }
}
public partial class Bloom : ScreenspaceEffect
{
    [ConVar("mat_bloom_enabled", true)]
    private partial bool Enabled { get; set; }

    public Bloom() : base("Bloom", new Shaders.Bloom("_rt_Upsample2", 0.01f), SizedInternalFormat.Rgb16f)
    {
        Priority = 12;
    }

    public override void Draw()
    {
        if (!Enabled)
        {
            Buffer.Bind(FramebufferTarget.DrawFramebuffer);

            GL.ClearColor(Color4.Black);
            GL.Clear(ClearBufferMask.ColorBufferBit);

            Buffer.Unbind();
            return;
        }

        base.Draw();
    }
}