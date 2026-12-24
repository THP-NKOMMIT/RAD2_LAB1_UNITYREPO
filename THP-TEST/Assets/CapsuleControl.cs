using UnityEngine;

public class CapsuleControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // INPUT lets us read keyboard, mouse, or controller input.
        if (Input.GetKey(KeyCode.UpArrow))
        {
            // transform.position += new Vector3(0, 0, 1) * Time.deltaTime;
            transform.position += 0.01f * Vector3.up*Time.deltaTime;
        }
    }
}
