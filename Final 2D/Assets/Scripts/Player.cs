using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;
    private bool _facingLeft;
    private bool _isGrounded;
    
    private void Update()
    {
        /* Adjusts __horizontal__ velocity when relevant keys are pressed down. */
        _rigidbody.linearVelocity = new Vector2(
            Input.GetAxis("Horizontal") * _speed,
            _rigidbody.linearVelocity.y
        );
            
        /* Adjusts vertical velocity by jump value if and only if player is grounded. */
        if (Input.GetAxis("Vertical") > 0 && _isGrounded)
        {
            _rigidbody.linearVelocity = new Vector2(
                _rigidbody.linearVelocity.x, 
                _jump
            );
            _isGrounded = false;
        }
            
        if (Input.GetAxis("Horizontal") < 0 && !_facingLeft)
        {
            _spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (Input.GetAxis("Horizontal") > 0 && _facingLeft)
        {
            _spriteRenderer.flipX = false;
            _facingLeft = false;
        }
            
        if (Input.GetKey(KeyCode.Space))
        {
            Kick();
        }
            
        _animator.SetBool("walking", _rigidbody.linearVelocity.x != 0.0f);
        _animator.SetBool("inAir", _rigidbody.linearVelocity.y != 0.0f);
    }
    
    private void Kick()
    {
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }
        _animator.SetTrigger("kick");
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        _isGrounded = true;
    }
}
