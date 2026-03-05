using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject burbujaPrefab;
    public float tiempoEntreBurbujas = 1f;
    public float minX = -2.5f;
    public float maxX = 2.5f;

    void Start()
    {
        InvokeRepeating("CrearBurbuja", 1f, tiempoEntreBurbujas);
    }
    void CrearBurbuja()
    {
        Vector3 pos = new Vector3(Random.Range(minX, maxX), -5f, 0f);
        Instantiate(burbujaPrefab, pos, Quaternion.identity);
    }
}
