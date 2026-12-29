using UnityEngine;

public class VRPlayerSetup : MonoBehaviour
{
    [Header("VR Player")]
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;

    [Header("Player Settings")]
    public float playerHeight = 1.7f;

    void Start()
    {
        if (head != null)
        {
            head.localPosition = new Vector3(0f, playerHeight, 0f);
        }
    }

    void Update()
    {
        if (head == null)
            return;

        Vector3 headPosition = head.position;
        transform.position = new Vector3(
            headPosition.x,
            transform.position.y,
            headPosition.z
        );
    }
}