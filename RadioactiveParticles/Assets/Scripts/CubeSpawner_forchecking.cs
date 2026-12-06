using UnityEngine;

public class CubeSpawner_forchecking : MonoBehaviour
{
    public SimplePool pool;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {

                if (hit.collider.GetComponent<DraggableObject>() == null)
                {
                    GameObject newObj = pool.GetObject();
                    newObj.transform.position = hit.point + Vector3.up * 0.5f;
                }
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.TryGetComponent(out DraggableObject draggable))
                {
                    pool.ReturnObject(draggable.gameObject);
                }
            }
        }
    }
}