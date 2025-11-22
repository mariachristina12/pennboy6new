using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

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

    private Vector3 originalColPos;

    private HashSet<EnemyBehavior> hitEnemies;  // track enemies hit in this swing

    public Sound sound;

    public GameObject youWinText;


    void Awake()
    {
        col = GetComponent<Collider2D>();
        if (col)
        {
            col.enabled = false;
            originalColPos = col.transform.localPosition;
        }

        sr = GetComponent<SpriteRenderer>();
        if (sr) sr.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isAttacking && collision.CompareTag("Enemy"))
        {
            EnemyBehavior enemy = collision.GetComponent<EnemyBehavior>();
            if (enemy != null && !hitEnemies.Contains(enemy))
            {
                hitEnemies.Add(enemy);
                float knockbackStrength = 4f;
                Vector2 knockback = new Vector2(facingRight ? knockbackStrength : -knockbackStrength, 0f);

                if (enemy.getHealth() == 1)
                {
                    youWinText.SetActive(true);
                }

                enemy.TakeDamage(damage, knockback);
                sound.playSound();



            }
        }
    }

    public void StartAttack(bool faceRight)
    {
        if (isAttacking) return;

        facingRight = faceRight;

        // Move sprite to the correct side
        Vector3 spritePos = transform.localPosition;
        spritePos.x = facingRight ? Mathf.Abs(spritePos.x) : -Mathf.Abs(spritePos.x);
        transform.localPosition = spritePos;

        // Mirror the knife transform for left/right swings
        Vector3 scale = transform.localScale;
        scale.x = facingRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;

    


        StartCoroutine(Swing());
    }

    private IEnumerator Swing()
    {
        isAttacking = true;

        float elapsed = 0f;

        hitEnemies = new HashSet<EnemyBehavior>(); // reset at start of swing



        if (facingRight)
        {
            startRot = Quaternion.Euler(0, 0, 0);
            endRot = Quaternion.Euler(0, 0, -swingAngle);
        }
        else
        {
            startRot = Quaternion.Euler(0, 0, 0);
            endRot = Quaternion.Euler(0, 0, swingAngle);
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
