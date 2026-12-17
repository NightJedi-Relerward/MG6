using UnityEngine;

public class Rat : MonoBehaviour
{
    [SerializeField] private float _shrinkAmount;
    [SerializeField] private int _spawnAmount = 5;
    [SerializeField] private GameObject _ratPrefab;
    [SerializeField] private SpriteRenderer _explosionPrefab;
    private readonly Color[] _colors = { Color.yellow, Color.red, Color.blue };
    private int _colorIndex;
    private float _nextHit;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Attack") || Time.time < _nextHit) return;
        _nextHit = Time.time + .3f;
        for (int i = 0; i < _spawnAmount; i++) SpawnSmallRat(i);
        SpawnExplosion(_colors[_colorIndex]);
        _colorIndex = (_colorIndex + 1) % _colors.Length;

        // Keep the feet on the floor as the sprite shrinks.
        float oldSize = transform.localScale.x;
        float size = oldSize * _shrinkAmount;
        transform.localScale = new Vector3(size, size, 1);
        transform.position += Vector3.up * ((size - oldSize) * .17134f);
    }

    private void SpawnExplosion(Color color)
    {
        var fx = Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
        fx.color = color;
        fx.gameObject.SetActive(true);
        Destroy(fx.gameObject, .45f);
    }

    private void SpawnSmallRat(int index)
    {
        float angle = Random.Range(-55f, 55f);
        float lane = index - (_spawnAmount - 1) * .5f;
        Vector3 origin = transform.position + new Vector3(lane * .45f, .55f, 0);
        var baby = Instantiate(_ratPrefab, origin, Quaternion.Euler(0, 0, angle));
        baby.GetComponent<Collider2D>().isTrigger = true;
        var rb = baby.GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.linearVelocity = new Vector2(lane * 1.4f, 7.6f - Mathf.Abs(lane) * .7f);
        baby.GetComponent<SpriteRenderer>().sortingOrder = 8;
        Destroy(baby, 2f);
    }
}
