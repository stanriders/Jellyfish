using Jellyfish.Render.Shaders;
using OpenTK.Graphics.OpenGL;

namespace Jellyfish.Render.Screenspace;

public class Combine : ScreenspaceEffect
{
    public Combine() : base("Combined", new PostProcessing(), SizedInternalFormat.Rgb8, filterMode: TextureMinFilter.Linear)
    {
        Priority = 100; // must be as late as possible
    }
}