using System.Collections.Generic;
using UnityEngine;

public class ZoomCamera: MonoBehaviour
{
    [Header("Danh sách đối tượng cần zoom")]
    public List<Transform> targets = new List<Transform>();

    [Header("Tốc độ zoom")]
    public float zoomSpeed = 1f;

    [Header("Giới hạn scale (hệ số so với scale gốc)")]
    public float minScaleFactor = 0.5f;
    public float maxScaleFactor = 3f;

    [Header("Phím zoom (ngoài cuộn chuột)")]
    public KeyCode zoomInKey = KeyCode.Equals;   // +
    public KeyCode zoomOutKey = KeyCode.Minus;   // -

    Dictionary<Transform, Vector3> baseScales = new Dictionary<Transform, Vector3>();

    void Start()
    {
        baseScales.Clear();

        for (int i = 0; i < targets.Count; i++)
        {
            var t = targets[i];
            if (t != null && !baseScales.ContainsKey(t))
                baseScales.Add(t, t.localScale);
        }
    }

    void Update()
    {
        float input = Input.GetAxis("Mouse ScrollWheel");

        if (Input.GetKey(zoomInKey)) input += 0.1f;
        if (Input.GetKey(zoomOutKey)) input -= 0.1f;

        if (Mathf.Abs(input) < 0.0001f)
            return;

        ZoomActiveTargets(input);
    }

    void ZoomActiveTargets(float input)
    {
        for (int i = 0; i < targets.Count; i++)
        {
            var t = targets[i];
            if (t == null) continue;
            if (!t.gameObject.activeInHierarchy) continue;

            if (!baseScales.TryGetValue(t, out var baseScale))
            {
                baseScale = t.localScale;
                baseScales[t] = baseScale;
            }

            float currentFactor = t.localScale.x / baseScale.x;
            float newFactor = currentFactor + input * zoomSpeed;
            newFactor = Mathf.Clamp(newFactor, minScaleFactor, maxScaleFactor);

            t.localScale = baseScale * newFactor;
        }
    }
}