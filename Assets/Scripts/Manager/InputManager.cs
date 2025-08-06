using UnityEngine;

public class InputManager : MonoBehaviour
{
    public IAxisCommand HorizontalCmd { get; set; }
    public IAxisCommand VerticalCmd { get; set; }

    public IButtonCommand LeftCmd { get; set; }
    public IButtonCommand RightCmd { get; set; }
    public IButtonCommand UpCmd { get; set; }
    public IButtonCommand DownCmd { get; set; }
    public IButtonCommand JumpCmd { get; set; }
    public IButtonCommand AttackCmd { get; set; }
    public IButtonCommand SpecialCmd { get; set; }

    void Awake()
    {
        Service.Provide(this);
    }

    void Update()
    {
        HorizontalCmd?.OnAxis(Input.GetAxis("Horizontal"));

        VerticalCmd?.OnAxis(Input.GetAxis("Vertical"));

        if (Input.GetButton("Attack"))
        {
            AttackCmd?.hold();
        }

        if (Input.GetButtonDown("Attack"))
        {
            AttackCmd?.down();
        }

        if (Input.GetButtonUp("Attack"))
        {
            AttackCmd?.up();
        }

        if (Input.GetButton("Special"))
        {
            SpecialCmd?.hold();
        }

        if (Input.GetButtonDown("Special"))
        {
            SpecialCmd?.down();
        }

        if (Input.GetButtonUp("Special"))
        {
            SpecialCmd?.up();
        }

        if (Input.GetButton("Left"))
        {
            LeftCmd?.hold();
        }

        if (Input.GetButtonDown("Left"))
        {
            LeftCmd?.down();
        }

        if (Input.GetButtonUp("Left"))
        {
            LeftCmd?.up();
        }

        if (Input.GetButton("Right"))
        {
            RightCmd?.hold();
        }

        if (Input.GetButtonDown("Right"))
        {
            RightCmd?.down();
        }

        if (Input.GetButtonUp("Right"))
        {
            RightCmd?.up();
        }

        if (Input.GetButton("Up"))
        {
            UpCmd?.hold();
        }

        if (Input.GetButtonDown("Up"))
        {
            UpCmd?.down();
        }

        if (Input.GetButtonUp("Up"))
        {
            UpCmd?.up();
        }

        if (Input.GetButton("Down"))
        {
            DownCmd?.hold();
        }

        if (Input.GetButtonDown("Down"))
        {
            DownCmd?.down();
        }

        if (Input.GetButtonUp("Down"))
        {
            DownCmd?.up();
        }

        if (Input.GetButtonDown("Jump"))
        {
            JumpCmd?.down();
        }

        if (Input.GetButtonUp("Jump"))
        {
            JumpCmd?.up();
        }
    }

    void FixedUpdate()
    {
        if (Input.GetButton("Jump"))
        {
            JumpCmd?.hold();
        }
    }
}