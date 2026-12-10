using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(AudioSource))]
public class Player : GameElement
{
    // Componentes y variables privadas
    private BoxCollider2D mGroundCheckCollider;
    private CircleCollider2D mCollider;
    private List<PlayerShot> mShots = new List<PlayerShot>();
    private ePlayerState mStateBeforeShoting = ePlayerState.Idle;
    private AudioSource mAudioSource;
    private float mGravityScaleOriginalValue;

    // Acciones del nuevo Input System (mismas teclas que antes + mando)
    private InputAction mUpAction;
    private InputAction mDownAction;
    private InputAction mLeftAction;
    private InputAction mRightAction;
    private InputAction mJumpAction;
    private InputAction mShootAction;
    
    // Variables p�blicas
    public GameObject prefabShot;

    [Header("Player Status")]
    public int lives = 3;
    public int score = 0;
    public ePlayerState state = ePlayerState.Idle;
    public ePlayerArmorState armorState = ePlayerArmorState.FullArmor;
    public eWeapon currentWeapon = eWeapon.Spear;
    
    [Header("Dynamics")]
    public float playerSpeedLadder = 10f;
    public float mJumpForce = 1200f;    
    
    [Header("Environment Info")]
    public bool mGrounded = false;
    public Collider2D ladderClimbDownCollider;
    public Ladder inLadder;
    public MovingPlatform inMovingPlatform;
    public bool readyToClimbUp;
    public bool readyToClimbDown;

    [Header("Audio Clips")] 
    public AudioClip audioJump;
    public AudioClip audioThrow;
    public AudioClip audioHit;
    public AudioClip audioDeath;
    public AudioClip audioArmorPickup;
    public AudioClip audioTreasurePickup;
    public AudioClip audioWeaponPickup;
    
    public bool isShooting
    {
        get { return state == ePlayerState.Shoot || state == ePlayerState.ShootCrouch; }
    }
    public bool isClimbing
    {
        get { return state == ePlayerState.Climb; }
    }
    public bool isNaked
    {
        get {  return armorState == ePlayerArmorState.Naked; }
    }
    public bool isFrog
    {
        get { return armorState == ePlayerArmorState.Frog;  }
    }
    

    protected override void Awake()
    {
        base.Awake();
        GameManager.Instance.player = this;
        mGroundCheckCollider = this.GetComponent<BoxCollider2D>();
        mCollider = this.GetComponent<CircleCollider2D>();
        mAudioSource = this.GetComponent<AudioSource>();
        CreateInputActions();
    }

    private void CreateInputActions()
    {
        mUpAction = new InputAction("Up", InputActionType.Button);
        mUpAction.AddBinding("<Keyboard>/upArrow");
        mUpAction.AddBinding("<Keyboard>/w");
        mUpAction.AddBinding("<Gamepad>/dpad/up");
        mUpAction.AddBinding("<Gamepad>/leftStick/up");

        mDownAction = new InputAction("Down", InputActionType.Button);
        mDownAction.AddBinding("<Keyboard>/downArrow");
        mDownAction.AddBinding("<Keyboard>/s");
        mDownAction.AddBinding("<Gamepad>/dpad/down");
        mDownAction.AddBinding("<Gamepad>/leftStick/down");

        mLeftAction = new InputAction("Left", InputActionType.Button);
        mLeftAction.AddBinding("<Keyboard>/leftArrow");
        mLeftAction.AddBinding("<Keyboard>/a");
        mLeftAction.AddBinding("<Gamepad>/dpad/left");
        mLeftAction.AddBinding("<Gamepad>/leftStick/left");

        mRightAction = new InputAction("Right", InputActionType.Button);
        mRightAction.AddBinding("<Keyboard>/rightArrow");
        mRightAction.AddBinding("<Keyboard>/d");
        mRightAction.AddBinding("<Gamepad>/dpad/right");
        mRightAction.AddBinding("<Gamepad>/leftStick/right");

        mJumpAction = new InputAction("Jump", InputActionType.Button);
        mJumpAction.AddBinding("<Keyboard>/z");
        mJumpAction.AddBinding("<Keyboard>/space");
        mJumpAction.AddBinding("<Gamepad>/buttonSouth");

        mShootAction = new InputAction("Shoot", InputActionType.Button);
        mShootAction.AddBinding("<Keyboard>/x");
        mShootAction.AddBinding("<Mouse>/leftButton");
        mShootAction.AddBinding("<Gamepad>/buttonWest");
    }

