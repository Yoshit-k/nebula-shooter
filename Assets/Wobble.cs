using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Wobble : MonoBehaviour
{
    TMP_Text textMesh;
    Mesh mesh;
    Vector3[] vertices;

    public float wobbleAmount = 5f;
    public float speedX = 3f;
    public float speedY = 4f;

    void Start()
    {
        textMesh = GetComponent<TMP_Text>();
    }

    void Update()
    {
        textMesh.ForceMeshUpdate();

        mesh = textMesh.mesh;
        vertices = mesh.vertices;

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 offset = WobbleOffset(Time.unscaledTime + i * 0.1f);
            vertices[i] += offset;
        }

        mesh.vertices = vertices;
        textMesh.canvasRenderer.SetMesh(mesh);
    }

    Vector2 WobbleOffset(float time)
    {
        return new Vector2(
            Mathf.Sin(time * speedX),
            Mathf.Cos(time * speedY)
        ) * wobbleAmount;
    }
}
