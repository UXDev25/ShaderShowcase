using UnityEngine;

public class TimeDissolve : MonoBehaviour
{
    private Material disolve;
    private Renderer rend;

    static readonly int DissolveId = Shader.PropertyToID("_Disolve_State");

    void Start()
    {
        disolve = GetComponent<Material>();
        rend = GetComponent<Renderer>();
        disolve = rend.sharedMaterial;

    }

    void Update()
    {
        disolve.SetFloat(DissolveId, Mathf.Lerp(0, 1.5f, Time.time));
    }
}