    private IEnumerable<InputAction> AllInputActions()
    {
        yield return mUpAction;
        yield return mDownAction;
        yield return mLeftAction;
        yield return mRightAction;
        yield return mJumpAction;
        yield return mShootAction;
    }

    private void OnEnable()
    {
        foreach (var action in AllInputActions()) action.Enable();
    }

    private void OnDisable()
    {
        foreach (var action in AllInputActions()) action.Disable();
    }

    private void OnDestroy()
    {
        foreach (var action in AllInputActions()) action.Dispose();
    }

    protected override void Start()
    {
        base.Start();
        mGravityScaleOriginalValue = mRigidBody.gravityScale;
        score = 0;
        lives = 3;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        SearchLadders();
        SearchMovingPlatform();
        UpdateGroundCheck();
        UpdateInput();
        UpdateAnimator();
        UpdateGraphics();
        UpdatePhysics();
    }

    private void UpdateInput()
    {
        // WARNING: el orden de ejecuci�n de la recogida deteclado es IMPORTANTE, ya que si se cambia el orden los saltos y el disparo puden no tratrse adecuadamente
        // Algunas acciones solo deben ejecutarse cuando tenemos los pies en el suelo
        // Parse Input
        if (isShooting)
        {
            return;
        }

        // WARNING: cuando se est� escalando y no se pulsa ninguna tecla, la velocidad debe ser cero
        if (isClimbing && !mUpAction.IsPressed() && !mDownAction.IsPressed())
        {
            StopClimb();
        }
        
        if (mJumpAction.WasPressedThisFrame() && mGrounded)
        {
            Jump();
        }
        else if (mShootAction.WasPressedThisFrame() && !isFrog)
        {
            Shot(mDownAction.IsPressed());                        
        }
        else if (mDownAction.IsPressed() && !isClimbing && !readyToClimbDown)
        {
            Crouch();
        }
        else if (mRightAction.IsPressed() && mGrounded)
        {
            MoveRight();
        }
        else if (mLeftAction.IsPressed() && mGrounded)
        {
            MoveLeft();
        }
        else if (mUpAction.IsPressed() && readyToClimbUp && !isFrog)
        {
            ClimbUp();
        }
        else if (mDownAction.IsPressed() && readyToClimbDown && !isFrog)
        {
            ClimbDown();
        }
        else
        {
            if (mGrounded)
                Stop();

            if (inMovingPlatform != null)
                StrickToMovingPlatform();
        }
    }



