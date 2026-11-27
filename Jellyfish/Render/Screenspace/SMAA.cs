using Jellyfish.Console;
using Jellyfish.Render.Shaders.SMAA;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace Jellyfish.Render.Screenspace;

public class SMAAEnabled() : ConVar<bool>("mat_smaa_enabled", true);

public class SMAAEdgeDetection : ScreenspaceEffect
{
    public SMAAEdgeDetection() : base("SMAAEdgeDetection", new EdgeDetection(), SizedInternalFormat.Rgba8, filterMode: TextureMinFilter.Linear)
    {
        ClearColor = new Color4<Rgba>(0, 0, 0, 1);
        Priority = 101; // must be after the Combine
    }

    public override void Draw()
    {
        if (!ConVarStorage.Get<bool>("mat_smaa_enabled"))
        {
            Buffer.Bind(FramebufferTarget.DrawFramebuffer);

            GL.ClearColor(ClearColor);
            GL.Clear(ClearBufferMask.ColorBufferBit);

            Buffer.Unbind();
            return;
        }

        base.Draw();
    }
}

public class SMAABlendingWeightCalculation : ScreenspaceEffect
{
    public SMAABlendingWeightCalculation() : base("SMAABlendingWeightCalculation", new BlendingWeightCalculation(), SizedInternalFormat.Rgba8, filterMode: TextureMinFilter.Linear)
    {
        ClearColor = new Color4<Rgba>(0, 0, 0, 1);
        Priority = 102;
    }

    public override void Draw()
    {
        if (!ConVarStorage.Get<bool>("mat_smaa_enabled"))
        {
            Buffer.Bind(FramebufferTarget.DrawFramebuffer);

            GL.ClearColor(ClearColor);
            GL.Clear(ClearBufferMask.ColorBufferBit);

            Buffer.Unbind();
            return;
        }

        base.Draw();
    }
}

public class SMAANeighborhoodBlending : ScreenspaceEffect
{
    public SMAANeighborhoodBlending() : base("SMAANeighborhoodBlending", new NeighborhoodBlending(), SizedInternalFormat.Rgb8, filterMode: TextureMinFilter.Linear)
    {
        ClearColor = new Color4<Rgba>(0, 0, 0, 1);
        Priority = 103;
    }
}