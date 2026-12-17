using UnityEngine;

public class Cat : MonoBehaviour
{
    [SerializeField] private GameObject _attackLeft;
    [SerializeField] private GameObject _attackRight;
    [SerializeField] private Collider2D _collider;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;
    [SerializeField] private float _attackCooldown;

    private bool _facingLeft;
    private bool _isGrounded;
    private float _attackTime;

    // ------------------------------------------------------------------------
    private void Update()
    {
        // Detect input to move player left/right
        _rigidbody.linearVelocity = new Vector2(
            Input.GetAxis("Horizontal") * _speed,
            _rigidbody.linearVelocity.y
        );

        // Detect input to jump
        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            _isGrounded = false;

            _rigidbody.linearVelocity = new Vector2(
                _rigidbody.linearVelocity.x,
                _jump
            );
        }

        _attackTime -= Time.deltaTime;
        if (Input.GetKey(KeyCode.LeftShift) && _attackTime <= 0.0f)
        {
            Attack();
        }

        // Change character facing 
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

        // Set animation state parameters
        _animator.SetBool("walking", _rigidbody.linearVelocity.x != 0.0f);

        _collider.enabled = _rigidbody.linearVelocity.y <= 0f;
        if (Input.GetKeyDown(KeyCode.R) || transform.position.y < -8)
            UnityEngine.SceneManagement.SceneManager.LoadScene("Main");
    }

    private void FixedUpdate()
    {
        _collider.enabled = _rigidbody.linearVelocity.y <= 0f;
        Vector2 p = _rigidbody.position;
        if (Mathf.Abs(p.x) > 8.4f)
            _rigidbody.position = new Vector2(Mathf.Clamp(p.x,-8.4f,8.4f),p.y);
    }

    private void OnCollisionEnter2D(Collision2D c) => CheckFeet(c);
    private void OnCollisionStay2D(Collision2D c) => CheckFeet(c);
    private void OnCollisionExit2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("Ground") || c.gameObject.CompareTag("Platform"))
            _isGrounded = false;
    }

    private void CheckFeet(Collision2D c)
    {
        if (!c.gameObject.CompareTag("Ground") && !c.gameObject.CompareTag("Platform")) return;
        for (int i = 0; i < c.contactCount; i++)
            if (c.GetContact(i).normal.y > .6f) _isGrounded = true;
    }

    private void Attack ()
    {
        _attackTime = _attackCooldown;
        _animator.SetTrigger("attack");

        if (_facingLeft)
        {
            _attackLeft.SetActive(true);
        }
        else
        {
            _attackRight.SetActive(true);
        }
    }

}