    private void UpdateAnimator()
    {
        // Velocidad de animaci�n por defecto (siempre, excepto cuando se para en mitad de la escalada)
        mAnimator.speed = 1;

        // Prioriza la animaci�n del salto sobre las dem�s (excepto sobre la de disparar)
        if (!mGrounded && !isShooting && !isClimbing)
        {
            if (Math.Abs(base.mRigidBody.linearVelocityX) > 1)
            {
                if (isNaked)
                {
                    mAnimator.Play("JumpRunNaked");
                }
                else if (armorState == ePlayerArmorState.FullArmor)
                {
                    mAnimator.Play("JumpRun");
                }
                else
                {
                    if (ePlayerArmorState.FullArmor == armorState)
                        mAnimator.Play("Jump");
                    else if (ePlayerArmorState.Naked == armorState)
                        mAnimator.Play("JumpNaked");
                    else if (ePlayerArmorState.Frog == armorState)
                        mAnimator.Play("FrogJump");
                }
                return;
            }
            // Update Animator
            switch (state)
            {
                case ePlayerState.Climb:
                    if (ePlayerArmorState.FullArmor == armorState)
                        mAnimator.Play("Climb");
                    else if (ePlayerArmorState.Naked == armorState)
                        mAnimator.Play("ClimbNaked");
                    if (Mathf.Abs(mRigidBody.linearVelocity.y) < 0.1f)
                    {
                        mAnimator.speed = 0;
                    }
                    break;
                case ePlayerState.Crouch:
                    if (armorState == ePlayerArmorState.FullArmor)
                        mAnimator.Play("Crouch");
                    else if (armorState == ePlayerArmorState.Naked)
                        mAnimator.Play("CrouchNaked");
                    else if (isFrog)
                        mAnimator.Play("FrogIdle");
                    break;
                case ePlayerState.Die:
                    mAnimator.Play("Die");
                    break;
                case ePlayerState.Idle:
                    if (armorState == ePlayerArmorState.FullArmor)
                        mAnimator.Play("Idle");
                    else if (armorState == ePlayerArmorState.Naked)
                        mAnimator.Play("IdleNaked");
                    else if (isFrog)
                        mAnimator.Play("FrogIdle");
                    break;
                case ePlayerState.LosingArmour:
                    mAnimator.Play("LosingArmour");
                    break;
                case ePlayerState.Run:
                    if (armorState == ePlayerArmorState.FullArmor)
                        mAnimator.Play("Run");
                    else if (armorState == ePlayerArmorState.Naked)
                        mAnimator.Play("RunNaked");
                    else if (ePlayerArmorState.Frog == armorState)
                        mAnimator.Play("FrogRun");
                    break;
                case ePlayerState.Shoot:
                    if (armorState == ePlayerArmorState.FullArmor)
                        mAnimator.Play("Throw");
                    else if (armorState == ePlayerArmorState.Naked)
                        mAnimator.Play("ThrowNaked");
                    break;
                case ePlayerState.ShootCrouch:
                    if (armorState == ePlayerArmorState.FullArmor)
                        mAnimator.Play("ThrowCrouch");
                    else if (armorState == ePlayerArmorState.Naked)
                        mAnimator.Play("ThrowCrouchNaked");
                    break;
                default:
                    break;
            }
        }
    }
    
    private void UpdateGraphics()
    {
           
    }

    private void UpdatePhysics()
    {
        if (ladderClimbDownCollider)
        {           
            Physics2D.IgnoreCollision(mCollider, ladderClimbDownCollider, false);
        }
        
        switch (state)
        {
            case ePlayerState.Climb:
                mRigidBody.gravityScale = 0;
                if (ladderClimbDownCollider)
                {                   
                    Physics2D.IgnoreCollision(mCollider, ladderClimbDownCollider, true);
                }
                break;
            default:
                mRigidBody.gravityScale = mGravityScaleOriginalValue;
                break;
            
        }
    }
    
    private void UpdateGroundCheck()
    {
        Vector2 groundBoxWorldPosition = (Vector2)this.transform.position + mGroundCheckCollider.offset;
        Collider2D[] collisions = Physics2D.OverlapBoxAll(groundBoxWorldPosition, mGroundCheckCollider.size, 0f);
        mGrounded = false;
        foreach (var collision in collisions)
        {
            if (collision.tag == "Player" || collision.tag == "Ladder")
            {
                continue;
            }
            mGrounded = true;
            break;
        }
    }


    private void MoveLeft()
    {
        mRigidBody.linearVelocity = new Vector2(-speedX, mRigidBody.linearVelocity.y);
        mLookDir.LookLeft = true;
        state = ePlayerState.Run;
    }    
    
    private void MoveRight()
    {
        mRigidBody.linearVelocity = new Vector2(speedX, mRigidBody.linearVelocity.y);
        mLookDir.LookLeft = false;
        state = ePlayerState.Run;
    }   
    
    private void Jump()
    {
        mRigidBody.AddForce(new Vector2(0f, mJumpForce));
        mAudioSource.clip = audioJump;
        mAudioSource.Play();
        /*
        // "Intento" de eliminar la velocidad de la plataforma para que cuando salte parado, lo haga en el sitio
        // no siguiendo la velocidad de la plataforma
        if (inMovingPlatform != null)
        {
            Debug.Log(mRigidBody.linearVelocity.x - inMovingPlatform.mRigidBody.linearVelocity.x);
            if (Math.Abs(mRigidBody.linearVelocity.x - inMovingPlatform.mRigidBody.linearVelocity.x) < 1)
            {
                mRigidBody.linearVelocity = new Vector2(0f, mRigidBody.linearVelocity.y);
                Debug.Log(mRigidBody.linearVelocity);
            }
        }
        */
    }   
    
