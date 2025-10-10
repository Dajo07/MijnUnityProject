using UnityEngine;

public class PlayerBewegen : MonoBehaviour
{
    public float speed = 5.0f;

    // ik haat dit
    void Start()
    {

      



    }

    // Update is called once per frame = wat betekent dit
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal"); // A/D of pijltjes links en rechts beweegt player naar links/rechts
        float moveY = Input.GetAxis("Vertical"); // W/S of pijltjes boven en onder beweegt player naar boven/beneden

        Vector3 movement = new Vector3(moveX, 0f, moveY);
        transform.Translate(movement * speed * Time.deltaTime);
    }
}
