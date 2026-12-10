using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class LookDirection : MonoBehaviour
{
    private SpriteRenderer mSpriteRenderer;
    
    private bool mLookLeft = false;
    public bool LookLeft
    {
        get => mLookLeft;
        set
        {
            mLookLeft = value;
            mSpriteRenderer.flipX = mLookLeft;
        }
    }
    private void Awake()
    {
        mSpriteRenderer = this.GetComponent<SpriteRenderer>();    
    }
    
}
