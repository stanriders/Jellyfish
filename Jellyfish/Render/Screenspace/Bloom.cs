using Jellyfish.Console;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;

namespace Jellyfish.Render.Screenspace;

public class BloomStrength() : ConVar<float>("mat_bloom_strength", 0.04f);

public class Upsample4 : ScreenspaceEffect
{
    public Upsample4() : base("Upsample4", new Shaders.Bloom("_rt_Downsample8", "_rt_Downsample4"), SizedInternalFormat.Rgb16f, Engine.MainViewport.Size / 4, TextureMinFilter.Linear)
    {
        Priority = 10;
    }
}
public class Upsample2 : ScreenspaceEffect
{
    public Upsample2() : base("Upsample2", new Shaders.Bloom("_rt_Upsample4", "_rt_Downsample2"), SizedInternalFormat.Rgb16f, Engine.MainViewport.Size / 2, TextureMinFilter.Linear)
    {
        Priority = 11;
    }
}
public partial class Bloom : ScreenspaceEffect
{
    [ConVar("mat_bloom_enabled", true)]
    protected override partial bool Enabled { get; set; }

    public Bloom() : base("Bloom", new Shaders.Bloom("_rt_Upsample2", null), SizedInternalFormat.Rgb16f)
    {
        Priority = 12;
        ClearColor = Color4.Black;
    }
}