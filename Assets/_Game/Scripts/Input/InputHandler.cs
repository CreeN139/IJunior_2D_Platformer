using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public float Horizontal { get; private set; }
    public bool Jump { get; private set; }
    public bool Run { get; private set; }

    private void Update()
    {
        Horizontal = Input.GetAxis("Horizontal");
        Jump = Input.GetKey(KeyCode.Space);
        Run = Input.GetKey(KeyCode.LeftShift);
    }
}
