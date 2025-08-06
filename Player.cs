using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed;

    public GameObject bullet;

    public Transform shootingPoint;

    GameController m_gc;

    // Start is called before the first frame update
    void Start()
    {
        m_gc = FindObjectOfType<GameController>();
    }

    // Update is called once per frame
    void Update()
    {
        float xDir = Input.GetAxisRaw("Horizontal");

        if((xDir < 0 && transform.position.x <= -7.5f) || (xDir > 0 && transform.position.x >= 8))
            return;

        transform.position += Vector3.right * moveSpeed * xDir * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if(bullet && shootingPoint)
        {
            Instantiate(bullet, shootingPoint.position, Quaternion.identity);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            m_gc.SetGameOverState(true);

            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
