using UnityEngine;

public class InteractionDetector : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 5f;

    private Highlightable currentObject;

    public Highlightable CurrentTarget { get; private set; }

    void Update()
    {
        DetectObject();
    }

    void DetectObject()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.red);

      

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
             Debug.Log("Hit: " + hit.collider.name);

            if (hit.collider.CompareTag("Interactable"))
            {
                Highlightable highlightable = hit.collider.GetComponent<Highlightable>();

                if (highlightable != currentObject)
                {
                    if (currentObject != null)
                        currentObject.Highlight(false);

                    currentObject = highlightable;
                    CurrentTarget = highlightable;

                    if (currentObject != null)
                        currentObject.Highlight(true);
                }

                return;
            }
        }

        if (currentObject != null)
        {
            currentObject.Highlight(false);
            currentObject = null;
            CurrentTarget = null;
        }
    }
}