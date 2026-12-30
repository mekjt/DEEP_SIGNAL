using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelThreeLaserPuzzle : MonoBehaviour
{
    [SerializeField] Vector2 beamDirection = Vector2.right;
    [SerializeField] Vector2 receiverPosition = new Vector2(72f, 9f);
    [SerializeField] Vector2 secondaryEmitterPosition = new Vector2(76.04f, -10.72356f);
    [SerializeField] Vector2 secondaryReceiverRoute = new Vector2(71.25f, -5.72356f);
    [SerializeField] Vector2[] cubePositions = { new Vector2(70.8f, 8.5f), new Vector2(73f, 7f), new Vector2(72f, 12f) };

    readonly Transform[] cubes = new Transform[3];
    readonly Collider2D[] cubeColliders = new Collider2D[3];
    readonly Vector3[] initialPositions = new Vector3[3];
    readonly Quaternion[] initialRotations = new Quaternion[3];
    readonly List<GameObject> created = new List<GameObject>();
    readonly List<Vector3> points = new List<Vector3>(10);
    Transform player;
    Collider2D receiverCollider;
    SpriteRenderer receiverVisual, indicator, secondaryReceiverVisual, secondaryIndicator;
    Collider2D secondaryReceiverCollider;
    Transform secondaryEmitter;
    LineRenderer beam, secondaryBeam;
    Sprite square;
    Texture2D fallbackTexture;
    Material lineMaterial;
    int held = -1;
    bool solved, secondarySolved, completed, lit, secondLit, placementBlocked, wasPlacementBlocked;
    GUIStyle heading, detail;
    static readonly Color Cyan = new Color(0.12f, 0.85f, 1f);
    static readonly Color Green = new Color(0.15f, 1f, 0.32f);
    static readonly Color Off = new Color(0.22f, 0.28f, 0.32f);
    static readonly Color Amber = new Color(1f, 0.65f, 0.16f);

    public bool IsSolved => solved && secondarySolved;

    void Awake()
    {
        // Reuse the room's yellow exit and its existing goal trigger.
        var room = transform.parent;
        if (!room) return;
        var exit = room.Find("Y");
        if (!exit) return;
        var goal = exit.GetComponentInChildren<GoalTrigger>(true);
        var box = goal ? goal.GetComponent<BoxCollider2D>() : null;
        if (!goal || !box) return;
        exit.localPosition = new Vector3(.78f, .73f, 0);
        exit.localScale = new Vector3(1.8f, 1.8f, 1);
        goal.transform.localPosition = Vector3.zero;
        goal.transform.localScale = Vector3.one;
        box.offset = Vector2.zero;
        box.size = Vector2.one;
        var spawn = room.Find("Room3 Spwon");
        if (spawn) spawn.localPosition = new Vector3(.8f, -2.5f, 0);
    }

    void Start()
    {
        var user = GameObject.FindWithTag("User");
        if (user) player = user.transform;
        var source = GetComponent<SpriteRenderer>();
        square = source ? source.sprite : null;
        if (!square)
        {
            fallbackTexture = new Texture2D(1, 1);
            fallbackTexture.SetPixel(0, 0, Color.white);
            fallbackTexture.Apply();
            square = Sprite.Create(fallbackTexture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 1);
        }
        if (!BindSceneObjects())
        {
        for (int i = 0; i < cubes.Length && i < cubePositions.Length; i++)
        {
            var obj = MakeSquare("Refraction cube " + (i + 1), transform, MapPoint(cubePositions[i]), Vector2.one * 0.85f, Cyan);
            cubes[i] = obj.transform;
            cubes[i].localRotation = Quaternion.Euler(0, 0, 45);
            initialPositions[i] = cubes[i].localPosition;
            initialRotations[i] = cubes[i].localRotation;
            var col = obj.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            cubeColliders[i] = col;
            var stripe = MakeSquare("Reflective face", cubes[i], Vector3.zero, Vector2.one, Color.white);
            stripe.transform.localPosition = Vector3.zero;
            stripe.transform.localScale = new Vector3(0.72f, 0.12f, 1);
            stripe.GetComponent<SpriteRenderer>().sortingOrder = 23;
        }
        var receiver = MakeSquare("L3 laser receiver", transform, MapPoint(receiverPosition), Vector2.one * 0.75f, Off);
        receiverVisual = receiver.GetComponent<SpriteRenderer>();
        var rc = receiver.AddComponent<BoxCollider2D>();
        rc.isTrigger = true;
        receiverCollider = rc;
        var wing = transform.parent ? transform.parent.Find("L4") : null;
        if (wing)
        {
            // Mount the two signals on separate pieces of the existing L4 wing.
            MakeWingSignal(wing, "Square (9)", "L3 completion indicator", true);
            MakeWingSignal(wing, "Square (10)", "Other completion indicator", false);
        }
        }
        BindSecondary();
        // Keep the scene's visible receivers aligned with their configured beam routes.
        SetMapPosition(receiverCollider ? receiverCollider.transform : null, receiverPosition);
        SetMapPosition(secondaryEmitter, secondaryEmitterPosition);
        SetMapPosition(secondaryReceiverCollider ? secondaryReceiverCollider.transform : null, secondaryReceiverRoute);
        beam = gameObject.AddComponent<LineRenderer>();
        beam.useWorldSpace = true;
        beam.startWidth = beam.endWidth = 0.075f;
        beam.startColor = beam.endColor = Cyan;
        beam.sortingOrder = 20;
        var shader = Shader.Find("Sprites/Default");
        if (shader) { lineMaterial = new Material(shader); beam.material = lineMaterial; }
        secondaryBeam = secondaryEmitter.gameObject.AddComponent<LineRenderer>();
        secondaryBeam.useWorldSpace = true;
        secondaryBeam.startWidth = secondaryBeam.endWidth = 0.075f;
        secondaryBeam.startColor = secondaryBeam.endColor = Amber;
        secondaryBeam.sortingOrder = 20;
        if (lineMaterial) secondaryBeam.sharedMaterial = lineMaterial;
    }

    void BindSecondary()
    {
        secondaryEmitter = transform.Find("L3 secondary emitter");
        if (!secondaryEmitter)
        {
            var emitter = MakeSquare("L3 secondary emitter", transform, MapPoint(secondaryEmitterPosition), Vector2.one * .9f, Off);
            secondaryEmitter = emitter.transform;
            secondaryEmitter.localRotation = Quaternion.identity;
        }
        var receiver = transform.Find("L3 secondary receiver");
        if (!receiver)
        {
            var obj = MakeSquare("L3 secondary receiver", transform, MapPoint(secondaryReceiverRoute), Vector2.one * .75f, Off);
            obj.AddComponent<BoxCollider2D>().isTrigger = true;
            receiver = obj.transform;
        }
        secondaryReceiverCollider = receiver.GetComponent<Collider2D>();
        secondaryReceiverVisual = receiver.GetComponent<SpriteRenderer>();
        var wing = transform.parent ? transform.parent.Find("L4") : null;
        var signal = wing ? wing.Find("Other completion indicator") : null;
        if (signal) secondaryIndicator = signal.GetComponent<SpriteRenderer>();
    }

    bool BindSceneObjects()
    {
        var receiver = transform.Find("L3 laser receiver");
        var wing = transform.parent ? transform.parent.Find("L4") : null;
        var signal = wing ? wing.Find("L3 completion indicator") : null;
        if (!receiver || !signal) return false;
        var found = new Transform[cubes.Length];
        for (int i = 0; i < found.Length; i++)
        {
            found[i] = transform.Find("Refraction cube " + (i + 1));
            if (!found[i] || !found[i].GetComponent<Collider2D>()) return false;
        }
        receiverCollider = receiver.GetComponent<Collider2D>();
        receiverVisual = receiver.GetComponent<SpriteRenderer>();
        indicator = signal.GetComponent<SpriteRenderer>();
        if (!receiverCollider || !receiverVisual || !indicator) return false;
        for (int i = 0; i < cubes.Length; i++)
        {
            cubes[i] = found[i];
            cubeColliders[i] = found[i].GetComponent<Collider2D>();
            initialPositions[i] = found[i].localPosition;
            initialRotations[i] = found[i].localRotation;
        }
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 direction = transform.TransformDirection(beamDirection.sqrMagnitude > 0 ? beamDirection.normalized : Vector2.right);
        Gizmos.color = Cyan;
        Gizmos.DrawRay(transform.position, direction * 2);
        Gizmos.DrawWireSphere(transform.position + direction * 2, 0.12f);
    }

    Vector3 MapPoint(Vector2 initialPosition)
    {
        return transform.TransformPoint(new Vector3(initialPosition.x - 65.96f, initialPosition.y - 14.35f, 0));
    }

    void SetMapPosition(Transform item, Vector2 position)
    {
        if (!item) return;
        Vector3 world = MapPoint(position);
        world.z = item.position.z;
        item.position = world;
    }

    GameObject MakeSquare(string label, Transform parent, Vector3 worldPosition, Vector2 size, Color color)
    {
        var obj = new GameObject(label);
        created.Add(obj);
        obj.transform.SetParent(parent, true);
        obj.transform.position = new Vector3(worldPosition.x, worldPosition.y, -0.15f);
        obj.transform.localScale = new Vector3(size.x, size.y, 1);
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = color;
        sr.sortingOrder = 22;
        return obj;
    }

    void MakeWingSignal(Transform wing, string pieceName, string label, bool linked)
    {
        var piece = wing.Find(pieceName);
        Vector3 position = piece ? piece.position : wing.position;
        var obj = MakeSquare(label, wing, position, Vector2.one * 0.55f, Off);
        var local = obj.transform.localPosition;
        local.z = -0.3f;
        obj.transform.localPosition = local;
        obj.GetComponent<SpriteRenderer>().sortingOrder = 50;
        if (linked) indicator = obj.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!beam) return;
        if (!player)
        {
            var user = GameObject.FindWithTag("User");
            if (user) player = user.transform;
        }
        if (held >= 0 && (held >= cubes.Length || !cubes[held])) held = -1;
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame) ResetPuzzle();
        if (player && keyboard != null && keyboard.eKey.wasPressedThisFrame)
        {
            if (held >= 0)
            {
                if (!IsBlocked(cubes[held].position, held))
                {
                    cubeColliders[held].enabled = true;
                    held = -1;
                    placementBlocked = false;
                }
                else placementBlocked = true;
            }
            else
            {
                float best = 2.1f;
                for (int i = 0; i < cubes.Length; i++)
                {
                    if (!cubes[i]) continue;
                    float distance = Vector2.Distance(player.position, cubes[i].position);
                    if (distance < best) { best = distance; held = i; }
                }
                if (held >= 0) cubeColliders[held].enabled = false;
            }
        }
        if (held >= 0 && player && Camera.main && Mouse.current != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            var plane = new Plane(Vector3.forward, player.position);
            if (plane.Raycast(ray, out float distance))
            {
                Vector2 aim = (Vector2)(ray.GetPoint(distance) - player.position);
                if (aim.sqrMagnitude > 0.01f)
                {
                    aim.Normalize();
                    Vector3 candidate = player.position + (Vector3)(aim * 1.15f);
                    candidate = SnapToBeam(candidate);
                    placementBlocked = IsBlocked(candidate, held);
                    if (!placementBlocked)
                    {
                        cubes[held].position = candidate;
                        Vector2 localAim = transform.InverseTransformDirection(aim);
                        float angle = Mathf.Atan2(localAim.y, localAim.x) * Mathf.Rad2Deg - 90f;
                        cubes[held].rotation = transform.rotation * Quaternion.Euler(0, 0, Mathf.Round(angle / 45f) * 45f);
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
            if (hit.CompareTag("Ground")) return true;
            for (int i = 0; i < cubeColliders.Length; i++)
                if (i != index && hit == cubeColliders[i]) return true;
        }
        return false;
    }

    Vector3 SnapToBeam(Vector3 candidate)
    {
        Vector2 direction = transform.TransformDirection(beamDirection.sqrMagnitude > 0 ? beamDirection.normalized : Vector2.right);
        Vector2[] origins = { transform.position, secondaryEmitter ? (Vector2)secondaryEmitter.position : (Vector2)transform.position };
        Vector2[] directions = { direction, (Vector2)transform.TransformDirection(Vector2.left) };
        Vector2 best = candidate;
        float bestDistance = .35f;
        for (int i = 0; i < origins.Length; i++)
        {
            float along = Vector2.Dot((Vector2)candidate - origins[i], directions[i]);
            if (along < .8f || along > 20f) continue;
            Vector2 projected = origins[i] + directions[i] * along;
            float distance = Vector2.Distance(candidate, projected);
            if (distance < bestDistance) { bestDistance = distance; best = projected; }
        }
        return new Vector3(best.x, best.y, candidate.z);
    }

    void TraceBeam()
    {
        bool wasLit = lit;
        bool wasSecondLit = secondLit;
        Vector2 origin = transform.position;
        Vector2 direction = transform.TransformDirection(beamDirection.sqrMagnitude > 0 ? beamDirection.normalized : Vector2.right);
        lit = TraceRay(origin, direction, receiverCollider, beam);
        if (lit && held < 0) solved = true;
        if (lit && !wasLit && held < 0) GameAudio.PlayLaserConnect();
        if (receiverVisual) receiverVisual.color = lit ? Green : Off;
        if (indicator) indicator.color = solved ? Green : Off;
        secondLit = secondaryEmitter && secondaryBeam &&
            TraceRay(secondaryEmitter.position, transform.TransformDirection(Vector2.left), secondaryReceiverCollider, secondaryBeam);
        if (secondLit && held < 0) secondarySolved = true;
        if (secondLit && !wasSecondLit && held < 0) GameAudio.PlayLaserConnect();
        if (secondaryReceiverVisual) secondaryReceiverVisual.color = secondLit ? Green : Off;
        if (secondaryIndicator) secondaryIndicator.color = secondarySolved ? Green : Off;
        if (placementBlocked && !wasPlacementBlocked) GameAudio.PlayFailure();
        wasPlacementBlocked = placementBlocked;
    }

    bool TraceRay(Vector2 origin, Vector2 direction, Collider2D target, LineRenderer line)
    {
        points.Clear();
        points.Add(new Vector3(origin.x, origin.y, -0.3f));
        bool reached = false;
        for (int bounce = 0; bounce < 8; bounce++)
        {
            float distance = 35f;
            Collider2D nearest = null;
            foreach (var hit in Physics2D.RaycastAll(origin, direction, distance))
            {
                if (!hit.collider) continue;
                if (hit.collider.CompareTag("Ground") && hit.distance > 0.015f && hit.distance < distance)
                { distance = hit.distance; nearest = hit.collider; }
            }
            // Test the mirror and receiver shapes explicitly so trigger query settings
            // cannot make a placed mirror invisible to the beam.
            for (int i = 0; i < cubeColliders.Length + 2; i++)
            {
                Collider2D candidate = i < cubeColliders.Length ? cubeColliders[i] :
                    i == cubeColliders.Length ? receiverCollider : secondaryReceiverCollider;
                bool preview = i == held;
                if (!(candidate is BoxCollider2D box) || (!box.enabled && !preview) || !box.gameObject.activeInHierarchy) continue;
                if (RayBox(origin, direction, box, out float hitDistance) && hitDistance < distance)
                { distance = hitDistance; nearest = candidate; }
            }
            int index = System.Array.IndexOf(cubeColliders, nearest);
            Vector2 end = index >= 0 && nearest ? (Vector2)cubes[index].position : origin + direction * distance;
            points.Add(new Vector3(end.x, end.y, -0.3f));
            if (nearest == target && nearest) { reached = true; break; }
            if (index < 0 || !nearest || !cubes[index]) break;
            direction = Vector2.Reflect(direction, (Vector2)cubes[index].up).normalized;
            origin = end + direction * 0.03f;
        }
        line.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++) line.SetPosition(i, points[i]);
        return reached;
    }

    static bool RayBox(Vector2 origin, Vector2 direction, BoxCollider2D box, out float distance)
    {
        Vector2 p = (Vector2)box.transform.InverseTransformPoint(origin) - box.offset;
        Vector2 d = box.transform.InverseTransformVector(direction);
        Vector2 half = box.size * 0.5f;
        float near = 0f, far = 35f;
        for (int axis = 0; axis < 2; axis++)
        {
            if (Mathf.Abs(d[axis]) < 0.00001f)
            {
                if (Mathf.Abs(p[axis]) > half[axis]) { distance = 0; return false; }
                continue;
            }
            float a = (-half[axis] - p[axis]) / d[axis];
            float b = (half[axis] - p[axis]) / d[axis];
            if (a > b) { float swap = a; a = b; b = swap; }
            near = Mathf.Max(near, a);
            far = Mathf.Min(far, b);
            if (near > far) { distance = 0; return false; }
        }
        distance = near;
        return near > 0.015f && far >= near;
    }

    public bool TryComplete()
    {
        if (!IsSolved) return false;
        completed = true;
        return true;
    }

    void ResetPuzzle()
    {
        foreach (var goal in transform.root.GetComponentsInChildren<GoalTrigger>(true))
            goal.ResetGoal();
        if (held >= 0 && cubeColliders[held]) cubeColliders[held].enabled = true;
        held = -1;
        for (int i = 0; i < cubes.Length; i++)
        {
            if (!cubes[i]) continue;
            cubes[i].localPosition = initialPositions[i];
            cubes[i].localRotation = initialRotations[i];
        }
        if (completed) GameAudio.PlayUiClick();
        else if (solved || secondarySolved || held >= 0) GameAudio.PlayFailure();
        if (completed && player)
        {
            var spawn = transform.parent.Find("Room3 Spwon");
            if (spawn)
            {
                player.position = spawn.position;
                var body = player.GetComponent<Rigidbody2D>();
                if (body) body.linearVelocity = Vector2.zero;
            }
        }
        solved = secondarySolved = completed = lit = secondLit = placementBlocked = wasPlacementBlocked = false;
    }

    void OnGUI()
    {
        if (!beam || GameplayMenuController.IsMenuOpen) return;
        if (heading == null)
        {
            heading = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
            heading.normal.textColor = Color.white;
            detail = new GUIStyle(GUI.skin.label) { fontSize = 14 };
            detail.normal.textColor = new Color(0.8f, 0.92f, 1f);
        }
        float width = Mathf.Min(440, Screen.width - 24);
        GUI.Box(new Rect(12, 12, width, 82), GUIContent.none);
        GUI.Label(new Rect(24, 16, width - 24, 26), completed ? "L3 COMPLETE" : "L3  /  LASER RELAYS  " + ((solved ? 1 : 0) + (secondarySolved ? 1 : 0)) + "/2", heading);
        string status = completed ? "R  Restart puzzle" : IsSolved ? "Signals stored. Reach the exit.  |  R  Reset" :
            held >= 0 ? (placementBlocked ? "Placement blocked  |  Move away from walls" : "Mouse  Aim  |  E  Drop  |  R  Reset") :
            "E  Pick up / drop  |  Mouse  Aim  |  R  Reset";
        GUI.Label(new Rect(24, 46, width - 24, 38), status, detail);
    }

    void OnDisable()
    {
        if (held >= 0 && cubeColliders[held]) cubeColliders[held].enabled = true;
        held = -1;
    }

    void OnDestroy()
    {
        foreach (var obj in created) if (obj) Destroy(obj);
        if (lineMaterial) Destroy(lineMaterial);
        if (beam) Destroy(beam);
        if (secondaryBeam) Destroy(secondaryBeam);
        if (fallbackTexture) { if (square) Destroy(square); Destroy(fallbackTexture); }
    }
}
