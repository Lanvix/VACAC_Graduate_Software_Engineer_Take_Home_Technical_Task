using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragPlacer : MonoBehaviour
{
    public Camera cam;
    public ConveyorPiece[] prefabs;      // your conveyor prefabs
    public LayerMask groundMask;         // floor on its own layer
    public float snapRadius = 1f;
    public float gridSize = 0.5f;        // 0 = no grid
    public readonly List<ConveyorPiece> placed = new List<ConveyorPiece>();
    ConveyorPiece ghost;
    int ghostIndex;
    float yaw;
    bool validPos;
    SnapPoint ghostSnap, targetSnap;
    Quaternion baseRot;
    float heightOffset;
    public float elevationStep = 0.25f;
    float elevation;

    // called by the palette buttons
    public void BeginDrag(int index)
    {
        CancelDrag();
        ghostIndex = index;
        baseRot = prefabs[index].transform.rotation;
        ghost = Instantiate(prefabs[index]);
        var rends = ghost.GetComponentsInChildren<Renderer>();
        Bounds b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        heightOffset = ghost.transform.position.y - b.min.y;
        foreach (var c in ghost.GetComponentsInChildren<Collider>()) c.enabled = false;
        foreach (var s in ghost.GetComponentsInChildren<Conveyor>()) s.enabled = false;
    }

    void CancelDrag()
    {
        if (ghost != null) Destroy(ghost.gameObject);
        ghost = null;
    }

    void Update()
    {
        if (ghost == null)
        {
            HandleDelete();
            HandleFlip();
            return;
        }
        if (Input.GetKeyDown(KeyCode.R)) yaw += 90f;
        if (Input.GetKeyDown(KeyCode.X)) elevation += elevationStep;                            // raise
        if (Input.GetKeyDown(KeyCode.Z)) elevation = Mathf.Max(0f, elevation - elevationStep);  // lower
        validPos = false;
        ghostSnap = targetSnap = null;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 500f, groundMask))
        {
            Vector3 p = hit.point;
            p.y += heightOffset + elevation;
            if (gridSize > 0f)
            {
                p.x = Mathf.Round(p.x / gridSize) * gridSize;
                p.z = Mathf.Round(p.z / gridSize) * gridSize;
            }
            ghost.transform.SetPositionAndRotation(p, Quaternion.Euler(0f, yaw, 0f) * baseRot);
            validPos = true;

            if (FindSnap())
                Align(ghost.transform, ghostSnap.transform, targetSnap.transform);
        }

        if (Input.GetMouseButtonUp(0))
        {
            bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (validPos && !overUI) Drop();
            CancelDrag();
        }
    }
    void HandleFlip()
    {
        if (!Input.GetKeyDown(KeyCode.F)) return;
        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return;

        Ray r = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(r, out RaycastHit hit))
        {
            var piece = hit.collider.GetComponentInParent<ConveyorPiece>();
            if (piece == null) return;
            foreach (var c in piece.GetComponentsInChildren<Conveyor>())
                c.reversed = !c.reversed;
        }
    }
    void HandleDelete()
    {
        if (!Input.GetMouseButtonDown(1)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 500f)) return;

        ConveyorPiece piece = hit.collider.GetComponentInParent<ConveyorPiece>();
        if (piece == null || !placed.Contains(piece)) return;

        // free up the snap points of any piece that was joined to this one
        foreach (var mine in piece.snapPoints)
            foreach (var other in placed)
            {
                if (other == piece) continue;
                foreach (var s in other.snapPoints)
                    if ((s.transform.position - mine.transform.position).sqrMagnitude < 0.01f)
                        s.occupied = false;
            }

        placed.Remove(piece);
        Destroy(piece.gameObject);
    }
    bool FindSnap()
    {
        float best = snapRadius;
        foreach (var piece in placed)
            foreach (var t in piece.snapPoints)
            {
                if (t.occupied) continue;
                foreach (var m in ghost.snapPoints)
                {
                    if (m.name == t.name) continue;   // only join Start to End
                    Vector3 d = t.transform.position - m.transform.position;
                    d.y = 0f;
                    if (d.magnitude < best)
                    {
                        best = d.magnitude;
                        ghostSnap = m;
                        targetSnap = t;
                    }
                }
            }
        return targetSnap != null;
    }

    void Align(Transform piece, Transform mine, Transform target)
    {
        Vector3 want = Vector3.ProjectOnPlane(-target.forward, Vector3.up);
        Vector3 have = Vector3.ProjectOnPlane(mine.forward, Vector3.up);
        float angle = Vector3.SignedAngle(have, want, Vector3.up);
        piece.Rotate(0f, angle, 0f, Space.World);
        piece.position += target.position - mine.position;
    }

    void Drop()
    {
        ConveyorPiece piece = Instantiate(prefabs[ghostIndex],
            ghost.transform.position, ghost.transform.rotation);
        placed.Add(piece);

        if (targetSnap != null)
        {
            int i = System.Array.IndexOf(ghost.snapPoints, ghostSnap);
            piece.snapPoints[i].occupied = true;
            targetSnap.occupied = true;
        }
    }
}