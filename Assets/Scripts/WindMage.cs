using UnityEngine;

public class WindMage : Mage // INHERITANCE
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start() // POLYMORPHISM
    {
        baseColor = Color.white;
        base.Start();
    }
}
