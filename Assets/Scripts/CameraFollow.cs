using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    [Header("Tracking Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Dynamic Zoom Settings (Co-Op)")]
    [SerializeField] private float soloZoom = 8f;
    [SerializeField] private float minCoOpZoom = 7f;
    [SerializeField] private float maxCoOpZoom = 13f;

    [Header("Arena Bounds")]
    [SerializeField] private float arenaBoundX = 35f;
    [SerializeField] private float arenaBoundY = 35f;

    private Camera cam;
    private Transform currentTarget;
    private Transform target1;
    private Transform target2;
    private bool isCoOp = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (cam == null) return;

        Vector3 targetPosition = transform.position;
        float targetZoom = soloZoom;

        if (isCoOp && target1 != null && target1.gameObject.activeInHierarchy && target2 != null && target2.gameObject.activeInHierarchy)
        {
            Vector3 midpoint = (target1.position + target2.position) / 2f;
            targetPosition = midpoint + offset;
            float distance = Vector3.Distance(target1.position, target2.position);
            targetZoom = Mathf.Clamp(distance / 2f + minCoOpZoom, minCoOpZoom, maxCoOpZoom);
        }
        else
        {
            FindActivePlayer();
            if (currentTarget != null && currentTarget.gameObject.activeInHierarchy)
            {
                targetPosition = currentTarget.position + offset;
                targetZoom = soloZoom;
            }
        }
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, smoothSpeed * Time.deltaTime);

        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * cam.aspect;

        float minCamX = -arenaBoundX + horzExtent;
        float maxCamX = arenaBoundX - horzExtent;
        float minCamY = -arenaBoundY + vertExtent;
        float maxCamY = arenaBoundY - vertExtent;

        targetPosition.x = Mathf.Clamp(targetPosition.x, minCamX, maxCamX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minCamY, maxCamY);

        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }

    public void SetSoloTarget(Transform player)
    {
        isCoOp = false;
        currentTarget = player;
    }

    public void SetCoOpTargets(Transform player1, Transform player2)
    {
        isCoOp = true;
        target1 = player1;
        target2 = player2;
    }

    private void FindActivePlayer()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        if (players.Length >= 2)
        {
            isCoOp = true;
            target1 = players[0].transform;
            target2 = players[1].transform;
        }
        else if (players.Length == 1)
        {
            isCoOp = false;
            currentTarget = players[0].transform;
        }
        else
        {
            currentTarget = null;
        }
    }
}