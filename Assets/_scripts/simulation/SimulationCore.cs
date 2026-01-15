using UnityEngine;

public class SimulationCore
{
    private readonly Character _character;

    public SimulationCore(GameObject characterPrefab)
    {
        var characterGo = Object.Instantiate(characterPrefab);
        this._character = characterGo.GetComponent<Character>();
    }

    public void gatherInput()
    {

    }

    public void update(float deltaTime)
    {
        if (this._character != null)
        {
            this._character.SimulationUpdate();
        }
    }
}