    private void Stop()
    {
        mRigidBody.linearVelocity = new Vector2(0, mRigidBody.linearVelocity.y);
        state = ePlayerState.Idle;
    }

    private void ClimbUp()
    {
        state = ePlayerState.Climb;
        mRigidBody.linearVelocity = new Vector2(0, playerSpeedLadder);
    }
    
    private void ClimbDown()
    {
        state = ePlayerState.Climb;
        mRigidBody.linearVelocity = new Vector2(0, -playerSpeedLadder);
    }

    private void StopClimb()
    {   mRigidBody.linearVelocity = Vector2.zero;
    }
    
    private void Shot(bool pCrouch)
    {
        if (mShots.Count < 3)
        {
            mStateBeforeShoting = state;
            SpawnShot();
            if (pCrouch)
            {
                state = ePlayerState.ShootCrouch;
            }
            else
            {
                state = ePlayerState.Shoot;
            }
        }        
    }

    private void ShotCrouch()
    {
        mStateBeforeShoting = state;
        SpawnShot();
        state = ePlayerState.ShootCrouch;
    }

    private void Crouch()
    {
        state = ePlayerState.Crouch;
    }

    private void SpawnShot()
    {
        Vector3 offset = ((state == ePlayerState.Crouch) ? new Vector3(0, 0.75f, 0) : new Vector3(0, 1.7f, 0));
        GameObject gameObject = GameObject.Instantiate(prefabShot, transform.position + offset, Quaternion.identity);
        LookDirection lookDirection = gameObject.GetComponent<LookDirection>();
        lookDirection.LookLeft = mLookDir.LookLeft;
        PlayerShot shot = gameObject.GetComponent<PlayerShot>();
        shot.shotType = currentWeapon;
        mShots.Add(shot);
        mAudioSource.clip = audioThrow;
        mAudioSource.Play();
    }

    public void DestroyShot(PlayerShot pShot)
    {
        GameObject.Destroy(pShot.gameObject);

        if (mShots.Contains(pShot))
        {
            mShots.Remove(pShot);
        }
    }

    public void ShotAnimationFinished()
    {
        state = mStateBeforeShoting;
    }


    

    private void SearchLadders()
    {
        if (ladderClimbDownCollider)
        {
            //Debug.Log("NO Ignore Search");
            Physics2D.IgnoreCollision(mCollider, ladderClimbDownCollider, false);
            ladderClimbDownCollider = null;
        }

        inLadder = null;
        readyToClimbUp = false;
        readyToClimbDown = false;

        foreach (var ladder in GameManager.Instance.currentLevel.ladders)
        {
            if (ladder.principalTrigger.bounds.Contains(transform.position))
            {   
                inLadder = ladder;
                readyToClimbUp = true;
                readyToClimbDown = true;
            }
            else if (ladder.upTrigger.bounds.Contains(transform.position))
            {
                readyToClimbDown = true;
            }
            else if (ladder.downTrigger.bounds.Contains(transform.position))
            {
                readyToClimbUp = true;
            }

            // Desactiva los colliders de las plataformas (cuando el Player est� en lo alto de una escalera)
            // para poder bajar por las escaleras
            if (readyToClimbDown == true)
            {
                var colliders = ladder.climbDownEffector.gameObject.GetComponents<Collider2D>()
                    .Where(collider => collider.usedByEffector == true);
                ladderClimbDownCollider = colliders.FirstOrDefault();
            }
            
            // si ya se ha encontrado un Ladder no es necesario seguir buscando otros
            if (readyToClimbDown || readyToClimbUp)
            {
                break;
            }
        }
    }


    private void SearchMovingPlatform()
    {
        inMovingPlatform = null;
        
        foreach (var movingPlatform in GameManager.Instance.currentLevel.movingPlatforms)
        {
            if (movingPlatform.triggerDetector.bounds.Contains(transform.position))
            {
                inMovingPlatform = movingPlatform;                
            }            
        }
    }


