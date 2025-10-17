using UnityEngine;

public class Player_Follow : MonoBehaviour
{

    public Transform player;

    Vector3 desired_distance = new Vector3(3.73689318f, 10.8956156f, -68.1693115f);
    Vector3 offset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = desired_distance - player.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = player.position + offset;
        transform.LookAt(player);
    }


}
