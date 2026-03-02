using UnityEngine;
using BCIEssentials.Stimulus.Presentation.Standard;
using System.Collections;

public class ColourMaskFlashBehaviour : ColourFlashBehaviour
{
    [SerializeField, Space]
    private Shader _colourMaskShader;
    private Material _material;


    protected override void Awake()
    {
        base.Awake();

        SpriteRenderer spriteRenderer = _renderer as SpriteRenderer;

        if (spriteRenderer == null)
        {
            Debug.LogError("ColourMaskFlashBehaviour requires a SpriteRenderer.");
            return;
        }

        // Store original tint before replacing material
        Color inspectorTint = spriteRenderer.color;

        // Create runtime material instance
        _material = new Material(_colourMaskShader);
        spriteRenderer.material = _material;

        // Assign sprite texture explicitly
        if (spriteRenderer.sprite != null)
        {
            _material.SetTexture("_MainTex", spriteRenderer.sprite.texture);
        }

        // Restore tint
        _material.SetColor("_Color", inspectorTint);

        SetMaskEnabled(false);
    }

    private void OnDisable() => SetMaskEnabled(false);


    public override void SetColour(Color colour)
    {
        if (enabled || IsFlashing) SetMaskEnabled(true);
        SetMaskColour(colour);
    }

    public void SetMaskEnabled(bool value)
    {
        if (_material)
        {
            _material.SetFloat("_MaskEnabled", value ? 1 : 0);
        }
    }

    public void SetMaskColour(Color value)
    {
        if (_material)
        {
            _material.SetColor("_MaskColour", value);
        }
    }


    protected override IEnumerator RunFlashes(float period, int count)
    {
        enabled = true;
        SetMaskEnabled(true);
        yield return base.RunFlashes(period, count);
        SetMaskEnabled(false);
    }
}