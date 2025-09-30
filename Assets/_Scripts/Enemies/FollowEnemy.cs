using System.ComponentModel;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class Enemy : MonoBehaviour, IEnemy
{
    public float moveSpeed = 2f;
    public float detectRange = 3f;

    PlayerController player;
    Transform playerTransform;

    void Start()
    {
        player = Game.Instance.Player;
        playerTransform = player.transform;
    }

    void Update()
    {
        var distance = Vector3.Distance(transform.position, player.transform.position);
        if (distance < detectRange)
            transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, moveSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerController>();
        if (player)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(transform.position, 0.5f);
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}
