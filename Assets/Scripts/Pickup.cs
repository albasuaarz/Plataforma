using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    private Animator mAnimator;

    public ePickupType type = ePickupType.None;

    
    void Awake()
    {
        mAnimator = this.GetComponent<Animator>();
    }
    
    // Start is called before the first frame update
    void Start()
    {
        switch (type)
        {
            case ePickupType.Armor:
                mAnimator.Play("PrizeArmor");
                break;
            case ePickupType.Axe:
                mAnimator.Play("PrizeAxe");
                break;
            case ePickupType.Cross:
                mAnimator.Play("PrizeCross");
                break;
            case ePickupType.Dagger:
                mAnimator.Play("PrizeDagger");
                break;
            case ePickupType.Torch:
                mAnimator.Play("PrizeTorch");
                break;
            case ePickupType.Shield:
                mAnimator.Play("PrizeShield");
                break;
            case ePickupType.Spear:
                mAnimator.Play("PrizeSpear");
                break;
        }    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        Player player = col.gameObject.GetComponent<Player>();
        if (player != null)
        {
            player.Pickup(this);
            GameObject.Destroy(this.gameObject);
        }
    }
    
}
