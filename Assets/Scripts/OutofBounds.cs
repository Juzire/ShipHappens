using TMPro;
using UnityEngine;

public class OutOfBounds : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI outOfBoundsText;

    [Header("Boundary Settings")]
    [SerializeField] private float boundLimit = 35f; 

    void Update()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        Vector3 pos = player.transform.position;

        bool isOutOfBounds = Mathf.Abs(pos.x) >= boundLimit || Mathf.Abs(pos.y) >= boundLimit;

        if (outOfBoundsText != null)
        {
            outOfBoundsText.gameObject.SetActive(isOutOfBounds);
        }
    }
}