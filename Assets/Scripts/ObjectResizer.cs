using System.Runtime.CompilerServices;
using UnityEngine;

public class ObjectResizer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float h = 0f;
    private float baseOffset = .1f;
    private float debounce = .15f;
    private static float lastResize = 0f;
    void Start()
    {
        SetHeight();
    }
    private void OnMouseDown()
    {
        ToggleHeight();
    }

    public void ToggleHeight()
    {
        if (Time.time - lastResize >= debounce)
        {
            lastResize = Time.time;
            h = (h + 1) % 4;
            SetHeight();
        }
        else
        {
            Debug.Log("Debounce active, please wait before resizing again.");
        }
    }

    private void SetHeight()
    {
        float height = Mathf.Max(h, baseOffset);
        transform.localScale = new Vector3(transform.localScale.x, height, transform.localScale.z);
        transform.position = new Vector3(transform.position.x, height / 2, transform.position.z);
        GetComponent<StackedBlockVisual>()?.SetHeight(height);
    }
}
