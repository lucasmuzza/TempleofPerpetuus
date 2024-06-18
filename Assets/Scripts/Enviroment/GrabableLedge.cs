using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabableLedge : MonoBehaviour
{
    [SerializeField] private Collider2D _col;
    // Start is called before the first frame update
    void Start()
    {
        _col = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Grab(Vector2 hitPoint, float direction)
    {
        Debug.Log("Entered the grab");
        Vector3 snapPosition = new Vector3(0, 1f, 0);
        snapPosition = hitPoint;
        snapPosition.x -= _col.bounds.extents.x * Mathf.Sign(direction);
        snapPosition.y += _col.bounds.extents.y;
        Debug.Log("Grabbed Edge");
    }
}
