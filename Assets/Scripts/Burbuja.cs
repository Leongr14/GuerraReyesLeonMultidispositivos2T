using UnityEngine;

public class Burbuja : MonoBehaviour
{
    public float velocidad = 2f;
    public Sprite spriteNormal;
    public Sprite spriteTocado;
    private GameManager gm;
    private SpriteRenderer sr;
    private bool tocada = false;
    void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = spriteNormal;
    }
    void Update()
    {
        if (!tocada)
        {
            transform.Translate(Vector3.up * velocidad * Time.deltaTime);
        }

        if (transform.position.y > 6f)
        {
            gm.Perder();
            Destroy(gameObject);
        }
    }
    private void OnMouseDown()
    {
        if (tocada) return;

        tocada = true;
        gm.SumarBurbuja();

        sr.sprite = spriteTocado; // cambia el sprite

        Destroy(gameObject, 0.2f); // espera 0.2 segundos antes de destruirla
    }
}
