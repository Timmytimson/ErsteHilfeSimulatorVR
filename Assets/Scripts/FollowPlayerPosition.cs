using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class FollowPlayerPosition : MonoBehaviour
{
    [SerializeField] private GameObject player;

    public Vector3 offset;

    // Geschwindigkeit, mit der das GameObject bewegt wird
    public float speed = 1.0f;

    // Minimale Geschwindigkeit, die das GameObject haben soll
    public float minSpeed = 0.2f;

    void Update()
    {
        Vector3 targetPosition = player.transform.position + player.transform.rotation * offset;

        // Distanz zwischen dem GameObject und dem Ziel berechnen
        float distance = Vector3.Distance(transform.position, targetPosition);

        // Geschwindigkeit skalieren, basierend auf der Distanz
        float scaledSpeed = Mathf.Max(speed * (distance / 10.0f), minSpeed);

        // Hier wird die Position des Spielers auf das GameObject übertragen
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, scaledSpeed * Time.deltaTime);

        // Hier wird das GameObject auf den Spieler ausgerichtet
        transform.rotation = Quaternion.LookRotation(player.transform.position - transform.position, Vector3.up);

        if(gameObject.transform.position.y < 0.5f)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x, 0.5f, gameObject.transform.position.z);
        }
    }
}
