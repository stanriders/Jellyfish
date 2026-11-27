using Jellyfish.Console;
using Jellyfish.Debug;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Jellyfish.Render.Shaders;

namespace Jellyfish.Render.Screenspace;

public class GtaoQuality() : ConVar<int>("mat_gtao_quality", 1);
public class GtaoRadius() : ConVar<float>("mat_gtao_radius", 1.0f);
public class GtaoIntensity() : ConVar<float>("mat_gtao_intensity", 1.0f);
public class GtaoThickness() : ConVar<float>("mat_gtao_thickness", 5.0f);

public partial class AmbientOcclusion : ScreenspaceEffect
{
    [ConVar("mat_gtao_enabled", true)]
    private partial bool Enabled { get; set; }


    public AmbientOcclusion() : base("Gtao", new Shaders.AmbientOcclusion(), SizedInternalFormat.R8, filterMode: TextureMinFilter.Linear)
    {
        Priority = 0;
    }

    public override void Draw()
    {
        using var _ = new PerformanceMeasure("AmbientOcclusion.Draw");

        if (!Enabled)
        {
            Buffer.Bind(FramebufferTarget.DrawFramebuffer);

            GL.ClearColor(Color4.White);
            GL.Clear(ClearBufferMask.ColorBufferBit);

            Buffer.Unbind();
            return;
        }

        base.Draw();
    }
}

public class AmbientOcclusionBlurX : ScreenspaceEffect
{
    public AmbientOcclusionBlurX() : base("GtaoBlurX", new Blur("_rt_Gtao", Blur.Direction.Horizontal, Blur.Size.Blur5), SizedInternalFormat.R8, filterMode: TextureMinFilter.Linear)
    {
        Priority = 1;
    }
}

public class AmbientOcclusionBlurY : ScreenspaceEffect
{
    public AmbientOcclusionBlurY() : base("GtaoBlurY", new Blur("_rt_GtaoBlurX", Blur.Direction.Vertical, Blur.Size.Blur5), SizedInternalFormat.R8)
    {
        Priority = 2;
    }
}