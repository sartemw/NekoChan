using System.Collections;
using Infrastructure.Data;
using Infrastructure.Services.Input;
using Infrastructure.Services.PersistentProgress;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace Hero
{
  [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
  public class HeroMove : MonoBehaviour, ISavedProgress
  {
    public bool IsPlatformer;
    public Vector2 MovementVector => _movementVector;
    [SerializeField] public Rigidbody2D Rigidbody2D;
    [SerializeField] private BoxCollider2D _collider;
    public float MovementSpeed;
    public float JumpForce;
    [Range(0, 5)] public float SlowSpeed;
    [SerializeField] private float _fallThreshold = 0.1f;
    
    [Header("Landing Ray")]
    [SerializeField] private float _landingRayDistance = 1f;
    [SerializeField] private float _landingSlowFactor = 0.4f;
    [SerializeField] private LayerMask _groundLayer;
    
    private Vector2 _movementVector;
    private IInputService _inputService;
    private Camera _camera;
    private HeroAnimator _animator;
    private float _direction = 1;
    private float _tempSpeed;
    private bool _isGround = true;
    private bool _isFall = false;

    public void Construct(IInputService inputService, float speed, float jumpForce)
    {
      _inputService = inputService;
      MovementSpeed = speed;
      JumpForce = jumpForce;
      
      _tempSpeed = MovementSpeed;
    }

    private void Start()
    {
      _camera = Camera.main;
      Rigidbody2D = GetComponent<Rigidbody2D>();
      _collider = GetComponent<BoxCollider2D>();
      _animator = GetComponent<HeroAnimator>();
    }

    private void FixedUpdate()
    {
      if(_inputService == null)
        return;
      
      _movementVector = Vector2.zero;

      if (_inputService.Axis.sqrMagnitude > Constants.Epsilon)
      {
        _movementVector = _camera.transform.TransformDirection(_inputService.Axis);
        _movementVector.Normalize();

        Jump();
        
        if (IsPlatformer)
          _movementVector = _movementVector.BlockYAxis();

        if (_direction != Mathf.Sign(_movementVector.x))
          TurnHero();
      }
      
      Rigidbody2D.linearDamping = IsAboutToLand() ? _landingSlowFactor : 0f;
      Rigidbody2D.linearVelocity = new Vector2(
        MovementSpeed * _movementVector.x,
        Rigidbody2D.linearVelocity.y);
      UpdateFallState();
    }
    
    private void UpdateFallState()
    {
      // Падаем = не на земле и летим вниз быстрее порога
      bool falling = Rigidbody2D.linearVelocity.y < -_fallThreshold;
      //bool falling = !_isGround && Rigidbody2D.linearVelocity.y < -_fallThreshold;

      if (falling == _isFall)
        return;               // состояние не изменилось — аниматор не трогаем

      _isFall = falling;

      if (_isFall)
        _animator.PlayFall();
      else
        _animator.PlayIdle();
    }
    
    //прыжок
    #region
    private void Jump()
    {
      if (_inputService.Axis.y > .25f && _isGround == true)
      {
        _isGround = false;
        _animator.PlayJump();
        Rigidbody2D.linearVelocity = new Vector3(Rigidbody2D.linearVelocity.x, JumpForce, 0f);
      }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
      if (collision.collider.tag == "Ground")
      {
        var yMax = collision.gameObject.GetComponent<SpriteRenderer>().bounds.max.y;
        var yMin = gameObject.GetComponent<SpriteRenderer>().bounds.min.y;
        if ((yMax - yMin) < 0.2f)
        {
          _isGround = true;
        }
      }
    }
    #endregion
    public void UpdateProgress(PlayerProgress progress)
    {
      //progress.WorldData.PositionOnLevel = new PositionOnLevel(CurrentLevel(), transform.position.AsVectorData());
    }

    public void LoadProgress(PlayerProgress progress)
    {
      if (CurrentLevel() != progress.WorldData.PositionOnLevel.Level) return;

      Vector3Data savedPosition = progress.WorldData.PositionOnLevel.Position;
      if (savedPosition != null) 
        Warp(to: savedPosition);
    }

    public void FlipHero()
    {
      transform.GetComponent<SpriteRenderer>().flipX = !transform.GetComponent<SpriteRenderer>().flipX;
      MovementSpeed = _tempSpeed;
    }

    private static string CurrentLevel() => 
      SceneManager.GetActiveScene().name;

    private void Warp(Vector3Data to)
    {
      gameObject.SetActive(false);

      transform.position = to.AsUnityVector().AddY(_collider.size.y);
      gameObject.SetActive(true);
    }

    private void TurnHero()
    {
      _direction = -1 * _direction;
      MovementSpeed = SlowSpeed;
      _animator.PlayTurn();
    }
    
    private bool IsAboutToLand()
    {
      if (!_isFall)
        return false;
     
      Vector2 origin = new Vector2(_collider.bounds.center.x, _collider.bounds.min.y);

      RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, _landingRayDistance, _groundLayer);
      return hit.collider != null;
    }

    private void OnDrawGizmosSelected()
    {
      if (_collider == null) return;

      Vector2 origin = new Vector2(_collider.bounds.center.x, _collider.bounds.min.y);
      Gizmos.color = Color.yellow;
      Gizmos.DrawLine(origin, origin + Vector2.down * _landingRayDistance);
    }
  }
}