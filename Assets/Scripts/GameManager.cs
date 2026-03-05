using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TMP_Text textoPuntos;
    public TMP_Text textoTiempo;
    public GameObject panelDerrota;

    private int puntos = 0;
    private float tiempo = 0f; // empieza en 0
    private bool jugando = true;


    void Update()
    {
        if (!jugando) return;

        tiempo += Time.deltaTime;
        textoTiempo.text = "" + Mathf.Floor(tiempo);

        if (tiempo <= 0)
        {
            Perder();
        }
    }
    public void SumarBurbuja()
    {
        if (!jugando) return;

        puntos++;
        textoPuntos.text = "" + puntos;
    }
    public void Perder()
    {
        jugando = false;
        panelDerrota.SetActive(true);
    }

    public void VolverAJugar()
    {
        SceneManager.LoadScene("Juego");
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}

