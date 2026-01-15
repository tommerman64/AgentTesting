using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    private SimulationCore _simulationCore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this._simulationCore = new SimulationCore();
    }

    // Update is called once per frame
    void Update()
    {
        this._simulationCore.gatherInput();
        this._simulationCore.update(Time.deltaTime);
    }
}
