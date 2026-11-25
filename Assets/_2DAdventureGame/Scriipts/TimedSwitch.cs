using System.Collections;
using UnityEngine;

public class TimedSwitch : MonoBehaviour
{
    public GameObject door;
    public float openTime = 5.0f;
    public Color activeColor = Color.green;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
        {
            return;
        }

        StopAllCoroutines();
        StartCoroutine(OpenDoorFor(openTime));
    }

    IEnumerator OpenDoorFor(float seconds)
    {
        door.SetActive(false);
        if (spriteRenderer != null)
        {
            spriteRenderer.color = activeColor;
        }

        yield return new WaitForSeconds(seconds);

        door.SetActive(true);
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
}