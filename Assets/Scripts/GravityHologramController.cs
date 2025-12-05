using UnityEngine;

public class GravityHologramController : MonoBehaviour
{
    public Transform hologram;
    public float hologramDistance = 2f;
    public float rotateSpeed = 8f;
    public float appearSpeed = 6f;

    private Vector3 selectedDir = Vector3.zero;
    private bool showing = false;

    void Update()
    {
        HandleSelection();
        UpdateHologram();
    }

    void HandleSelection()
    {
        selectedDir = Vector3.zero;

        if (Input.GetKey(KeyCode.UpArrow))
            selectedDir = Vector3.forward;

        if (Input.GetKey(KeyCode.DownArrow))
            selectedDir = Vector3.back;

        if (Input.GetKey(KeyCode.LeftArrow))
            selectedDir = Vector3.left;

        if (Input.GetKey(KeyCode.RightArrow))
            selectedDir = Vector3.right;

        showing = selectedDir != Vector3.zero;
    }


    void UpdateHologram()
    {
        if (showing)
        {
            if (!hologram.gameObject.activeSelf)
                hologram.gameObject.SetActive(true);

            Quaternion lookRot = Quaternion.LookRotation(selectedDir, Vector3.up);

            Quaternion flatRot = Quaternion.Euler(-90, 0, 0);

            Quaternion targetRot = lookRot * flatRot;

            hologram.rotation = Quaternion.Slerp(hologram.rotation, targetRot, Time.deltaTime * rotateSpeed);
        }
        else
        {
            hologram.gameObject.SetActive(false);
            hologram.rotation = Quaternion.Euler(0,0,0);
        }

    }


    public Vector3 GetSelectedGravity() => selectedDir;
}
