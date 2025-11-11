using UnityEngine;

public class Hider : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private KeyCode toggleKey;

    [Tooltip("Select to show object on start.")]
    [SerializeField] private bool shown = true;

    private Renderer rend;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        if (rend != null) rend.enabled = shown;
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            shown = !shown;
            if (rend != null) rend.enabled = shown;
        }
    }
}