
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelThreeLaserPuzzle : MonoBehaviour
{
    [Header("Laser Settings")]
    [SerializeField] private Vector2 beamDirection = Vector2.right;

    [Header("Scene References")]
    [SerializeField] private Transform[] cubes = new Transform[4];
    [SerializeField] private Collider2D[] cubeColliders = new Collider2D[4];

    [SerializeField] private Collider2D receiverCollider;
    [SerializeField] private Collider2D secondaryReceiverCollider;

    [SerializeField] private Transform secondaryEmitter;

    [SerializeField] private SpriteRenderer receiverVisual;
    [SerializeField] private SpriteRenderer secondaryReceiverVisual;

    [SerializeField] private SpriteRenderer indicator;
    [SerializeField] private SpriteRenderer secondaryIndicator;

    [Header("Initial Positions")]
    [SerializeField] private Vector2 receiverPosition = new Vector2(72f, 9f);

    [SerializeField]
    private Vector2 secondaryEmitterPosition =
        new Vector2(76.04f, -10.72356f);

    [SerializeField]
    private Vector2 secondaryReceiverRoute =
        new Vector2(71.25f, -5.72356f);

    readonly Vector3[] initialPositions = new Vector3[4];
    readonly Quaternion[] initialRotations = new Quaternion[4];

    readonly List<Vector3> points = new List<Vector3>(10);

    Transform player;
    Transform exitPortal;

    LineRenderer beam;
    LineRenderer secondaryBeam;

    int held = -1;

    bool solved;
    bool secondarySolved;
    bool completed;
    bool lit;
    bool secondLit;
    bool placementBlocked;
    bool wasPlacementBlocked;
    bool portalShown;

    GUIStyle heading;
    GUIStyle detail;

    static readonly Color Cyan = new Color(0.12f, 0.85f, 1f);
    static readonly Color Green = new Color(0.15f, 1f, 0.32f);
    static readonly Color Off = new Color(0.22f, 0.28f, 0.32f);
    static readonly Color Amber = new Color(1f, 0.65f, 0.16f);

    public bool IsSolved => solved && secondarySolved;

    void Awake()
    {
        var room = transform.parent;
        if (!room) return;

        exitPortal = room.Find("Y");
        if (!exitPortal) return;

        var goal = exitPortal.GetComponentInChildren<GoalTrigger>(true);
        var box = goal ? goal.GetComponent<BoxCollider2D>() : null;

        if (!goal || !box) return;

        // 중앙 탈출 포탈 위치 및 크기 설정
        exitPortal.localPosition = Vector3.zero;
        exitPortal.localScale = new Vector3(1.8f, 1.8f, 1f);

        goal.transform.localPosition = Vector3.zero;
        goal.transform.localScale = Vector3.one;

        box.offset = Vector2.zero;
        box.size = Vector2.one;

        // 시작 시 탈출 포탈 비활성화
        exitPortal.gameObject.SetActive(false);

        var spawn = room.Find("Room3 Spwon");

        if (spawn)
            spawn.localPosition = new Vector3(0.8f, -2.5f, 0);
    }

    void Start()
    {
        var user = GameObject.FindWithTag("User");

        if (user)
            player = user.transform;

        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        for (int i = 0; i < cubes.Length; i++)
        {
            initialPositions[i] = cubes[i].position;
            initialRotations[i] = cubes[i].rotation;
        }

        var shader = Shader.Find("Sprites/Default");

        beam = gameObject.AddComponent<LineRenderer>();
        ConfigureBeam(beam, Cyan, shader);

        secondaryBeam =
            secondaryEmitter.gameObject.AddComponent<LineRenderer>();

        ConfigureBeam(secondaryBeam, Amber, shader);
    }

    bool ValidateReferences()
    {
        if (cubes == null || cubes.Length != 4 ||
            cubeColliders == null || cubeColliders.Length != 4)
        {
            Debug.LogError(
                "L3: Cube arrays must contain exactly 4 elements.",
                this);

            return false;
        }

        for (int i = 0; i < 4; i++)
        {
            if (!cubes[i] || !cubeColliders[i])
            {
                Debug.LogError(
                    $"L3: Refraction cube {i + 1} reference missing.",
                    this);

                return false;
            }

            if (cubeColliders[i].transform != cubes[i])
            {
                Debug.LogError(
                    $"L3: Cube {i + 1} Collider does not belong to its Transform.",
                    this);

                return false;
            }
        }

        if (!receiverCollider || !secondaryReceiverCollider ||
            !secondaryEmitter)
        {
            Debug.LogError(
                "L3: Receiver or secondary emitter reference missing.",
                this);

            return false;
        }

        if (!receiverVisual || !secondaryReceiverVisual ||
            !indicator || !secondaryIndicator)
        {
            Debug.LogError(
                "L3: One or more visual references are missing.",
                this);

            return false;
        }

        return true;
    }

    void ConfigureBeam(LineRenderer line, Color color, Shader shader)
    {
        line.useWorldSpace = true;
        line.startWidth = line.endWidth = 0.075f;
        line.startColor = line.endColor = color;
        line.sortingOrder = 20;

        if (shader)
            line.material = new Material(shader);
    }

    void Update()
    {
        if (!beam) return;

        if (!player)
        {
            var user = GameObject.FindWithTag("User");

            if (user)
                player = user.transform;
        }

        if (held >= 0 &&
            (held >= cubes.Length || !cubes[held]))
            held = -1;

        var keyboard = Keyboard.current;

        if (keyboard != null &&
            keyboard.rKey.wasPressedThisFrame)
            ResetPuzzle();

        if (player && keyboard != null &&
            keyboard.eKey.wasPressedThisFrame)
        {
            if (held >= 0)
            {
                if (!IsBlocked(cubes[held].position, held))
                {
                    cubeColliders[held].enabled = true;
                    held = -1;
                    placementBlocked = false;
                }
                else
                {
                    placementBlocked = true;
                }
            }
            else
            {
                float best = 2.1f;

                for (int i = 0; i < cubes.Length; i++)
                {
                    if (!cubes[i].gameObject.activeInHierarchy)
                        continue;

                    float distance = Vector2.Distance(
                        player.position,
                        cubes[i].position);

                    if (distance < best)
                    {
                        best = distance;
                        held = i;
                    }
                }

                if (held >= 0)
                    cubeColliders[held].enabled = false;
            }
        }

        if (held >= 0 && player && Camera.main &&
            Mouse.current != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(
                Mouse.current.position.ReadValue());

            var plane = new Plane(
                Vector3.forward,
                player.position);

            if (plane.Raycast(ray, out float distance))
            {
                Vector2 aim = (Vector2)(
                    ray.GetPoint(distance) - player.position);

                if (aim.sqrMagnitude > 0.01f)
                {
                    aim.Normalize();

                    Vector3 candidate =
                        player.position + (Vector3)(aim * 1.15f);

                    candidate = SnapToBeam(candidate);

                    placementBlocked = IsBlocked(candidate, held);

                    if (!placementBlocked)
                    {
                        cubes[held].position = candidate;

                        Vector2 localAim =
                            transform.InverseTransformDirection(aim);

                        float angle =
                            Mathf.Atan2(localAim.y, localAim.x) *
                            Mathf.Rad2Deg - 90f;

                        cubes[held].rotation =
                            transform.rotation *
                            Quaternion.Euler(
                                0, 0,
                                Mathf.Round(angle / 45f) * 45f);
                    }
                }
            }
        }

        TraceBeam();
    }

    bool IsBlocked(Vector3 position, int index)
    {
        foreach (var hit in Physics2D.OverlapCircleAll(position, 0.37f))
        {
            if (hit.CompareTag("Ground"))
                return true;

            for (int i = 0; i < cubeColliders.Length; i++)
            {
                if (i != index && hit == cubeColliders[i])
                    return true;
            }
        }

        return false;
    }

    Vector3 SnapToBeam(Vector3 candidate)
    {
        Vector2 direction = transform.TransformDirection(
            beamDirection.sqrMagnitude > 0
                ? beamDirection.normalized
                : Vector2.right);

        Vector2[] origins =
        {
            transform.position,
            secondaryEmitter.position
        };

        Vector2[] directions =
        {
            direction,
            transform.TransformDirection(Vector2.left)
        };

        Vector2 best = candidate;
        float bestDistance = 0.35f;

        for (int i = 0; i < origins.Length; i++)
        {
            float along = Vector2.Dot(
                (Vector2)candidate - origins[i],
                directions[i]);

            if (along < 0.8f || along > 20f)
                continue;

            Vector2 projected =
                origins[i] + directions[i] * along;

            float distance = Vector2.Distance(
                candidate,
                projected);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = projected;
            }
        }

        return new Vector3(best.x, best.y, candidate.z);
    }

    void TraceBeam()
    {
        bool wasLit = lit;
        bool wasSecondLit = secondLit;

        Vector2 direction = transform.TransformDirection(
            beamDirection.sqrMagnitude > 0
                ? beamDirection.normalized
                : Vector2.right);

        lit = TraceRay(
            transform.position,
            direction,
            receiverCollider,
            beam);

        if (lit && held < 0)
            solved = true;

        if (lit && !wasLit && held < 0)
            GameAudio.PlayLaserConnect();

        receiverVisual.color = lit ? Green : Off;
        indicator.color = solved ? Green : Off;

        secondLit = TraceRay(
            secondaryEmitter.position,
            transform.TransformDirection(Vector2.left),
            secondaryReceiverCollider,
            secondaryBeam);

        if (secondLit && held < 0)
            secondarySolved = true;

        if (secondLit && !wasSecondLit && held < 0)
            GameAudio.PlayLaserConnect();

        secondaryReceiverVisual.color = secondLit ? Green : Off;
        secondaryIndicator.color = secondarySolved ? Green : Off;

        if (placementBlocked && !wasPlacementBlocked)
            GameAudio.PlayFailure();

        wasPlacementBlocked = placementBlocked;

        // 두 레이저 퍼즐이 모두 해결되면 탈출 포탈 생성
        if (IsSolved)
            ShowExitPortal();
    }

    void ShowExitPortal()
    {
        if (portalShown)
            return;

        portalShown = true;

        // 들고 있는 큐브가 있다면 놓기 처리
        held = -1;

        // 거울 큐브 4개 제거
        for (int i = 0; i < cubes.Length; i++)
        {
            if (cubes[i])
                cubes[i].gameObject.SetActive(false);
        }

        // 중앙 탈출 포탈 활성화
        if (exitPortal)
            exitPortal.gameObject.SetActive(true);
    }

    bool TraceRay(
        Vector2 origin,
        Vector2 direction,
        Collider2D target,
        LineRenderer line)
    {
        points.Clear();

        points.Add(new Vector3(
            origin.x,
            origin.y,
            -0.3f));

        bool reached = false;

        for (int bounce = 0; bounce < 8; bounce++)
        {
            float distance = 35f;
            Collider2D nearest = null;

            foreach (var hit in Physics2D.RaycastAll(
                origin,
                direction,
                distance))
            {
                if (!hit.collider)
                    continue;

                if (hit.collider.CompareTag("Ground") &&
                    hit.distance > 0.015f &&
                    hit.distance < distance)
                {
                    distance = hit.distance;
                    nearest = hit.collider;
                }
            }

            for (int i = 0; i < cubeColliders.Length + 2; i++)
            {
                Collider2D candidate =
                    i < cubeColliders.Length
                        ? cubeColliders[i]
                        : i == cubeColliders.Length
                            ? receiverCollider
                            : secondaryReceiverCollider;

                bool preview = i == held;

                if (!(candidate is BoxCollider2D box) ||
                    (!box.enabled && !preview) ||
                    !box.gameObject.activeInHierarchy)
                    continue;

                if (RayBox(
                    origin,
                    direction,
                    box,
                    out float hitDistance) &&
                    hitDistance < distance)
                {
                    distance = hitDistance;
                    nearest = candidate;
                }
            }

            int index = System.Array.IndexOf(
                cubeColliders,
                nearest);

            Vector2 end = index >= 0 && nearest
                ? (Vector2)cubes[index].position
                : origin + direction * distance;

            points.Add(new Vector3(
                end.x,
                end.y,
                -0.3f));

            if (nearest == target && nearest)
            {
                reached = true;
                break;
            }

            if (index < 0 || !nearest || !cubes[index])
                break;

            direction = Vector2.Reflect(
                direction,
                (Vector2)cubes[index].up).normalized;

            origin = end + direction * 0.03f;
        }

        line.positionCount = points.Count;

        for (int i = 0; i < points.Count; i++)
            line.SetPosition(i, points[i]);

        return reached;
    }

    static bool RayBox(
        Vector2 origin,
        Vector2 direction,
        BoxCollider2D box,
        out float distance)
    {
        Vector2 p =
            (Vector2)box.transform.InverseTransformPoint(origin)
            - box.offset;

        Vector2 d =
            box.transform.InverseTransformVector(direction);

        Vector2 half = box.size * 0.5f;

        float near = 0f;
        float far = 35f;

        for (int axis = 0; axis < 2; axis++)
        {
            if (Mathf.Abs(d[axis]) < 0.00001f)
            {
                if (Mathf.Abs(p[axis]) > half[axis])
                {
                    distance = 0;
                    return false;
                }

                continue;
            }

            float a = (-half[axis] - p[axis]) / d[axis];
            float b = (half[axis] - p[axis]) / d[axis];

            if (a > b)
            {
                float swap = a;
                a = b;
                b = swap;
            }

            near = Mathf.Max(near, a);
            far = Mathf.Min(far, b);

            if (near > far)
            {
                distance = 0;
                return false;
            }
        }

        distance = near;
        return near > 0.015f && far >= near;
    }

    public bool TryComplete()
    {
        if (!IsSolved)
            return false;

        completed = true;
        return true;
    }

    void ResetPuzzle()
    {
        foreach (var goal in transform.root.GetComponentsInChildren<GoalTrigger>(true))
            goal.ResetGoal();

        held = -1;

        // 거울 큐브 복구
        for (int i = 0; i < cubes.Length; i++)
        {
            if (!cubes[i])
                continue;

            cubes[i].gameObject.SetActive(true);

            cubes[i].position = initialPositions[i];
            cubes[i].rotation = initialRotations[i];

            cubeColliders[i].enabled = true;
        }

        // 탈출 포탈 숨기기
        if (exitPortal)
            exitPortal.gameObject.SetActive(false);

        portalShown = false;

        if (completed)
            GameAudio.PlayUiClick();
        else if (solved || secondarySolved)
            GameAudio.PlayFailure();

        if (completed && player)
        {
            var spawn = transform.parent.Find("Room3 Spwon");

            if (spawn)
            {
                player.position = spawn.position;

                var body = player.GetComponent<Rigidbody2D>();

                if (body)
                    body.linearVelocity = Vector2.zero;
            }
        }

        solved = false;
        secondarySolved = false;
        completed = false;

        lit = false;
        secondLit = false;

        placementBlocked = false;
        wasPlacementBlocked = false;
    }

    void OnGUI()
    {
        if (!beam || GameplayMenuController.IsMenuOpen)
            return;

        if (heading == null)
        {
            heading = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };

            heading.normal.textColor = Color.white;

            detail = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14
            };

            detail.normal.textColor =
                new Color(0.8f, 0.92f, 1f);
        }

        float width = Mathf.Min(440, Screen.width - 24);

        GUI.Box(
            new Rect(12, 12, width, 82),
            GUIContent.none);

        GUI.Label(
            new Rect(24, 16, width - 24, 26),
            completed
                ? "L3 COMPLETE"
                : "L3 / LASER RELAYS " +
                  ((solved ? 1 : 0) +
                   (secondarySolved ? 1 : 0)) + "/2",
            heading);

        string status = completed
            ? "R Restart puzzle"
            : IsSolved
                ? "Signals stored. Reach the exit. | R Reset"
                : held >= 0
                    ? (placementBlocked
                        ? "Placement blocked | Move away from walls"
                        : "Mouse Aim | E Drop | R Reset")
                    : "E Pick up / drop | Mouse Aim | R Reset";

        GUI.Label(
            new Rect(24, 46, width - 24, 38),
            status,
            detail);
    }

    void OnDisable()
    {
        if (held >= 0 && cubeColliders[held])
            cubeColliders[held].enabled = true;

        held = -1;
    }

    void OnDestroy()
    {
        if (beam)
        {
            if (beam.material)
                Destroy(beam.material);

            Destroy(beam);
        }

        if (secondaryBeam)
        {
            if (secondaryBeam.material)
                Destroy(secondaryBeam.material);

            Destroy(secondaryBeam);
        }
    }
}
