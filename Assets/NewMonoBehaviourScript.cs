using UnityEngine;

public class KusKontrol : MonoBehaviour
{
    // Mühendislik pratiği: Editörden değiştirebilmek için SerializeField kullanıyoruz
    [SerializeField] private float ziplamaKuvveti = 30f;

    private Rigidbody2D rb;

    void Start()
    {
        // Objenin üzerindeki Rigidbody 2D bileşenini bulup rb değişkenine bağlıyoruz
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Boşluk tuşuna basıldığı anı yakalıyoruz
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Zıpla();
        }
    }

    void Zıpla()
    {
        // Kuşun X hızını koruyoruz, Y hızını ise yukarı doğru fırlatıyoruz
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, ziplamaKuvveti);
    }
}
