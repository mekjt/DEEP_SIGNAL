using System.Collections.Generic;
using UnityEngine;

public class User_Camera : MonoBehaviour
{
    [SerializeField] private Camera UserC;
    [SerializeField] private GameObject User;
    [SerializeField] private MapManager maps;
    [SerializeField] private float followHeight = 1f;
    [SerializeField, Min(0f)] private float edgePadding = 0.03f;

    private readonly Dictionary<Transform, Bounds> roomBounds = new Dictionary<Transform, Bounds>();
    private float defaultSize;
    private float cameraZ;

    private void Start()
    {
        if (!UserC) UserC = Camera.main;
        if (!User) User = GameObject.FindWithTag("User");
        if (!maps) maps = FindAnyObjectByType<MapManager>();
        if (UserC)
        {
            defaultSize = UserC.orthographicSize;
            cameraZ = UserC.transform.position.z;
        }
    }

    private void LateUpdate()
    {
        if (!UserC || !User) return;
        // 3번 맵도 1·2번 맵과 동일하게 플레이어를 따라가며 화면 경계에 맞춘다.
        Vector3 desired = User.transform.position;
        desired.y += followHeight;
        desired.z = cameraZ;

        Transform frame = maps ? maps.CameraMapRoot : null;
        if (!UserC.orthographic || !frame || !TryGetBounds(frame, out Bounds bounds))
        {
            UserC.transform.position = desired;
            return;
        }

        // Project the viewport onto the room's axes, including while room 3 rotates.
        Vector3 right = frame.InverseTransformVector(Vector3.right);
        Vector3 up = frame.InverseTransformVector(Vector3.up);
        float aspect = Mathf.Max(0.01f, UserC.aspect);
        float xPerSize = Mathf.Abs(right.x) * aspect + Mathf.Abs(up.x);
        float yPerSize = Mathf.Abs(right.y) * aspect + Mathf.Abs(up.y);
        float fit = Mathf.Min(bounds.extents.x / Mathf.Max(xPerSize, 0.0001f),
                              bounds.extents.y / Mathf.Max(yPerSize, 0.0001f));
        float size = Mathf.Min(defaultSize, Mathf.Max(0.01f, fit - edgePadding));
        UserC.orthographicSize = size;

        Vector3 local = frame.InverseTransformPoint(desired);
        float halfX = xPerSize * size;
        float halfY = yPerSize * size;
        local.x = ClampCenter(local.x, bounds.min.x + halfX, bounds.max.x - halfX, bounds.center.x);
        local.y = ClampCenter(local.y, bounds.min.y + halfY, bounds.max.y - halfY, bounds.center.y);
        Vector3 world = frame.TransformPoint(new Vector3(local.x, local.y, 0));
        world.z = cameraZ;
        UserC.transform.position = world;
    }

    private static float ClampCenter(float value, float min, float max, float center)
    {
        return min <= max ? Mathf.Clamp(value, min, max) : center;
    }

    private bool TryGetBounds(Transform frame, out Bounds bounds)
    {
        if (roomBounds.TryGetValue(frame, out bounds)) return true;
        bool found = false;
        bounds = new Bounds();
        foreach (var collider in frame.GetComponentsInChildren<Collider2D>(true))
        {
            if (!collider.enabled || collider.isTrigger || !collider.CompareTag("Ground")) continue;
            if (collider is BoxCollider2D box)
            {
                Vector2 half = box.size * 0.5f;
                for (int x = -1; x <= 1; x += 2)
                for (int y = -1; y <= 1; y += 2)
                    Include(frame.InverseTransformPoint(box.transform.TransformPoint(
                        box.offset + new Vector2(x * half.x, y * half.y))), ref bounds, ref found);
            }
            else if (collider is PolygonCollider2D polygon)
            {
                for (int path = 0; path < polygon.pathCount; path++)
                    foreach (Vector2 point in polygon.GetPath(path))
                        Include(frame.InverseTransformPoint(polygon.transform.TransformPoint(point + polygon.offset)), ref bounds, ref found);
            }
            else if (collider.gameObject.activeInHierarchy)
            {
                Bounds world = collider.bounds;
                for (int x = -1; x <= 1; x += 2)
                for (int y = -1; y <= 1; y += 2)
                    Include(frame.InverseTransformPoint(world.center + new Vector3(x * world.extents.x, y * world.extents.y, 0)), ref bounds, ref found);
            }
        }
        if (found) roomBounds[frame] = bounds;
        return found;
    }

    private static void Include(Vector3 point, ref Bounds bounds, ref bool found)
    {
        point.z = 0;
        if (!found) { bounds = new Bounds(point, Vector3.zero); found = true; }
        else bounds.Encapsulate(point);
    }
}
