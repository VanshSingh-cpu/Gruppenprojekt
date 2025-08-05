using System;
using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject smallMarioObject;
    public GameObject bigMarioObject;
    private GameObject activeMarioObject;

    private DeathAnimation deathAnimation;
    private CapsuleCollider2D capsuleCollider;

    public bool big => bigMarioObject.activeSelf;
    public bool small => smallMarioObject.activeSelf;
    public bool dead => deathAnimation.enabled;
    public bool starpower { get; private set; }

    private void Awake()
    {
        deathAnimation = GetComponent<DeathAnimation>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        activeMarioObject = smallMarioObject;

        // Ensure correct initial state
        smallMarioObject.SetActive(true);
        bigMarioObject.SetActive(false);
    }

    public void Hit()
    {
        if(!dead && !starpower)
        {
            if (big)
            {
                Shrink();
            }
            else
            {
                Death();
            }
        }
        
    }

    public void Grow()
    {
        smallMarioObject.SetActive(false);
        bigMarioObject.SetActive(true);
        activeMarioObject = bigMarioObject;

        capsuleCollider.size = new Vector2(1f, 2f);
        capsuleCollider.offset = new Vector2(0f, 0.5f);

        StartCoroutine(ScaleAnimation());
    }

    private void Shrink()
    {
        smallMarioObject.SetActive(true);
        bigMarioObject.SetActive(false);
        activeMarioObject = smallMarioObject;

        capsuleCollider.size = new Vector2(1f, 1f);
        capsuleCollider.offset = new Vector2(0f, 0f);

        StartCoroutine(ScaleAnimation());
    }

    private void Death()
    {
        // Determine the current active form before disabling both
        activeMarioObject = big ? bigMarioObject : smallMarioObject;

        // Disable both forms
        smallMarioObject.SetActive(false);
        bigMarioObject.SetActive(false);

        // Assign the correct SpriteRenderer for death animation
        SpriteRenderer activeSpriteRenderer = activeMarioObject.GetComponent<SpriteRenderer>();
        deathAnimation.spriteRenderer = activeSpriteRenderer;

        // Enable death animation script (triggers OnEnable)
        deathAnimation.enabled = true;

        // Restart the level after a delay
        GameManager.Instance.ResetLevel(3f);
    }

    private IEnumerator ScaleAnimation()
    {
        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (Time.frameCount % 4 == 0)
            {
                smallMarioObject.SetActive(!smallMarioObject.activeSelf);
                bigMarioObject.SetActive(!smallMarioObject.activeSelf);
            }

            yield return null;
        }

        smallMarioObject.SetActive(false);
        bigMarioObject.SetActive(false);
        activeMarioObject.SetActive(true);
    }

    public void Starpower(float duration = 10f)
    {
        StartCoroutine(StarpowerAnimation(duration));
    }

    public IEnumerator StarpowerAnimation(float duration)
    {
        starpower = true;
        float elapsed = 0f;

        SpriteRenderer spriteRenderer = activeMarioObject.GetComponent<SpriteRenderer>();

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (Time.frameCount % 4 == 0)
            {
                spriteRenderer.color = UnityEngine.Random.ColorHSV(0f, 1f, 1f, 1f, 1f, 1f);
            }

            yield return null;
        }

        spriteRenderer.color = Color.white;
        starpower = false;
    }
}
