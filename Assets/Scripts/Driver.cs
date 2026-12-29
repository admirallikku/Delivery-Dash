using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class Driver : MonoBehaviour
{
    bool boost = false;
    bool isGameOver = false;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float steerSpeed = 150f;

    [SerializeField] TMP_Text boostText;
    [SerializeField] TMP_Text healthText;
    [SerializeField] int health = 3;
    [SerializeField] SpriteRenderer driverSprite;

    Color originalColor;
    Coroutine damageFlash;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
  {
    healthText.text = "Health: " + health;

    originalColor = driverSprite.color;
  }
    

    // Update is called once per frame
    void Update()
    {
        float move = 0f;
        float steer = 0f;
        

        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            steer = -1f;
        }

        float moveAmount = move * moveSpeed * Time.deltaTime;
        float steerAmount = steer * steerSpeed * Time.deltaTime;

        transform.Rotate(0, 0, steerAmount);
        transform.Translate(0, moveAmount, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost")&& boost == false)
        {
            boost = true;
            boostText.gameObject.SetActive(true);
            moveSpeed = boostSpeed;
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
{
    moveSpeed = regularSpeed;
    boost = false;

    // boostText.gameObject.SetActive(false);

    if (health > 0)
{
    health--;
    healthText.text = "Health: " + health;

    if (damageFlash != null)
    {
        StopCoroutine(damageFlash);
    }

    damageFlash = StartCoroutine(FlashRed());

    if (health == 0 && !isGameOver)
    {
        isGameOver = true;
        StartCoroutine(GameOverDelay());
    }
}
}

IEnumerator FlashRed()
{
    driverSprite.color = Color.red;

    yield return new WaitForSeconds(0.3f);

    driverSprite.color = originalColor;
    damageFlash = null;
}
IEnumerator GameOverDelay()
{
    yield return new WaitForSeconds(2f);

    SceneManager.LoadScene("GameOver");
}
}