    public void HitByPlant()
    {   
        Hit();
    }
    
    public void HitByPlantShot()
    {
        Hit();
    }

    public void HitByZombie()
    {
        Hit();
    }

    public void HitByCrow()
    {
        Hit();
    }

    public void HitByDragonShot()
    {
        armorState = ePlayerArmorState.Frog;
    }
    
    public void HitByFlyKnight()
    {
        Hit();
    }
    
    public void HitByGhostShot()
    {
        Hit();
    }
    
    public void HitByFlyingGhost()
    {
        Hit();
    }
    
    public void HitByBoss()
    {
        Hit();
    }
    private void Hit()
    {
        mAudioSource.clip = audioHit;
        mAudioSource.Play();
        switch (armorState)
        {
            case ePlayerArmorState.FullArmor:
                armorState = ePlayerArmorState.Naked;
                break;
            case ePlayerArmorState.Frog:
                armorState = ePlayerArmorState.Naked;
                break;
            case ePlayerArmorState.Naked:
                dieArthurDie();
                break;
        }
    }

    public void dieArthurDie()
    {
        Debug.Log("DIE!!!!");
        mAudioSource.clip = audioDeath;
        mAudioSource.Play();
        if (lives > 0)
        {
            lives--;
            return;
        }
        else
        {
            GameOver();
        }
    }

    private void GameOver()
    
    {
    }

    private void StrickToMovingPlatform()
    {
        mRigidBody.linearVelocity = new Vector2(inMovingPlatform.mRigidBody.linearVelocity.x, mRigidBody.linearVelocity.y);
    }


    public void Pickup(Pickup pickup)
    {
        switch (pickup.type)
        {
            case ePickupType.Armor:
                armorState = ePlayerArmorState.FullArmor;
                mAudioSource.clip = audioTreasurePickup;
                mAudioSource.Play();
                break;
            case ePickupType.Axe:
                currentWeapon = eWeapon.Axe;
                mAudioSource.clip = audioWeaponPickup;
                mAudioSource.Play();
                break;
            case ePickupType.Cross:
                score += 200;
                mAudioSource.clip = audioTreasurePickup;
                mAudioSource.Play();
                break;
            case ePickupType.Dagger:
                currentWeapon = eWeapon.Dagger;
                mAudioSource.clip = audioWeaponPickup;
                mAudioSource.Play();
                break;
            case ePickupType.Torch:
                currentWeapon = eWeapon.Torch;
                mAudioSource.clip = audioWeaponPickup;
                mAudioSource.Play();
                break;
            case ePickupType.Shield:
                currentWeapon = eWeapon.Shield;
                mAudioSource.clip = audioWeaponPickup;
                mAudioSource.Play();
                break;
            case ePickupType.Spear:
                currentWeapon = eWeapon.Spear;
                mAudioSource.clip = audioWeaponPickup;
                mAudioSource.Play();
                break;
        }    
    }


    // For DEBUG only: draw check collider box
    [SerializeField] private bool drawGizmos = false;

    // OnDrawGizmos se llama tanto en modo editor como en modo juego
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();   // colliders del objeto (flag drawColliders de GameElement)

        if (drawGizmos)
        {
            DrawGroundCheckGizmo();
        }
    }

    private void DrawGroundCheckGizmo()
    {
        // Vector2 groundBoxWorldPosition = (Vector2)this.transform.position + mGroundCheckCollider.offset;
        // Collider2D[] collisions = Physics2D.OverlapBoxAll(groundBoxWorldPosition, mGroundCheckCollider.size, 0f);

        // En modo edición Awake no se ha ejecutado, así que se obtiene el collider aquí si hace falta
        BoxCollider2D groundCheck = mGroundCheckCollider != null ? mGroundCheckCollider : GetComponent<BoxCollider2D>();
        if (groundCheck == null)
        {
            return;
        }

        // Misma caja que usa UpdateGroundCheck(): centro = posición + offset, tamaño = size
        Vector2 groundBoxWorldPosition = (Vector2)this.transform.position + groundCheck.offset;
        Gizmos.color = mGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(groundBoxWorldPosition, groundCheck.size);
    }

}

