using UnityEngine;

public class BottlePour : MonoBehaviour
{
    public float pourAngle = 60f;

    private Glass currentGlass;
    private bool hasPouredThisTilt = false;

    void Update()
    {
        if (currentGlass == null)
            return;

        float angle = Vector3.Angle(transform.up, Vector3.down);

        bool isPouring = angle > pourAngle;

        if (isPouring && !hasPouredThisTilt)
        {
            PourOnce();
            hasPouredThisTilt = true;
        }

        if (!isPouring)
        {
            // Bottle returned upright → allow next pour
            hasPouredThisTilt = false;
        }
    }

    void PourOnce()
    {
        currentGlass.SetLiquidLevel(currentGlass.liquidLevel + 0.1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        Glass glass = other.GetComponent<Glass>();
        if (glass != null)
            currentGlass = glass;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<Glass>() == currentGlass)
            currentGlass = null;
    }
}

