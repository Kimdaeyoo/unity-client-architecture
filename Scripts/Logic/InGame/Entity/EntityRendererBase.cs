using System.Collections;
using UnityEngine;

public class EntityRendererBase : MonoBehaviour
{
    protected SpriteRenderer _spriteRenderer = null;
    protected Material _material = null;

    public bool FlipX => _spriteRenderer.flipX;

    protected virtual void Awake() { }

    public virtual void Initialize()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _material = _spriteRenderer.material;
    }

    public void ResetMaterial()
    {
        _material.SetFloat(RepositoryContext.CONST.HIT_SHADER_NAME, 0);
        _material.SetFloat(RepositoryContext.CONST.TARGETING_SHADER_NAME, 0);
    }

    public IEnumerator HitEffect()
    {
        _material.SetFloat(RepositoryContext.CONST.HIT_SHADER_NAME, 1);
        yield return new WaitForSeconds(RepositoryContext.CONST.HIT_EFFECT_DURATION);
        _material.SetFloat(RepositoryContext.CONST.HIT_SHADER_NAME, 0);
    }

    public void SetFlipX(bool InFlip)
    {
        _spriteRenderer.flipX = InFlip;
    }
}