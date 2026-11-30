namespace Jellyfish.Render.Shaders;

public class Bloom : Shader
{
    private readonly string _rtSourceName;
    private readonly string? _rtCurrentName;
    private readonly float _filterSize;
    private TextureRef? _rtSource;
    private TextureRef? _rtCurrent;

    public Bloom(string rtSourceName, string? rtCurrentName, float filterSize = 1f) :
        base("shaders/Screenspace.vert", null, "shaders/Bloom.frag")
    {
        _rtSourceName = rtSourceName;
        _rtCurrentName = rtCurrentName;
        _filterSize = filterSize;

        _rtSource = Engine.TextureManager.GetTexture(_rtSourceName);
        if (_rtCurrentName != null)
            _rtCurrent = Engine.TextureManager.GetTexture(_rtCurrentName);
    }

    public override void Bind()
    {
        base.Bind();
        _rtSource ??= Engine.TextureManager.GetTexture(_rtSourceName)!;
        if (_rtCurrentName != null)
            _rtCurrent ??= Engine.TextureManager.GetTexture(_rtCurrentName)!;

        SetFloat("filterRadius", _filterSize);
        SetInt("hasCurrent", _rtCurrent != null ? 1 : 0);

        BindTexture(0, _rtSource);
        BindTexture(1, _rtCurrent);
    }

    public override void Unload()
    {
        _rtSource?.Dispose();
        _rtCurrent?.Dispose();
        base.Unload();
    }
}
