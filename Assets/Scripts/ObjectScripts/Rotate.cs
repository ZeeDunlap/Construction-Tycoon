using UnityEngine;

public class Rotate : MonoBehaviour
{
    [SerializeField] float rotateSpeed = 25;

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.Rotate(Vector3.up, Time.deltaTime * rotateSpeed);
    }
}
