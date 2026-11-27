using OpenTK.Graphics.OpenGL;

namespace Jellyfish.Render.Screenspace;

public class Downsample : ScreenspaceEffect
{
    public Downsample() : base("Downsample2", new Shaders.Downsample("_rt_Color"), SizedInternalFormat.Rgb16f, Engine.MainViewport.Size / 2, TextureMinFilter.Linear)
    {
        Priority = 0;
    }
}
public class Downsample4 : ScreenspaceEffect
{
    public Downsample4() : base("Downsample4", new Shaders.Downsample("_rt_Downsample2"), SizedInternalFormat.Rgb16f, Engine.MainViewport.Size / 4, TextureMinFilter.Linear)
    {
        Priority = 1;
    }
}
public class Downsample8 : ScreenspaceEffect
{
    public Downsample8() : base("Downsample8", new Shaders.Downsample("_rt_Downsample4"), SizedInternalFormat.Rgb16f, Engine.MainViewport.Size / 8, TextureMinFilter.Linear)
    {
        Priority = 2;
    }
}