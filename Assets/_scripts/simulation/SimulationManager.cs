using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _characterPrefab;
    private SimulationCore _simulationCore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this._simulationCore = new SimulationCore(this._characterPrefab);
    }

    // Update is called once per frame
    void Update()
    {
        this._simulationCore.gatherInput();
        this._simulationCore.update(Time.deltaTime);
    }
}
