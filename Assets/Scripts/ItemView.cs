using System.Collections;
using TMPro;
using UnityEngine;

public class ItemView : MonoBehaviour
{
    public string Id { get; private set; }
    public ItemDef Definition { get; private set; }
    public TextMeshPro label;
    public Renderer body;
    Vector3 normalScale;
    Color normalColor;
    Coroutine hintRoutine;

    public void Initialize(ItemDef definition)
    {
        Definition = definition;
        Id = definition.id;
        if (label) label.text = definition.name;
        normalScale = transform.localScale;
        if (body) normalColor = body.material.color;
        StartCoroutine(Pop());
    }

    IEnumerator Pop()
    {
        transform.localScale = Vector3.zero;
        float t = 0;
        while (t < .25f)
        {
            t += Time.deltaTime;
            float v = Mathf.Sin(Mathf.Min(1, t / .25f) * Mathf.PI * .5f);
            transform.localScale = normalScale * v;
            yield return null;
        }
        transform.localScale = normalScale;
    }

    public void Flash(Color color)
    {
        if (body) StartCoroutine(FlashRoutine(color));
    }

    IEnumerator FlashRoutine(Color color)
    {
        body.material.color = color;
        yield return new WaitForSeconds(.2f);
        if (body) body.material.color = normalColor;
    }

    public void Bounce() { StartCoroutine(BounceRoutine()); }
    IEnumerator BounceRoutine()
    {
        var start = transform.position;
        for (float t = 0; t < .25f; t += Time.deltaTime)
        {
            transform.position = start + Vector3.up * (.25f * Mathf.Sin(t / .25f * Mathf.PI));
            yield return null;
        }
        transform.position = start;
    }

    public void SetHint(bool active)
    {
        if (hintRoutine != null) StopCoroutine(hintRoutine);
        if (body) body.material.color = normalColor;
        if (label && Definition != null) label.text = active ? "· · " + Definition.name + " · ·" : Definition.name;
        if (active) hintRoutine = StartCoroutine(HintPulse());
    }

    IEnumerator HintPulse()
    {
        while (true)
        {
            if (body) body.material.color = Color.Lerp(normalColor, new Color(.435f,.659f,.863f), .5f + .5f * Mathf.Sin(Time.time * 8));
            yield return null;
        }
    }
}
