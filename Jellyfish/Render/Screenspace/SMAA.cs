using Jellyfish.Console;
using Jellyfish.Render.Shaders.SMAA;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace Jellyfish.Render.Screenspace;

public class SMAAEnabled() : ConVar<bool>("mat_smaa_enabled", true);

public class SMAAEdgeDetection : ScreenspaceEffect
{
    protected override bool Enabled { get; set; } = ConVarStorage.Get<bool>("mat_smaa_enabled");

    public SMAAEdgeDetection() : base("SMAAEdgeDetection", new EdgeDetection(), SizedInternalFormat.Rgba8, filterMode: TextureMinFilter.Linear)
    {
        ClearColor = new Color4<Rgba>(0, 0, 0, 1);
        Priority = 101; // must be after the Combine
    }
}

public class SMAABlendingWeightCalculation : ScreenspaceEffect
{
    protected override bool Enabled { get; set; } = ConVarStorage.Get<bool>("mat_smaa_enabled");

    public SMAABlendingWeightCalculation() : base("SMAABlendingWeightCalculation", new BlendingWeightCalculation(), SizedInternalFormat.Rgba8, filterMode: TextureMinFilter.Linear)
    {
        ClearColor = new Color4<Rgba>(0, 0, 0, 1);
        Priority = 102;
    }
}

public class SMAANeighborhoodBlending : ScreenspaceEffect
{
    protected override bool Enabled { get; set; } = ConVarStorage.Get<bool>("mat_smaa_enabled");

    public SMAANeighborhoodBlending() : base("SMAANeighborhoodBlending", new NeighborhoodBlending(), SizedInternalFormat.Rgb8, filterMode: TextureMinFilter.Linear)
    {
        ClearColor = new Color4<Rgba>(0, 0, 0, 1);
        Priority = 103;
    }
}