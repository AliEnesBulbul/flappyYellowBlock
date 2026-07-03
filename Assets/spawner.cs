using UnityEngine;

public class spawner : MonoBehaviour
{

    [SerializeField] private GameObject boruPrefab;

    [SerializeField] private float uretmeSuresi = 2f;
    [SerializeField] private float yukseklikAraligi = 2f;

    private float zamanlayici = 0f;



    void Start()
    {
        BoruUret();
    }

    void Update()
    {
        zamanlayici += Time.deltaTime;

        if(zamanlayici >= uretmeSuresi)
        {
            BoruUret();
            zamanlayici = 0f;
        }
    }

    void BoruUret()
    {
        float rastgeleY = Random.Range(-yukseklikAraligi, yukseklikAraligi);

        Vector3 uretimPozisyonu = new Vector3(transform.position.x, transform.position.y + rastgeleY, transform.position.z);

        Instantiate(boruPrefab, uretimPozisyonu, Quaternion.identity);

    }
}
