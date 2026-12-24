using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject[] slimes;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI infoText;

    public int score = 0;
    public int ammo = 6;
    private float timer = 0f;

    void Start()
    {
        infoText.text = "Кликай по слаймам, чтобы покормить!";
        UpdateTexts();
    }

    void Update()
    {
        timer = timer + Time.deltaTime;
        if (timer >= 1.5f)
        {
            SpawnSlime();
            timer = 0f;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (ammo > 0)
            {
                // Проверяем, нажали ли мы на слайма
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

                if (hit.collider != null && hit.collider.GetComponent<Slime>() != null)
                {
                    ammo = ammo - 1;
                    hit.collider.GetComponent<Slime>().Feed();
                    UpdateTexts();
                }
            }
            else
            {
                infoText.text = "Конфетки кончились! Жми R";
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ammo = 6;
            infoText.text = "Конфетки пополнены!";
            UpdateTexts();
        }
    }

    void SpawnSlime()
    {
        int index = Random.Range(0, slimes.Length);

        Vector3 camPos = Camera.main.transform.position;
        float randomX = Random.Range(camPos.x - 5f, camPos.x + 5f);
        Vector3 pos = new Vector3(randomX, camPos.y - 5f, 0);

        GameObject newSlime = Instantiate(slimes[index], pos, Quaternion.identity);
        newSlime.GetComponent<Slime>().manager = this;
    }

    public void HitSlime()
    {
        score = score + 10;
        infoText.text = "Ням! Покормил!";
        UpdateTexts();
    }

    void UpdateTexts()
    {
        scoreText.text = "Очки: " + score;
        ammoText.text = "Конфетки: " + ammo + " / 6";
    }
}