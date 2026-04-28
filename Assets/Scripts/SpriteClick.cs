using UnityEngine;

public class SpriteClick : MonoBehaviour
{
    void Update()
    {
        // Handle touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

                if (hit.collider != null && hit.transform == transform)
                {
                    HandleClick();
                }
            }
        }

        // Optional: Handle mouse input for desktop
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != null && hit.transform == transform)
            {
                HandleClick();
            }
        }
    }

    void HandleClick()
    {
        transform.GetChild(0).gameObject.SetActive(true);
        GetComponent<BoxCollider2D>().enabled = false;
        LevelMaker lm = FindObjectOfType<LevelMaker>();
        if (lm != null)
            lm.SpriteSelected(gameObject);
    }
}