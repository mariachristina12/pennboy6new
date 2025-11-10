using UnityEngine;
using System.Collections;

public class Knife : MonoBehaviour
{
    public int damage = 1;
    public float swingAngle = 180f;      // total swing arc
    public float swingDuration = 0.8f;  // time for swing
    public float cooldown = 0.2f;

    private bool isAttacking = false;
    private Quaternion startRot;
    private Quaternion endRot;
    private bool facingRight = true; // updated from player

    private Collider2D col;
    private SpriteRenderer sr;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        sr = GetComponent<SpriteRenderer>();
        if (sr) sr.enabled = false;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isAttacking && collision.CompareTag("Enemy"))
        {
            EnemyBehavior enemy = collision.GetComponent<EnemyBehavior>();
            if (enemy != null)
            {
                float knockbackStrength = 10f; // increase if needed
                Vector2 knockback = new Vector2(facingRight ? knockbackStrength : -knockbackStrength, 0f);
                enemy.TakeDamage(damage, knockback);


            }
        }
    }

    public void StartAttack(bool faceRight)
    {
        if (isAttacking) return;

        facingRight = faceRight;
        StartCoroutine(Swing());
    }

    private IEnumerator Swing()
    {
        isAttacking = true;

        float elapsed = 0f;


        if (facingRight)
        { 
            startRot = Quaternion.Euler(0, 0, 0);
            endRot = Quaternion.Euler(0, 0, 0 - swingAngle);
        } else {
            startRot = Quaternion.Euler(0, 0, 90f - swingAngle);
            endRot = Quaternion.Euler(0, 0, 180f - swingAngle);
        }
       
        transform.localRotation = startRot;

        // enable collider & sprite during swing
        if (col) col.enabled = true;
        if (sr) sr.enabled = true;

        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / swingDuration;
            transform.localRotation = Quaternion.Lerp(startRot, endRot, t);
            yield return null;
        }

        transform.localRotation = endRot;

        if (col) col.enabled = false;
        if (sr) sr.enabled = false;

        yield return new WaitForSeconds(cooldown);

        //gameObject.SetActive(false);
        isAttacking = false;
    }
}
